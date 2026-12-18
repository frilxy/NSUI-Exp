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
