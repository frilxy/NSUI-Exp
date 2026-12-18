//! Detección del tipo de guardado de un cartucho de GBA (`GetGBACartInfo`).
use crate::db::{between, XmlDb};
use crate::text::{remove_diacritics, strip_brackets};
use sha1::{Digest, Sha1};

#[derive(Clone, Copy, Debug, PartialEq, Eq)]
pub enum SaveType {
    Eeprom8kNoAlt,
    Eeprom8kAlt,
    Eeprom64kNoAlt,
    Eeprom64kAlt,
    SomeEepromNoAlt,
    SomeEepromAlt,
    SomeEeprom64k,
    SomeEeprom8k,
    SramFram,
    SomeFlash512,
    SomeFlash512NoAtmel,
    SomeFlash1m,
    None,
    Unknown,
}

#[derive(Clone, Debug)]
pub struct CartInfo {
    pub rom_size: u32,
    pub save_type: SaveType,
    pub has_rtc: bool,
    /// Entrada de la base de datos MAME encontrada (si hubo).
    pub found_in_db: bool,
}

pub fn next_pow2(x: u32) -> u32 {
    let mut x = x.wrapping_sub(1);
    x |= x >> 1;
    x |= x >> 2;
    x |= x >> 4;
    x |= x >> 8;
    x |= x >> 16;
    x.wrapping_add(1)
}

/// `mame` = base `db_mame_gba`, `savetypes` = base `db_savetype_gba`.
pub fn cart_info(data: &[u8], mame: Option<&XmlDb>, savetypes: Option<&XmlDb>) -> CartInfo {
    let mut info = CartInfo { rom_size: data.len() as u32, save_type: SaveType::Eeprom8kNoAlt, has_rtc: false, found_in_db: false };
    if let Some(mame) = mame {
        if let Some((st, rtc)) = from_db(data, mame, savetypes) {
            info.save_type = st;
            info.has_rtc = rtc;
            info.found_in_db = true;
            return info;
        }
    }
    info.save_type = from_signature(data);
    info
}

fn from_db(data: &[u8], mame: &XmlDb, savetypes: Option<&XmlDb>) -> Option<(SaveType, bool)> {
    let crc = format!("{:08x}", crc32fast::hash(data));
    let mut padded = data.to_vec();
    padded.resize(data.len().max(next_pow2(data.len() as u32) as usize), 0xFF);
    let sha1: String = Sha1::digest(&padded).iter().map(|b| format!("{b:02x}")).collect();
    let serial: String = data
        .get(172..176)
        .map(|s| s.iter().map(|&b| if b < 0x80 { b as char } else { '?' }).collect::<String>().to_uppercase())
        .unwrap_or_default();
    let meta = mame
        .find("AGB-", &serial, "")
        .or_else(|| mame.find("crc=\"", &crc, "\""))
        .or_else(|| mame.find("sha1=\"", &sha1, "\""))?;
    let rtc = meta.contains(" RTC");
    // En NSUI una excepción aquí (sin <description>) cae a la detección por firma.
    let desc = between("<description>", "</description>", &meta)?;
    let keyword = strip_brackets(&remove_diacritics(desc));
    let mut st = if meta.contains("value=\"gba_eeprom_64k") {
        SaveType::SomeEeprom64k
    } else if meta.contains("value=\"gba_eeprom") {
        SaveType::SomeEeprom8k
    } else if meta.contains("value=\"gba_sram") {
        SaveType::SramFram
    } else if meta.contains("value=\"gba_flash_1m") {
        SaveType::SomeFlash1m
    } else if meta.contains("value=\"gba_flash") {
        SaveType::SomeFlash512
    } else {
        SaveType::None
    };
    if matches!(st, SaveType::SomeEeprom64k | SaveType::SomeEeprom8k | SaveType::SomeFlash512) {
        if let Some(raw) = savetypes.and_then(|db| db.find("- ", &keyword, "<")) {
            let t = between("<savetype>", "</savetype>", &raw)?.to_uppercase();
            let alt = t == "EEPROM_V125" || t == "EEPROM_V126";
            st = match st {
                SaveType::SomeEeprom64k if alt => SaveType::Eeprom64kAlt,
                SaveType::SomeEeprom64k => SaveType::Eeprom64kNoAlt,
                SaveType::SomeEeprom8k if alt => SaveType::Eeprom8kAlt,
                SaveType::SomeEeprom8k => SaveType::Eeprom8kNoAlt,
                SaveType::SomeFlash512 if matches!(t.as_str(), "FLASH512_V130" | "FLASH512_V131" | "FLASH512_V133") => SaveType::SomeFlash512NoAtmel,
                other => other,
            };
        }
    }
    Some((st, rtc))
}

fn find(data: &[u8], needle: &[u8]) -> Option<usize> {
    data.windows(needle.len()).position(|w| w == needle)
}

fn from_signature(data: &[u8]) -> SaveType {
    let s = |at: usize, n: usize| data.get(at..at + n).map(|b| b.to_vec()).unwrap_or_default();
    if let Some(p) = find(data, b"EEPROM_V") {
        let v = s(p, 11);
        if v == b"EEPROM_V125" || v == b"EEPROM_V126" {
            SaveType::SomeEepromAlt
        } else {
            SaveType::SomeEepromNoAlt
        }
    } else if find(data, b"SRAM_V").is_some() {
        SaveType::SramFram
    } else if find(data, b"FLASH1M_V").is_some() {
        SaveType::SomeFlash1m
    } else if let Some(p) = find(data, b"FLASH512_V") {
        match s(p, 13).as_slice() {
            b"FLASH512_V130" | b"FLASH512_V131" | b"FLASH512_V133" => SaveType::SomeFlash512NoAtmel,
            _ => SaveType::SomeFlash512,
        }
    } else if find(data, b"FLASH_V").is_some() {
        SaveType::SomeFlash512
    } else {
        SaveType::Unknown
    }
}

