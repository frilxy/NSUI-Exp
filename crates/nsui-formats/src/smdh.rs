//! SMDH: títulos por idioma e íconos de 24x24 y 48x48 (RGB565 en mosaico).
use crate::bytes::slice;
use crate::{Error, Result};

pub const SMDH_SIZE: usize = 0x36C0;
pub const LANGUAGES: [&str; 16] = [
    "Japonés", "Inglés", "Francés", "Alemán", "Italiano", "Español", "Chino simplificado", "Coreano",
    "Neerlandés", "Portugués", "Ruso", "Chino tradicional", "?", "?", "?", "?",
];

#[derive(Debug, Clone, Default)]
pub struct Title {
    pub short: String,
    pub long: String,
    pub publisher: String,
}

#[derive(Debug, Clone)]
pub struct Smdh {
    pub titles: Vec<Title>,
    /// 24x24 en RGBA8 (fila por fila).
    pub icon_small: Vec<u8>,
    /// 48x48 en RGBA8 (fila por fila).
    pub icon_large: Vec<u8>,
}

fn utf16z(b: &[u8]) -> String {
    let u: Vec<u16> = b.chunks_exact(2).map(|c| u16::from_le_bytes([c[0], c[1]])).take_while(|&x| x != 0).collect();
    String::from_utf16_lossy(&u)
}

/// Posición (x, y) dentro de un mosaico de 8x8 en orden Morton (Z).
#[inline]
pub fn morton_xy(i: usize) -> (usize, usize) {
    let x = (i & 1) | ((i >> 1) & 2) | ((i >> 2) & 4);
    let y = ((i >> 1) & 1) | ((i >> 2) & 2) | ((i >> 3) & 4);
    (x, y)
}

/// Decodifica una imagen RGB565 en mosaicos de 8x8 a RGBA8 lineal.
pub fn decode_rgb565_tiled(src: &[u8], w: usize, h: usize) -> Vec<u8> {
    let mut out = vec![0u8; w * h * 4];
    let mut i = 0;
    for ty in (0..h).step_by(8) {
        for tx in (0..w).step_by(8) {
            for p in 0..64 {
                let (x, y) = morton_xy(p);
                let v = u16::from_le_bytes([src[i], src[i + 1]]);
                i += 2;
                let (r, g, b) = ((v >> 11) & 31, (v >> 5) & 63, v & 31);
                let o = ((ty + y) * w + tx + x) * 4;
                out[o] = ((r << 3) | (r >> 2)) as u8;
                out[o + 1] = ((g << 2) | (g >> 4)) as u8;
                out[o + 2] = ((b << 3) | (b >> 2)) as u8;
                out[o + 3] = 255;
            }
        }
    }
    out
}

impl Smdh {
    pub fn parse(d: &[u8]) -> Result<Self> {
        let magic: [u8; 4] = slice(d, 0, 4, "SMDH")?.try_into().unwrap();
        if &magic != b"SMDH" {
            return Err(Error::BadMagic { what: "SMDH", found: magic });
        }
        let mut titles = Vec::with_capacity(16);
        for l in 0..16 {
            let o = 0x8 + l * 0x200;
            let t = slice(d, o, 0x200, "SMDH títulos")?;
            titles.push(Title { short: utf16z(&t[..0x80]), long: utf16z(&t[0x80..0x180]), publisher: utf16z(&t[0x180..]) });
        }
        Ok(Self {
            titles,
            icon_small: decode_rgb565_tiled(slice(d, 0x2040, 0x480, "SMDH ícono chico")?, 24, 24),
            icon_large: decode_rgb565_tiled(slice(d, 0x24C0, 0x1200, "SMDH ícono grande")?, 48, 48),
        })
    }

    /// Primer título no vacío, prefiriendo inglés.
    pub fn best_title(&self) -> &Title {
        let en = &self.titles[1];
        if !en.short.is_empty() {
            return en;
        }
        self.titles.iter().find(|t| !t.short.is_empty()).unwrap_or(en)
    }
}
