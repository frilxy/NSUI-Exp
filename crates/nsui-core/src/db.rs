//! Búsquedas en las bases de datos XML de NSUI (`GetRawMetadata`).
//!
//! NSUI recorre los elementos hijos de la raíz, convierte cada uno a texto con
//! `XElement.ToString()` y devuelve el primero que contiene la cadena buscada.
//! Aquí se trabaja sobre el texto original de cada elemento, normalizando las
//! entidades como lo haría .NET.
use crate::text::cp1252_roundtrip_as_utf8;

pub struct XmlDb {
    elements: Vec<String>,
}

impl XmlDb {
    pub fn parse(text: &str) -> Self {
        let b = text.as_bytes();
        let mut elements = Vec::new();
        let mut i = 0;
        let mut depth = 0i32;
        let mut start = 0usize;
        while i < b.len() {
            if b[i] != b'<' {
                i += 1;
                continue;
            }
            if text[i..].starts_with("<!--") {
                i = text[i..].find("-->").map(|p| i + p + 3).unwrap_or(b.len());
                continue;
            }
            if text[i..].starts_with("<![CDATA[") {
                i = text[i..].find("]]>").map(|p| i + p + 3).unwrap_or(b.len());
                continue;
            }
            if text[i..].starts_with("<?") || text[i..].starts_with("<!") {
                i = text[i..].find('>').map(|p| i + p + 1).unwrap_or(b.len());
                continue;
            }
            let end = tag_end(b, i);
            let closing = b[i + 1] == b'/';
            let self_closing = !closing && end >= 2 && b[end - 2] == b'/';
            if closing {
                depth -= 1;
                if depth == 1 {
                    elements.push(canonical(&text[start..end]));
                }
            } else {
                if depth == 1 {
                    start = i;
                }
                if self_closing {
                    if depth == 1 {
                        elements.push(canonical(&text[start..end]));
                    }
                } else {
                    depth += 1;
                }
            }
            i = end;
        }
        Self { elements }
    }

    pub fn len(&self) -> usize {
        self.elements.len()
    }

    pub fn is_empty(&self) -> bool {
        self.elements.is_empty()
    }

    /// Como `find`, pero sin la conversión 1252→UTF-8 de NSUI (para mostrar textos).
    pub fn find_text(&self, prefix: &str, keyword: &str, suffix: &str) -> Option<String> {
        let needle = format!("{prefix}{keyword}{suffix}");
        self.elements.iter().find(|e| e.contains(&needle)).cloned()
    }

    /// `GetRawMetadata(keyword, db, "prefijo,sufijo")`.
    pub fn find(&self, prefix: &str, keyword: &str, suffix: &str) -> Option<String> {
        let needle = format!("{prefix}{keyword}{suffix}");
        self.elements.iter().find(|e| e.contains(&needle)).map(|e| cp1252_roundtrip_as_utf8(e))
    }
}

/// Fin de una etiqueta (posición después de '>'), respetando comillas.
fn tag_end(b: &[u8], mut i: usize) -> usize {
    let mut q = 0u8;
    while i < b.len() {
        let c = b[i];
        if q != 0 {
            if c == q {
                q = 0;
            }
        } else if c == b'"' || c == b'\'' {
            q = c;
        } else if c == b'>' {
            return i + 1;
        }
        i += 1;
    }
    b.len()
}

/// Entidades como quedan tras `XElement.Parse(...).ToString()`: se decodifican
/// todas salvo las que .NET vuelve a escapar (`&amp;`, `&lt;`, `&gt;`, y `&quot;`
/// dentro de atributos).
fn canonical(s: &str) -> String {
    if !s.contains('&') {
        return s.to_string();
    }
    let mut out = String::with_capacity(s.len());
    let mut in_tag = false;
    let mut rest = s;
    while let Some(c) = rest.chars().next() {
        if c == '<' {
            in_tag = true;
        } else if c == '>' {
            in_tag = false;
        }
        if c == '&' {
            if let Some(semi) = rest.find(';').filter(|&p| p < 12) {
                let ent = &rest[1..semi];
                let decoded = match ent {
                    "apos" => Some('\''),
                    "quot" if !in_tag => Some('"'),
                    _ if ent.starts_with("#x") || ent.starts_with("#X") => u32::from_str_radix(&ent[2..], 16).ok().and_then(char::from_u32),
                    _ if ent.starts_with('#') => ent[1..].parse::<u32>().ok().and_then(char::from_u32),
                    _ => None,
                };
                match decoded {
                    Some(ch) if !matches!(ch, '&' | '<' | '>') && !(in_tag && ch == '"') => {
                        out.push(ch);
                        rest = &rest[semi + 1..];
                        continue;
                    }
                    _ => {}
                }
            }
        }
        out.push(c);
        rest = &rest[c.len_utf8()..];
    }
    out
}

