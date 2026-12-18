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

// ------------------------------------------------------------- Motor completo

use nsui_core::banner::styles::{self, BannerStyle};
use nsui_core::console::{self, asset_requirements, method_ready, Project};
use nsui_core::db::XmlDb;
use nsui_core::footer::FooterText;
use nsui_core::gba::cart::{cart_info, game_meta as gba_meta, save_options};
use nsui_core::gba::{ColorConfig, GbaDbs};
use nsui_core::gfx::{load_image, RgbaImage};
use nsui_core::icon::{compose_icon, IconFrame};
use nsui_core::platform::{Platform, ALL};
use nsui_core::retroarch::Overscan;
use nsui_core::Assets;
use serde::Deserialize;
use std::collections::HashMap;

#[derive(Deserialize, Default)]
#[serde(default)]
struct Options {
    platform: String,
    method: String,
    rom_ext: String,
    title_id: String,
    product_code: String,
    short_name: String,
    long_name: String,
    publisher: String,
    icon_frame: String,
    icon_fit_height: bool,
    banner_style: String,
    banner_fit_height: bool,
    banner_offset_x: i32,
    banner_offset_y: i32,
    frame_color: String,
    cart_color: String,
    footer1: String,
    footer2: String,
    footer_brightness: Option<u8>,
    save_index: Option<i32>,
    color: String,
    pixel_perfect: Option<bool>,
    bilinear: Option<bool>,
    rewind: bool,
    autosave: Option<bool>,
    overscan: bool,
    overscan_h: bool,
    overscan_v: bool,
    overscan_stretch: bool,
    hide_activity: bool,
    version_minor: u8,
    version_micro: u8,
    fix_product_code: Option<bool>,
}

fn hex_color(s: &str, def: [u8; 3]) -> [u8; 3] {
    if s.is_empty() {
        return def;
    }
    u32::from_str_radix(s.trim_start_matches('#'), 16).map(|v| [(v >> 16) as u8, (v >> 8) as u8, v as u8]).unwrap_or(def)
}

fn platform(id: &str) -> Result<Platform, JsError> {
    Platform::from_id(id).ok_or_else(|| JsError::new(&format!("consola desconocida: {id}")))
}

#[wasm_bindgen]
pub struct Engine {
    assets: Assets,
    gba_dbs: Option<GbaDbs>,
    dbs: HashMap<String, Option<XmlDb>>,
    icon_image: Option<RgbaImage>,
    banner_image: Option<RgbaImage>,
    font: Option<Vec<u8>>,
}

#[wasm_bindgen]
impl Engine {
    #[wasm_bindgen(constructor)]
    pub fn new() -> Engine {
        Engine { assets: Assets::new(), gba_dbs: None, dbs: HashMap::new(), icon_image: None, banner_image: None, font: None }
    }

    /// Agrega un recurso (nombre de archivo tal cual; `.png` opcional).
    pub fn add_asset(&mut self, name: String, data: Vec<u8>) {
        if name.starts_with("db_") {
            self.gba_dbs = None;
            self.dbs.clear();
        }
        self.assets.insert(name, data);
    }

    /// ¿Este nombre de archivo es un recurso que usa NSUI-Exp?
    pub fn is_known_asset(name: &str) -> bool {
        let base = name.strip_suffix(".png").unwrap_or(name);
        ALL.iter().any(|p| asset_requirements(*p).iter().any(|(n, _)| *n == base)) || base == "tool_bannertool"
    }

    pub fn has_asset(&self, name: &str) -> bool {
        self.assets.contains(name) || self.assets.contains(&format!("{name}.png"))
            || (name == styles::FLAT_TEMPLATE && self.assets.contains("tool_bannertool"))
    }

    /// Recursos de una consola (JSON: [{name, required, ok}]).
    pub fn asset_list(&self, platform_id: &str) -> Result<String, JsError> {
        let p = platform(platform_id)?;
        let v: Vec<serde_json::Value> = asset_requirements(p)
            .into_iter()
            .map(|(n, r)| serde_json::json!({ "name": n, "required": r, "ok": self.has_asset(n) }))
            .collect();
        Ok(serde_json::to_string(&v).unwrap())
    }

    /// Recursos obligatorios que faltan (JSON: lista de nombres).
    pub fn missing(&self, platform_id: &str) -> Result<String, JsError> {
        let p = platform(platform_id)?;
        let m: Vec<&str> = asset_requirements(p).into_iter().filter(|(n, r)| *r && !self.has_asset(n)).map(|(n, _)| n).collect();
        Ok(serde_json::to_string(&m).unwrap())
    }

