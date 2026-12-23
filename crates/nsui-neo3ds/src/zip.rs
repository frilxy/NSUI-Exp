//! Lector mínimo de .zip en memoria: índice por CRC y por nombre (como RomSet de neo3ds).
use crate::{Error, Result};
use std::collections::HashMap;

/// Tope por archivo: el mayor chip de Neo Geo mide 16 MB; evita que un .zip falso llene la memoria.
const MAX_ENTRADA: usize = 64 * 1024 * 1024;

struct Entrada {
    nombre: String,
    crc: u32,
    comprimido: usize,
    tam: usize,
    metodo: u16,
    cifrado: bool,
    local: usize,
}

pub struct Zip<'a> {
    datos: &'a [u8],
    entradas: Vec<Entrada>,
    por_crc: HashMap<u32, usize>,
    por_nombre: HashMap<String, usize>,
}

fn u16_(d: &[u8], o: usize) -> usize {
    u16::from_le_bytes([d[o], d[o + 1]]) as usize
}
fn u32_(d: &[u8], o: usize) -> usize {
    u32::from_le_bytes([d[o], d[o + 1], d[o + 2], d[o + 3]]) as usize
}

impl<'a> Zip<'a> {
    pub fn abrir(datos: &'a [u8]) -> Result<Self> {
        let malo = |m: &str| Error::Zip(m.to_string());
        if datos.len() < 22 {
            return Err(malo("no es un .zip"));
        }
        let desde = datos.len().saturating_sub(22 + 0xFFFF);
        let fin = (desde..=datos.len() - 22)
            .rev()
            .find(|&i| datos[i..i + 4] == *b"PK\x05\x06" && i + 22 + u16_(datos, i + 20) <= datos.len())
            .ok_or_else(|| malo("no es un .zip o está incompleto"))?;
        let (n, largo, inicio) = (u16_(datos, fin + 10), u32_(datos, fin + 12), u32_(datos, fin + 16));
        if n == 0xFFFF || inicio == 0xFFFF_FFFF {
            return Err(malo("los .zip de tipo zip64 no se admiten"));
        }
        if inicio.checked_add(largo).map_or(true, |f| f > datos.len()) {
            return Err(malo("el índice del .zip está dañado"));
        }
        let ind = &datos[inicio..inicio + largo];
        let (mut entradas, mut por_crc, mut por_nombre) = (Vec::new(), HashMap::new(), HashMap::new());
        let mut p = 0;
        for _ in 0..n {
            if p + 46 > ind.len() || ind[p..p + 4] != *b"PK\x01\x02" {
                return Err(malo("el índice del .zip está dañado"));
            }
            let (ln, le, lc) = (u16_(ind, p + 28), u16_(ind, p + 30), u16_(ind, p + 32));
            if p + 46 + ln > ind.len() {
                return Err(malo("el índice del .zip está dañado"));
            }
            let e = Entrada {
                nombre: String::from_utf8_lossy(&ind[p + 46..p + 46 + ln]).into_owned(),
                crc: u32_(ind, p + 16) as u32,
                comprimido: u32_(ind, p + 20),
                tam: u32_(ind, p + 24),
                metodo: u16_(ind, p + 10) as u16,
                cifrado: u16_(ind, p + 8) & 1 != 0,
                local: u32_(ind, p + 42),
            };
            p += 46 + ln + le + lc;
            if e.tam == 0 {
                continue;
            }
            let base = e.nombre.rsplit('/').next().unwrap_or("").to_lowercase();
            por_crc.entry(e.crc).or_insert(entradas.len());
            por_nombre.entry(base).or_insert(entradas.len());
            entradas.push(e);
        }
        Ok(Self { datos, entradas, por_crc, por_nombre })
    }

    pub fn tiene_crc(&self, crc: u32) -> bool {
        self.por_crc.contains_key(&crc)
    }

    pub fn tiene(&self, crc: u32, tam: usize) -> bool {
        self.entradas.iter().any(|e| e.crc == crc && e.tam == tam)
    }

    pub fn tiene_nombre(&self, nombre: &str) -> bool {
        self.por_nombre.contains_key(&nombre.to_lowercase())
    }

    pub fn leer_crc(&self, crc: u32) -> Result<Option<Vec<u8>>> {
        self.por_crc.get(&crc).map(|&i| self.leer(i)).transpose()
    }

    pub fn leer_nombre(&self, nombre: &str) -> Result<Option<Vec<u8>>> {
        self.por_nombre.get(&nombre.to_lowercase()).map(|&i| self.leer(i)).transpose()
    }

    fn leer(&self, i: usize) -> Result<Vec<u8>> {
        let e = &self.entradas[i];
        let malo = |m: &str| Error::Zip(format!("{}: {m}", e.nombre));
        if e.cifrado {
            return Err(malo("está protegido con contraseña"));
        }
        if e.tam > MAX_ENTRADA {
            return Err(malo("es demasiado grande"));
        }
        let d = self.datos;
        if e.local.checked_add(30).map_or(true, |f| f > d.len()) || d[e.local..e.local + 4] != *b"PK\x03\x04" {
            return Err(malo("el archivo está dañado"));
        }
        let ini = e.local + 30 + u16_(d, e.local + 26) + u16_(d, e.local + 28);
        let crudo = ini.checked_add(e.comprimido).and_then(|f| d.get(ini..f)).ok_or_else(|| malo("el archivo está incompleto"))?;
        let out = match e.metodo {
            0 => crudo.to_vec(),
            8 => miniz_oxide::inflate::decompress_to_vec_with_limit(crudo, e.tam).map_err(|_| malo("no se pudo descomprimir"))?,
            m => return Err(malo(&format!("usa una compresión que no se admite ({m}); vuelve a comprimirlo como .zip normal"))),
        };
        if out.len() != e.tam {
            return Err(malo("el tamaño no coincide"));
        }
        Ok(out)
    }
}