/// Texto entre dos marcas (`Utils.GetSubstringByString`). `None` donde .NET
/// lanzaría una excepción.
pub fn between<'a>(start: &str, end: &str, s: &'a str) -> Option<&'a str> {
    let a = s.find(start)? + start.len();
    let b = s[a..].find(end)?;
    Some(&s[a..a + b])
}


/// Adivina el nombre oficial (estilo Redump/No-Intro) de un juego a partir del nombre del
/// archivo, con una lista de nombres (uno por línea). Sirve para consolas de disco (PS1),
/// donde no se puede identificar por CRC. Ej.: `007tomorrowneverdies.chd` →
/// `007 - Tomorrow Never Dies (USA)`.
pub fn adivinar_nombre(lista: &str, archivo: &str) -> Option<String> {
    fn plano(t: &str) -> String {
        t.chars().filter(|c| c.is_ascii_alphanumeric()).flat_map(|c| c.to_lowercase()).collect()
    }
    fn sin_parentesis(t: &str) -> &str {
        t.find(" (").map(|i| &t[..i]).unwrap_or(t).trim()
    }
    let base = archivo.rsplit(['/', '\\']).next().unwrap_or(archivo);
    let base = base.rfind('.').map(|i| &base[..i]).unwrap_or(base);
    let buscado = plano(sin_parentesis(base));
    if buscado.len() < 3 {
        return None;
    }
    let region_archivo = plano(base);
    let puntaje_region = |n: &str| -> i32 {
        let r = plano(n);
        let mut p = 0;
        for (marca, v) in [("usa", 3), ("europe", 2), ("japan", 1)] {
            if r.contains(marca) {
                p = p.max(v);
            }
        }
        // Si el archivo dice la región, manda esa.
        for marca in ["usa", "europe", "japan", "spain", "france", "germany", "italy"] {
            if region_archivo.contains(marca) && r.contains(marca) {
                p += 10;
            }
        }
        if r.contains("demo") || r.contains("beta") || r.contains("proto") {
            p -= 20;
        }
        p
    };
    let mut mejor: Option<(i32, usize, &str)> = None;
    // Cada línea: «nombre» o «nombre<TAB>año<TAB>editor».
    for n in lista.lines().map(|l| l.split('\t').next().unwrap_or("").trim()).filter(|l| !l.is_empty()) {
        let b = plano(sin_parentesis(n));
        // Exacto (sin paréntesis), o el archivo incluye el nombre completo, o al revés.
        let calidad = if b == buscado {
            100
        } else if buscado.len() >= 6 && b.len() >= 6 && (buscado.contains(&b) || b.contains(&buscado)) {
            50 - (b.len() as i32 - buscado.len() as i32).abs().min(40)
        } else {
            continue;
        };
        let p = calidad * 100 + puntaje_region(n);
        if mejor.map_or(true, |(mp, ml, _)| p > mp || (p == mp && n.len() < ml)) {
            mejor = Some((p, n.len(), n));
        }
    }
    mejor.map(|(_, _, n)| n.to_string())
}

#[cfg(test)]
mod pruebas_nombres {
    #[test]
    fn adivina() {
        let l = "007 - The World Is Not Enough (USA)\n007 - Tomorrow Never Dies (Europe)\n007 - Tomorrow Never Dies (USA)\nCrash Bandicoot (USA)\nCrash Bandicoot (Europe) (Demo)\n";
        assert_eq!(super::adivinar_nombre(l, "007tomorrowneverdies.chd").as_deref(), Some("007 - Tomorrow Never Dies (USA)"));
        assert_eq!(super::adivinar_nombre(l, "Crash Bandicoot (Europe).chd").as_deref(), Some("Crash Bandicoot (USA)").or(Some("Crash Bandicoot (USA)")));
        assert_eq!(super::adivinar_nombre(l, "zzz.chd"), None);
    }
}


/// Año, editor y nombre de un juego en las listas de libretro-database que guarda NSUI-Exp.
/// `db_anio_<consola>`: «CRC<TAB>año<TAB>nombre»; `db_ps1`: «nombre<TAB>año<TAB>editor».
pub fn lanzamiento(lista: &str, por_crc: bool, clave: &str) -> Option<(String, String, String)> {
    let clave = clave.trim();
    if clave.is_empty() {
        return None;
    }
    for l in lista.lines() {
        let c: Vec<&str> = l.split('\t').collect();
        if c.len() < 3 {
            continue;
        }
        if por_crc && c[0].eq_ignore_ascii_case(clave) {
            return Some((c[1].to_string(), String::new(), c[2].to_string()));
        }
        if !por_crc && c[0] == clave {
            return Some((c[1].to_string(), c[2].to_string(), c[0].to_string()));
        }
    }
    None
}