    /// Consolas, métodos y estilos (JSON).
    pub fn platforms() -> String {
        let v: Vec<serde_json::Value> = ALL
            .iter()
            .map(|p| {
                let methods: Vec<serde_json::Value> = p
                    .methods()
                    .iter()
                    .map(|m| serde_json::json!({ "id": m.id, "name": m.name, "kind": format!("{:?}", m.kind), "note": m.note, "ready": method_ready(*p, m) }))
                    .collect();
                let styles: Vec<serde_json::Value> = p
                    .banner_styles()
                    .iter()
                    .map(|s| serde_json::json!({ "id": s.id(), "name": s.name(), "frame_color": s.uses_frame_color(), "cart_color": s.uses_cart_color() }))
                    .collect();
                let c = |c: [u8; 3]| format!("#{:02x}{:02x}{:02x}", c[0], c[1], c[2]);
                serde_json::json!({
                    "id": p.id(), "name": p.name(), "extensions": p.extensions(), "methods": methods, "banner_styles": styles,
                    "frame_color": c(p.default_frame_color()), "cart_color": c(p.default_cart_color()),
                    "pixel_perfect": p.pixel_perfect(), "recommended": p.recommended(), "libretro": p.libretro_system(),
                    "overscan": p.checks_overscan(), "product_prefix": p.product_prefix(),
                })
            })
            .collect();
        serde_json::to_string(&v).unwrap()
    }

    pub fn platform_for_extension(ext: &str) -> String {
        Platform::from_extension(ext).map(|p| p.id().to_string()).unwrap_or_default()
    }

    pub fn set_icon_image(&mut self, data: &[u8]) -> Result<(), JsError> {
        self.icon_image = if data.is_empty() { None } else { Some(load_image(data).map_err(js)?) };
        Ok(())
    }

    pub fn set_banner_image(&mut self, data: &[u8]) -> Result<(), JsError> {
        self.banner_image = if data.is_empty() { None } else { Some(load_image(data).map_err(js)?) };
        Ok(())
    }

    pub fn set_footer_font(&mut self, data: &[u8]) {
        self.font = if data.is_empty() { None } else { Some(data.to_vec()) };
    }

    fn gba_dbs(&mut self) -> &GbaDbs {
        if self.gba_dbs.is_none() {
            self.gba_dbs = Some(GbaDbs::load(&self.assets));
        }
        self.gba_dbs.as_ref().unwrap()
    }

    /// Lo que se sabe de la ROM (JSON).
    pub fn rom_info(&mut self, platform_id: &str, rom: &[u8]) -> Result<String, JsError> {
        let p = platform(platform_id)?;
        let crc = format!("{:08X}", crc32fast_hash(rom));
        if p == Platform::Gba {
            let dbs = self.gba_dbs();
            let info = cart_info(rom, dbs.mame.as_ref(), dbs.savetypes.as_ref());
            let meta = dbs.mame.as_ref().and_then(|m| gba_meta(rom, m)).unwrap_or_default();
            let (opts, def) = save_options(info.save_type, info.has_rtc);
            let serial: String = rom.get(0xAC..0xB0).unwrap_or(&[]).iter().map(|&b| if b.is_ascii_alphanumeric() { b as char } else { 'X' }).collect();
            return Ok(serde_json::json!({
                "size": rom.len(), "crc32": crc, "serial": serial.to_uppercase(),
                "save_type": format!("{:?}", info.save_type), "found_in_db": info.found_in_db,
                "save_options": opts, "save_default": def,
                "db_name": meta.description, "db_year": meta.year, "db_publisher": meta.publisher,
            })
            .to_string());
        }
        let key = format!("db_mame_{}", p.id());
        if !self.dbs.contains_key(&key) {
            let db = self.assets.text(&key).ok().map(XmlDb::parse);
            self.dbs.insert(key.clone(), db);
        }
        let meta = self.dbs[&key].as_ref().and_then(|db| console::game_meta(p, rom, db)).unwrap_or_default();
        Ok(serde_json::json!({
            "size": rom.len(), "crc32": crc, "serial": "",
            "found_in_db": !meta.description.is_empty(),
            "db_name": meta.description, "db_year": meta.year, "db_publisher": meta.publisher,
        })
        .to_string())
    }