/// Valor de guardado que va en el pie del `code.bin` de la VC
/// (`GetSaveTypeFlagByIndex`). `index` es la opción elegida por el usuario
/// (`GBAVCSaveTypesIndex`), 0 si no se eligió nada.
pub fn vc_save_flag(index: i32, st: SaveType, rtc: bool) -> u8 {
    let i = index;
    match st {
        SaveType::Eeprom8kNoAlt => 0,
        SaveType::Eeprom8kAlt => 1,
        SaveType::Eeprom64kNoAlt => 2,
        SaveType::Eeprom64kAlt => 3,
        SaveType::SomeEepromNoAlt => if i >= 2 { 2 } else { (i * 2) as u8 },
        SaveType::SomeEepromAlt => if i >= 2 { 3 } else { (i * 2 + 1) as u8 },
        SaveType::SomeEeprom8k => if i < 2 { i as u8 } else { 0 },
        SaveType::SomeEeprom64k => if i >= 2 { 2 } else { (i + 2) as u8 },
        SaveType::SomeFlash512 => if i >= 6 { if rtc { 8 } else { 9 } } else { (i + 4) as u8 },
        SaveType::SomeFlash512NoAtmel => if i >= 4 { if rtc { 8 } else { 9 } } else { (i + 6) as u8 },
        SaveType::SomeFlash1m => if i >= 4 { if rtc { 10 } else { 11 } } else { (i + 10) as u8 },
        SaveType::SramFram => 14,
        SaveType::None | SaveType::Unknown => 15,
    }
}

/// Opciones del menú de guardado de la VC y la que NSUI elegía por defecto
/// (`GBAProjectProperties.VirtualConsoleInjectable`).
pub fn save_options(st: SaveType, rtc: bool) -> (Vec<&'static str>, i32) {
    use SaveType::*;
    match st {
        Eeprom8kNoAlt => (vec!["EEPROM 8k"], 0),
        Eeprom8kAlt => (vec!["EEPROM 8k (alt)"], 0),
        Eeprom64kNoAlt => (vec!["EEPROM 64k"], 0),
        Eeprom64kAlt => (vec!["EEPROM 64k (alt)"], 0),
        SomeEepromNoAlt => (vec!["EEPROM 8k", "EEPROM 64k"], 1),
        SomeEepromAlt => (vec!["EEPROM 8k (alt)", "EEPROM 64k (alt)"], 1),
        SomeEeprom8k => (vec!["EEPROM 8k", "EEPROM 8k (alt)"], 0),
        SomeEeprom64k => (vec!["EEPROM 64k", "EEPROM 64k (alt)"], 0),
        SomeFlash512 => (
            vec![
                "Flash 512k (Atmel, ID: 0x3D1F) + RTC",
                "Flash 512k (Atmel, ID: 0x3D1F)",
                "Flash 512k (SST, ID: 0xD4BF) + RTC",
                "Flash 512k (SST, ID: 0xD4BF)",
                "Flash 512k (Panasonic, ID: 0x1B32) + RTC",
                "Flash 512k (Panasonic, ID: 0x1B32)",
            ],
            if rtc { 4 } else { 5 },
        ),
        SomeFlash512NoAtmel => (
            vec![
                "Flash 512k (SST, ID: 0xD4BF) + RTC",
                "Flash 512k (SST, ID: 0xD4BF)",
                "Flash 512k (Panasonic, ID: 0x1B32) + RTC",
                "Flash 512k (Panasonic, ID: 0x1B32)",
            ],
            if rtc { 2 } else { 3 },
        ),
        SomeFlash1m => (
            vec![
                "Flash 1Mbit (Macronix, ID: 0x09C2) + RTC",
                "Flash 1Mbit (Macronix, ID: 0x09C2)",
                "Flash 1Mbit (Sanyo, ID: 0x1362) + RTC",
                "Flash 1Mbit (Sanyo, ID: 0x1362)",
            ],
            if rtc { 0 } else { 1 },
        ),
        SramFram => (vec!["SRAM/FRAM 128k"], 0),
        None => (vec!["Ninguno"], 0),
        Unknown => (vec!["Desconocido"], 0),
    }
}

/// Datos del juego en la base MAME, para sugerir nombre, año y editor.
#[derive(Clone, Debug, Default)]
pub struct GameMeta {
    pub description: String,
    pub year: String,
    pub publisher: String,
    pub serial: String,
}

fn unescape(s: &str) -> String {
    s.replace("&lt;", "<").replace("&gt;", ">").replace("&quot;", "\"").replace("&apos;", "'").replace("&amp;", "&")
}

pub fn game_meta(data: &[u8], mame: &XmlDb) -> Option<GameMeta> {
    let crc = format!("{:08x}", crc32fast::hash(data));
    let serial: String = data
        .get(172..176)
        .map(|s| s.iter().map(|&b| if b < 0x80 { b as char } else { '?' }).collect::<String>().to_uppercase())
        .unwrap_or_default();
    let meta = mame.find_text("AGB-", &serial, "").or_else(|| mame.find_text("crc=\"", &crc, "\""))?;
    Some(GameMeta {
        description: unescape(between("<description>", "</description>", &meta).unwrap_or_default()),
        year: unescape(between("<year>", "</year>", &meta).unwrap_or_default()),
        publisher: unescape(between("<publisher>", "</publisher>", &meta).unwrap_or_default()),
        serial,
    })
}
