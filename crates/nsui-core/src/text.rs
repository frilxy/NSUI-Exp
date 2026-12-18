//! Utilidades de texto que replican el comportamiento de NSUI (.NET).
use unicode_normalization::{char::is_combining_mark, UnicodeNormalization};

/// `Utils.RemoveDiacritics`: NFD, quita marcas sin espacio, NFC.
pub fn remove_diacritics(s: &str) -> String {
    let d: String = s.nfd().filter(|c| !is_nonspacing_mark(*c)).collect();
    d.nfc().collect()
}

fn is_nonspacing_mark(c: char) -> bool {
    // Mn de .NET; `is_combining_mark` cubre Mn/Mc/Me, los Mc/Me casi no aparecen tras NFD de nombres.
    is_combining_mark(c) && !matches!(c, '\u{0903}' | '\u{093B}' | '\u{093E}'..='\u{0940}' | '\u{0949}'..='\u{094C}' | '\u{20DD}'..='\u{20E0}' | '\u{20E2}'..='\u{20E4}')
}

/// `PlatformCommonUtils.GetSafeGameName`.
pub fn safe_game_name(s: &str) -> String {
    remove_diacritics(s)
        .replace(' ', "_")
        .replace('\n', "_")
        .to_lowercase()
        .chars()
        .filter(|c| c.is_ascii_digit() || c.is_ascii_lowercase() || *c == '.' || *c == '_')
        .collect()
}

/// `Encoding.UTF8.GetString(Encoding.GetEncoding(1252).GetBytes(s))`, que NSUI
/// aplica a todo lo que lee de las bases de datos.
pub fn cp1252_roundtrip_as_utf8(s: &str) -> String {
    let bytes: Vec<u8> = s.chars().map(cp1252_byte).collect();
    String::from_utf8_lossy(&bytes).into_owned()
}

fn cp1252_byte(c: char) -> u8 {
    let u = c as u32;
    if u < 0x80 || (0xA0..=0xFF).contains(&u) {
        return u as u8;
    }
    const HIGH: [(u32, u8); 27] = [
        (0x20AC, 0x80), (0x201A, 0x82), (0x0192, 0x83), (0x201E, 0x84), (0x2026, 0x85), (0x2020, 0x86), (0x2021, 0x87),
        (0x02C6, 0x88), (0x2030, 0x89), (0x0160, 0x8A), (0x2039, 0x8B), (0x0152, 0x8C), (0x017D, 0x8E), (0x2018, 0x91),
        (0x2019, 0x92), (0x201C, 0x93), (0x201D, 0x94), (0x2022, 0x95), (0x2013, 0x96), (0x2014, 0x97), (0x02DC, 0x98),
        (0x2122, 0x99), (0x0161, 0x9A), (0x203A, 0x9B), (0x0153, 0x9C), (0x017E, 0x9E), (0x0178, 0x9F),
    ];
    if let Some(&(_, b)) = HIGH.iter().find(|(c2, _)| *c2 == u) {
        return b;
    }
    // .NET usa "best fit" para algunos caracteres; para el resto, '?'.
    let base: String = c.to_string().nfd().filter(|c| (*c as u32) < 0x100).collect();
    match base.chars().next() {
        Some(b) if (b as u32) < 0x80 => b as u8,
        _ => b'?',
    }
}

/// Quita `[...]`, `"..."`, `'...'` y `(...)` (regex voraz de NSUI) y recorta.
pub fn strip_brackets(s: &str) -> String {
    let chars: Vec<char> = s.chars().collect();
    let mut out = String::new();
    let mut i = 0;
    while i < chars.len() {
        let close = match chars[i] {
            '[' => Some(']'),
            '"' => Some('"'),
            '\'' => Some('\''),
            '(' => Some(')'),
            _ => None,
        };
        if let Some(cl) = close {
            // `.*` voraz sin saltos de línea: último cierre antes del próximo '\n'.
            let end_line = chars[i + 1..].iter().position(|&c| c == '\n').map(|p| i + 1 + p).unwrap_or(chars.len());
            if let Some(j) = (i + 1..end_line).rev().find(|&j| chars[j] == cl) {
                i = j + 1;
                continue;
            }
        }
        out.push(chars[i]);
        i += 1;
    }
    out.trim().to_string()
}

#[cfg(test)]
mod tests {
    use super::*;
    #[test]
    fn nombres_seguros() {
        assert_eq!(safe_game_name("Kirby & The Amazing Mirror"), "kirby__the_amazing_mirror");
        assert_eq!(safe_game_name("Pokémon Mystery Dungeon: Red"), "pokemon_mystery_dungeon_red");
        assert_eq!(strip_brackets("Harry Potter (USA, Euro) [b]"), "Harry Potter");
    }
}
