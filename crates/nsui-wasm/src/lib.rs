//! API mínima para el navegador. Todo ocurre en la memoria de la pestaña:
//! los bytes del CIA nunca salen del dispositivo.
use nsui_formats::{cia::Cia, exefs::ExeFs, lz, ncch::Ncch, romfs, sha256_hex, smdh::Smdh, Error};
use wasm_bindgen::prelude::*;

fn js(e: Error) -> JsError {
    JsError::new(&e.to_string())
}

fn esc(s: &str) -> String {
    let mut o = String::with_capacity(s.len() + 2);
    o.push('"');
    for c in s.chars() {
        match c {
            '"' => o.push_str("\\\""),
            '\\' => o.push_str("\\\\"),
            '\n' => o.push_str("\\n"),
            '\r' => o.push_str("\\r"),
            '\t' => o.push_str("\\t"),
            c if (c as u32) < 0x20 => o.push_str(&format!("\\u{:04x}", c as u32)),
            c => o.push(c),
        }
    }
    o.push('"');
    o
}

/// Versión del motor.
#[wasm_bindgen]
pub fn engine_version() -> String {
    env!("CARGO_PKG_VERSION").to_string()
}

/// Analiza un CIA y devuelve un JSON con su información.
#[wasm_bindgen]
pub fn inspect_cia(data: &[u8]) -> Result<String, JsError> {
    let cia = Cia::parse(data).map_err(js)?;
    let hash_ok = cia.verify_contents().is_ok();
    let content0 = cia.content(0).map_err(js)?;
    let ncch = Ncch::parse(content0).map_err(js)?;
    let mut j = String::from("{");
    j += &format!("\"title_id\":{},", esc(&format!("{:016X}", cia.tmd.title_id)));
    j += &format!("\"product_code\":{},", esc(&ncch.header.product_code));
    j += &format!("\"size\":{},", data.len());
    j += &format!("\"contents\":{},", cia.tmd.contents.len());
    j += &format!("\"tmd_hash_ok\":{hash_ok},");
    j += &format!("\"title_version\":{},", cia.tmd.title_version);
    let mut title = (String::new(), String::new(), String::new());
    let mut files = Vec::new();
    if let Some(ex) = ncch.exefs().map_err(js)? {
        let exefs = ExeFs::parse(ex).map_err(js)?;
        let compressed = ncch.exheader.as_ref().map(|x| x.compressed_code).unwrap_or(false);
        for e in &exefs.entries {
            let size = if e.name == ".code" && compressed {
                lz::blz_decompress(e.data).map(|v| v.len()).unwrap_or(e.data.len())
            } else {
                e.data.len()
            };
            files.push(format!("{{\"area\":\"ExeFS\",\"path\":{},\"size\":{}}}", esc(&e.name), size));
            if e.name == "icon" {
                if let Ok(s) = Smdh::parse(e.data) {
                    let t = s.best_title();
                    title = (t.short.clone(), t.long.clone(), t.publisher.clone());
                }
            }
        }
    }
    if let Some(r) = ncch.romfs().map_err(js)? {
        for f in romfs::list_files(r).map_err(js)? {
            files.push(format!("{{\"area\":\"RomFS\",\"path\":{},\"size\":{}}}", esc(&f.path), f.data.len()));
        }
    }
    j += &format!("\"title\":{{\"short\":{},\"long\":{},\"publisher\":{}}},", esc(&title.0), esc(&title.1), esc(&title.2));
    j += &format!("\"files\":[{}],", files.join(","));
    j += &format!("\"sha256\":{}", esc(&sha256_hex(data)));
    j.push('}');
    Ok(j)
}

/// Ícono grande (48x48) en RGBA8, o vacío si el CIA no trae ícono válido.
#[wasm_bindgen]
pub fn cia_icon_rgba(data: &[u8]) -> Vec<u8> {
    (|| -> Option<Vec<u8>> {
        let cia = Cia::parse(data).ok()?;
        let ncch = Ncch::parse(cia.content(0).ok()?).ok()?;
        let exefs = ExeFs::parse(ncch.exefs().ok()??).ok()?;
        Some(Smdh::parse(exefs.get("icon")?.data).ok()?.icon_large)
    })()
    .unwrap_or_default()
}
