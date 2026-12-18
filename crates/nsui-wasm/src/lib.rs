//! API mínima para el navegador. Todo ocurre en la memoria de la pestaña:
//! los bytes del CIA nunca salen del dispositivo.
use nsui_formats::{cia::Cia, exefs::ExeFs, lz, ncch::Ncch, romfs, sha256_hex, smdh::Smdh};
use wasm_bindgen::prelude::*;

fn js(e: impl std::fmt::Display) -> JsError {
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

// ------------------------------------------------------------------ Motor GBA

use nsui_core::banner::gba::{self as gba_banner, GbaBanner, DEFAULT_FRAME_COLOR};
use nsui_core::footer::{render_footer, FooterText};
use nsui_core::gba::cart::{cart_info, game_meta, save_options};
use nsui_core::gba::{build_art, export_cia, ColorConfig, GbaDbs, GbaProject, Method, PIXEL_PERFECT, RECOMMENDED};
use nsui_core::gfx::{load_image, RgbaImage};
use nsui_core::icon::{compose_icon, IconFrame};
use nsui_core::Assets;
use serde::Deserialize;

/// Recursos que necesita GBA (los opcionales están marcados con `?`).
const GBA_ASSETS: [&str; 22] = [
    "base_cia_gba_vc", "base_cia_gba_mgba", "base_cia_gba_gpsp", "code_bin_footer_gba",
    "code_bin_gba_color_patch_original", "code_bin_gba_color_patch_dark1", "code_bin_gba_color_patch_dark2",
    "db_mame_gba", "db_savetype_gba", "retroarch_cfg", "icon_bin_template",
    "icon_24_frame_nintendo", "icon_48_frame_nintendo", "?icon_24_frame_sega", "?icon_48_frame_sega",
    "banner_cgfx_gba", "banner_cbmd_gba", "banner_bcwav_gba",
    "banner_cgfx_frame_color_gba_mask", "banner_cgfx_frame_color_gba_original",
    "banner_cgfx_inner_png_gba_original", "footer_banner_preview",
];
const GBA_ASSETS_EXTRA: [&str; 1] = ["banner_cgfx_inner_png_gba_mask"];

#[derive(Deserialize, Default)]
#[serde(default)]
struct GbaOptions {
    method: String,
    title_id: String,
    product_code: String,
    short_name: String,
    long_name: String,
    publisher: String,
    icon_frame: String,
    icon_fit_height: bool,
    banner_fit_height: bool,
    banner_offset_x: i32,
    banner_offset_y: i32,
    frame_color: String,
    footer1: String,
    footer2: String,
    footer_brightness: Option<u8>,
    save_index: Option<i32>,
    ghosting: u8,
    color: String,
    pixel_perfect: bool,
    bilinear: Option<bool>,
    rewind: bool,
    autosave: Option<bool>,
    hide_activity: bool,
    version_minor: u8,
    version_micro: u8,
    fix_product_code: Option<bool>,
}



fn hex_color(s: &str) -> [u8; 3] {
    u32::from_str_radix(s.trim_start_matches('#'), 16).map(|v| [(v >> 16) as u8, (v >> 8) as u8, v as u8]).unwrap_or(DEFAULT_FRAME_COLOR)
}

#[wasm_bindgen]
pub struct Engine {
    assets: Assets,
    dbs: Option<GbaDbs>,
    icon_image: Option<RgbaImage>,
    banner_image: Option<RgbaImage>,
    font: Option<Vec<u8>>,
}

#[wasm_bindgen]
impl Engine {
    #[wasm_bindgen(constructor)]
    pub fn new() -> Engine {
        Engine { assets: Assets::new(), dbs: None, icon_image: None, banner_image: None, font: None }
    }

    /// Agrega un recurso (nombre de archivo tal cual, p. ej. `base_cia_gba_vc` o `icon_48_frame_nintendo.png`).
    pub fn add_asset(&mut self, name: String, data: Vec<u8>) {
        if name.starts_with("db_") {
            self.dbs = None;
        }
        self.assets.insert(name, data);
    }

    /// ¿Este nombre de archivo es un recurso que usa NSUI-Exp?
    pub fn is_known_asset(name: &str) -> bool {
        // Se aceptan los recursos tal como los guarda NSUI o ya convertidos a .png.
        let base = name.strip_suffix(".png").unwrap_or(name);
        GBA_ASSETS.iter().chain(GBA_ASSETS_EXTRA.iter()).any(|a| a.trim_start_matches('?') == base)
    }

    /// Todos los recursos de GBA (JSON: [{nombre, opcional}]).
    pub fn gba_asset_list() -> String {
        let v: Vec<serde_json::Value> = GBA_ASSETS
            .iter()
            .map(|a| serde_json::json!({ "name": a.trim_start_matches('?'), "optional": a.starts_with('?') }))
            .collect();
        serde_json::to_string(&v).unwrap()
    }

    pub fn has_asset(&self, name: &str) -> bool {
        self.assets.contains(name) || self.assets.contains(&format!("{name}.png"))
    }

    /// Recursos obligatorios de GBA que faltan (JSON: lista de nombres).
    pub fn missing_gba(&self) -> String {
        let m: Vec<&str> = GBA_ASSETS.iter().filter(|a| !a.starts_with('?') && !self.has_asset(a)).copied().collect();
        serde_json::to_string(&m).unwrap()
    }

    fn dbs(&mut self) -> &GbaDbs {
        if self.dbs.is_none() {
            self.dbs = Some(GbaDbs::load(&self.assets));
        }
        self.dbs.as_ref().unwrap()
    }

    /// Imagen del ícono (PNG/JPEG). Vacío = quitarla.
    pub fn set_icon_image(&mut self, data: &[u8]) -> Result<(), JsError> {
        self.icon_image = if data.is_empty() { None } else { Some(load_image(data).map_err(js)?) };
        Ok(())
    }

    pub fn set_banner_image(&mut self, data: &[u8]) -> Result<(), JsError> {
        self.banner_image = if data.is_empty() { None } else { Some(load_image(data).map_err(js)?) };
        Ok(())
    }

    /// Fuente TTF/OTF para el pie. Vacío = la incluida.
    pub fn set_footer_font(&mut self, data: &[u8]) {
        self.font = if data.is_empty() { None } else { Some(data.to_vec()) };
    }

    /// Lo que se sabe de la ROM (JSON).
    pub fn gba_rom_info(&mut self, rom: &[u8]) -> String {
        let dbs = self.dbs();
        let info = cart_info(rom, dbs.mame.as_ref(), dbs.savetypes.as_ref());
        let meta = dbs.mame.as_ref().and_then(|m| game_meta(rom, m)).unwrap_or_default();
        let (opts, def) = save_options(info.save_type, info.has_rtc);
        let title: String = rom.get(0xA0..0xAC).unwrap_or(&[]).iter().take_while(|&&b| b != 0).map(|&b| if (0x20..0x7F).contains(&b) { b as char } else { '?' }).collect();
        let serial: String = rom.get(0xAC..0xB0).unwrap_or(&[]).iter().map(|&b| if b.is_ascii_alphanumeric() { b as char } else { 'X' }).collect();
        serde_json::json!({
            "size": rom.len(),
            "crc32": format!("{:08X}", crc32fast_hash(rom)),
            "internal_title": title.trim(),
            "serial": serial.to_uppercase(),
            "save_type": format!("{:?}", info.save_type),
            "has_rtc": info.has_rtc,
            "found_in_db": info.found_in_db,
            "save_options": opts,
            "save_default": def,
            "db_name": meta.description,
            "db_year": meta.year,
            "db_publisher": meta.publisher,
        })
        .to_string()
    }

    fn project(&self, rom: Vec<u8>, o: &GbaOptions) -> GbaProject {
        let method = match o.method.as_str() {
            "mgba" => Method::MgbaForwarder,
            "gpsp" => Method::GpspForwarder,
            _ => Method::VirtualConsole,
        };
        let mut p = GbaProject::new(rom, method);
        p.title_id = o.title_id.clone();
        p.product_code = o.product_code.clone();
        p.short_name = o.short_name.clone();
        p.long_name = o.long_name.clone();
        p.publisher = o.publisher.clone();
        p.minor = o.version_minor;
        p.micro = o.version_micro;
        p.icon_image = self.icon_image.clone();
        p.icon_frame = match o.icon_frame.as_str() {
            "sega" => IconFrame::Sega,
            "none" => IconFrame::None,
            _ => IconFrame::Nintendo,
        };
        p.icon_fit_by_height = o.icon_fit_height;
        p.banner = self.banner_spec(o);
        p.footer_font = self.font.clone();
        p.hide_from_activity_log = o.hide_activity;
        if let Some(i) = o.save_index {
            p.save_type_index = i;
        }
        p.ghosting = o.ghosting;
        p.color = match o.color.as_str() {
            "dark1" => ColorConfig::Darker1,
            "dark2" => ColorConfig::Darker2,
            _ => ColorConfig::Original,
        };
        let (w, h) = if o.pixel_perfect { PIXEL_PERFECT } else { RECOMMENDED };
        p.retroarch.screen_width = w;
        p.retroarch.screen_height = h;
        p.retroarch.bilinear_filter = o.bilinear.unwrap_or(true);
        p.retroarch.rewind = o.rewind;
        p.retroarch.auto_save_and_load = o.autosave.unwrap_or(true);
        p.legacy_product_code = !o.fix_product_code.unwrap_or(true);
        p
    }

    fn banner_spec(&self, o: &GbaOptions) -> GbaBanner {
        GbaBanner {
            inner: self.banner_image.clone(),
            fit_by_height: o.banner_fit_height,
            offset_x: o.banner_offset_x.clamp(-100, 100),
            offset_y: o.banner_offset_y.clamp(-100, 100),
            frame_color: if o.frame_color.is_empty() { DEFAULT_FRAME_COLOR } else { hex_color(&o.frame_color) },
            footer: FooterText {
                line1: if o.footer1.trim().is_empty() { o.short_name.clone() } else { o.footer1.clone() },
                line2: o.footer2.clone(),
                brightness: o.footer_brightness.unwrap_or(32),
                ..FooterText::default()
            },
            footer_image: None,
        }
    }

    /// Ícono de 48×48 en RGBA.
    pub fn preview_icon(&self, options: &str) -> Result<Vec<u8>, JsError> {
        let o: GbaOptions = serde_json::from_str(options).map_err(js)?;
        let p = self.project(Vec::new(), &o);
        Ok(compose_icon(&self.assets, p.icon_image.as_ref(), p.icon_frame, p.icon_fit_by_height, 48, true).map_err(js)?.into_raw())
    }

    /// Cara del cartucho (128×128) seguida del pie (256×64), en RGBA.
    pub fn preview_banner(&self, options: &str) -> Result<Vec<u8>, JsError> {
        let o: GbaOptions = serde_json::from_str(options).map_err(js)?;
        let b = self.banner_spec(&o);
        let mut out = gba_banner::front_texture(&self.assets, &b).map_err(js)?.into_raw();
        out.extend(render_footer(&self.assets, &b.footer, self.font.as_deref()).map_err(js)?.into_raw());
        Ok(out)
    }

    /// Arma el CIA. Devuelve el archivo; los avisos quedan en `last_report()`.
    pub fn export_gba(&mut self, rom: Vec<u8>, options: &str) -> Result<Vec<u8>, JsError> {
        let o: GbaOptions = serde_json::from_str(options).map_err(js)?;
        let p = self.project(rom, &o);
        self.dbs();
        let out = export_cia(&p, &self.assets, self.dbs.as_ref().unwrap()).map_err(js)?;
        LAST_REPORT.with(|r| {
            *r.borrow_mut() = serde_json::json!({
                "warnings": out.warnings,
                "save_type": format!("{:?}", out.cart.save_type),
                "size": out.cia.len(),
            })
            .to_string()
        });
        let _ = build_art;
        Ok(out.cia)
    }

    pub fn last_report(&self) -> String {
        LAST_REPORT.with(|r| r.borrow().clone())
    }
}

impl Default for Engine {
    fn default() -> Self {
        Self::new()
    }
}

thread_local! {
    static LAST_REPORT: std::cell::RefCell<String> = std::cell::RefCell::new(String::from("{}"));
}

fn crc32fast_hash(d: &[u8]) -> u32 {
    // CRC32 estándar (el mismo que usa la base de datos).
    let mut c = 0xFFFF_FFFFu32;
    for &b in d {
        c ^= b as u32;
        for _ in 0..8 {
            c = if c & 1 != 0 { (c >> 1) ^ 0xEDB8_8320 } else { c >> 1 };
        }
    }
    !c
}