    fn project(&self, rom: Vec<u8>, o: &Options) -> Result<Project, JsError> {
        let p = platform(&o.platform)?;
        let mut pr = Project::new(p, rom);
        if !o.method.is_empty() {
            pr.method = o.method.clone();
        }
        if !o.rom_ext.is_empty() {
            pr.rom_ext = o.rom_ext.to_lowercase();
        }
        pr.title_id = o.title_id.clone();
        pr.product_code = o.product_code.clone();
        pr.short_name = o.short_name.clone();
        pr.long_name = o.long_name.clone();
        pr.publisher = o.publisher.clone();
        pr.minor = o.version_minor;
        pr.micro = o.version_micro;
        pr.icon_image = self.icon_image.clone();
        pr.icon_frame = match o.icon_frame.as_str() {
            "sega" => IconFrame::Sega,
            "none" => IconFrame::None,
            _ => IconFrame::Nintendo,
        };
        pr.icon_fit_by_height = o.icon_fit_height;
        pr.banner.style = BannerStyle::from_id(&o.banner_style).filter(|s| p.banner_styles().contains(s)).unwrap_or(p.banner_styles()[0]);
        pr.banner.inner = self.banner_image.clone();
        pr.banner.fit_by_height = o.banner_fit_height;
        pr.banner.offset_x = o.banner_offset_x.clamp(-100, 100);
        pr.banner.offset_y = o.banner_offset_y.clamp(-100, 100);
        pr.banner.frame_color = hex_color(&o.frame_color, p.default_frame_color());
        pr.banner.cart_color = hex_color(&o.cart_color, p.default_cart_color());
        pr.banner.footer = FooterText {
            line1: if o.footer1.trim().is_empty() { o.short_name.clone() } else { o.footer1.clone() },
            line2: o.footer2.clone(),
            brightness: o.footer_brightness.unwrap_or(32),
            ..FooterText::default()
        };
        pr.footer_font = self.font.clone();
        pr.hide_from_activity_log = o.hide_activity;
        if let Some(i) = o.save_index {
            pr.gba_save_index = i;
        }
        pr.gba_color = match o.color.as_str() {
            "dark1" => ColorConfig::Darker1,
            "dark2" => ColorConfig::Darker2,
            _ => ColorConfig::Original,
        };
        if let Some(pp) = o.pixel_perfect {
            let (w, h) = if pp { p.pixel_perfect() } else { p.recommended() };
            pr.retroarch.screen_width = w;
            pr.retroarch.screen_height = h;
        }
        pr.retroarch.bilinear_filter = o.bilinear.unwrap_or(true);
        pr.retroarch.rewind = o.rewind;
        pr.retroarch.auto_save_and_load = o.autosave.unwrap_or(true);
        pr.overscan = Overscan { enable: o.overscan, horizontal: o.overscan_h, vertical: o.overscan_v, stretch_to_fill: o.overscan_stretch };
        pr.legacy_product_code = !o.fix_product_code.unwrap_or(true);
        Ok(pr)
    }

    /// Ícono de 48×48 en RGBA.
    pub fn preview_icon(&self, options: &str) -> Result<Vec<u8>, JsError> {
        let o: Options = serde_json::from_str(options).map_err(js)?;
        let p = self.project(Vec::new(), &o)?;
        Ok(compose_icon(&self.assets, p.icon_image.as_ref(), p.icon_frame, p.icon_fit_by_height, 48, p.platform.wide_icon()).map_err(js)?.into_raw())
    }

    /// [ancho u32][alto u32][textura RGBA][pie 256×64 RGBA].
    pub fn preview_banner(&self, options: &str) -> Result<Vec<u8>, JsError> {
        let o: Options = serde_json::from_str(options).map_err(js)?;
        let p = self.project(Vec::new(), &o)?;
        let front = styles::front(&self.assets, &p.banner).map_err(js)?;
        let footer = styles::footer_image(&self.assets, &p.banner, self.font.as_deref()).map_err(js)?;
        let mut out = Vec::with_capacity(8 + front.as_raw().len() + footer.as_raw().len());
        out.extend_from_slice(&front.width().to_le_bytes());
        out.extend_from_slice(&front.height().to_le_bytes());
        out.extend_from_slice(front.as_raw());
        out.extend_from_slice(footer.as_raw());
        Ok(out)
    }

    /// Arma el CIA; los avisos quedan en `last_report()`.
    pub fn export(&mut self, rom: Vec<u8>, options: &str) -> Result<Vec<u8>, JsError> {
        let o: Options = serde_json::from_str(options).map_err(js)?;
        let p = self.project(rom, &o)?;
        if p.platform == Platform::Gba {
            self.gba_dbs();
        }
        let out = console::export(&p, &self.assets, self.gba_dbs.as_ref()).map_err(js)?;
        LAST_REPORT.with(|r| {
            *r.borrow_mut() = serde_json::json!({ "warnings": out.warnings, "save_type": out.save_type, "size": out.cia.len() }).to_string()
        });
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
    let mut c = 0xFFFF_FFFFu32;
    for &b in d {
        c ^= b as u32;
        for _ in 0..8 {
            c = if c & 1 != 0 { (c >> 1) ^ 0xEDB8_8320 } else { c >> 1 };
        }
    }
    !c
}
