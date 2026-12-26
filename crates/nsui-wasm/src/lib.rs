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
use nsui_core::platform::{MethodKind, Platform, ALL};
use nsui_core::{core_options, vc};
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
    #[serde(default)]
    rom_name: String,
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
    // Opciones completas de NSUI
    screen_w: Option<u32>,
    screen_h: Option<u32>,
    mapping: HashMap<String, String>,
    core_options: HashMap<String, String>,
    dark_filter: bool,
    sound_multisample: u8,
    /// "" = el de NSUI para el método, "none", nombre de recurso, "custom" o "gbc_color".
    border: String,
    border_color: String,
    power_led: Option<bool>,
    colorization: String,
    palette_default: Vec<String>,
    palette_alternative: Vec<String>,
    palette_bg: Vec<String>,
    palette_obj0: Vec<String>,
    palette_obj1: Vec<String>,
    snes_volume: Option<u8>,
    clip_up: Option<u32>,
    clip_down: Option<u32>,
    clip_left: Option<u32>,
    clip_right: Option<u32>,
    /// "" = ninguna, nombre de recurso (`bottom_es`...) o "custom".
    bottom: String,
    ghosting: u8,
    use_ips: Option<bool>,
    use_vc_patch: Option<bool>,
    use_gba_bios: Option<bool>,
    use_fds_bios: Option<bool>,
    use_icon_bin: bool,
    use_banner_bin: bool,
    download_play: bool,
    menu_zh: bool,
    gba_sleep: bool,
    gba_reset: bool,
    /// Botones de cada combinación: dormir, despertar, reiniciar (`a`, `b`, `select`, ...).
    gba_combos: Vec<Vec<String>>,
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
    /// Archivos del usuario: border, bottom, vc_patch, gba_bios, fds_bios, icon_bin, banner_bin.
    files: HashMap<String, Vec<u8>>,
    ips: Vec<Vec<u8>>,
}

#[wasm_bindgen]
impl Engine {
    #[wasm_bindgen(constructor)]
    pub fn new() -> Engine {
        Engine { assets: Assets::new(), gba_dbs: None, dbs: HashMap::new(), icon_image: None, banner_image: None, font: None, files: HashMap::new(), ips: Vec::new() }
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

    /// Año de lanzamiento, editor y nombre según libretro-database (JSON {year, publisher, name}).
    /// Cartuchos: por CRC32; PS1: por el nombre oficial (el que da `guess_name`).
    pub fn release_info(&self, platform_id: &str, crc: &str, name: &str) -> String {
        if platform_id == "arcade" {
            // db_arcade: «zip<TAB>año<TAB>fabricante<TAB>nombre<TAB>sistema».
            let zip = name.trim().trim_end_matches(".zip").trim_end_matches(".ZIP").to_lowercase();
            let fila = self.assets.get("db_arcade").ok().and_then(|d| {
                String::from_utf8_lossy(d).lines().find(|l| l.split('\t').next() == Some(zip.as_str())).map(str::to_string)
            });
            return match fila {
                Some(f) => {
                    let c: Vec<&str> = f.split('\t').collect();
                    serde_json::json!({ "year": c.get(1), "publisher": c.get(2), "name": c.get(3), "method": c.get(4) }).to_string()
                }
                None => "{}".into(),
            };
        }
        let (lista, por_crc, clave) = if platform_id == "ps1" { ("db_ps1".to_string(), false, name) } else { (format!("db_anio_{platform_id}"), true, crc) };
        let r = self.assets.get(&lista).ok()
            .and_then(|d| nsui_core::db::lanzamiento(&String::from_utf8_lossy(d), por_crc, clave));
        match r {
            Some((y, p, n)) => serde_json::json!({ "year": y, "publisher": p, "name": n }).to_string(),
            None => "{}".into(),
        }
    }

    /// Nombre oficial adivinado por el nombre del archivo (PS1), o "" si no hay.
    pub fn guess_name(&self, platform_id: &str, file_name: &str) -> String {
        let lista = match platform_id {
            "ps1" => "db_ps1",
            _ => return String::new(),
        };
        self.assets.get(lista).ok()
            .and_then(|d| nsui_core::db::adivinar_nombre(&String::from_utf8_lossy(d), file_name))
            .unwrap_or_default()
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

    /// Recursos de un método (JSON: [{name, required, ok}]).
    pub fn asset_list_method(&self, platform_id: &str, method_id: &str) -> Result<String, JsError> {
        let p = platform(platform_id)?;
        let v: Vec<serde_json::Value> = console::asset_requirements_for(p, method_id)
            .into_iter()
            .map(|(n, r)| serde_json::json!({ "name": n, "required": r, "ok": self.has_asset(n) }))
            .collect();
        Ok(serde_json::to_string(&v).unwrap())
    }

    /// Obligatorios que faltan para un método (JSON: lista de nombres).
    pub fn missing_method(&self, platform_id: &str, method_id: &str) -> Result<String, JsError> {
        let p = platform(platform_id)?;
        let m: Vec<&str> = console::asset_requirements_for(p, method_id).into_iter().filter(|(n, r)| *r && !self.has_asset(n)).map(|(n, _)| n).collect();
        Ok(serde_json::to_string(&m).unwrap())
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

    /// Guarda (o borra, con datos vacíos) un archivo del usuario: `border`, `bottom`,
    /// `vc_patch`, `gba_bios`, `fds_bios`, `neogeo_bios`, `icon_bin` (SMDH) o `banner_bin`.
    pub fn set_file(&mut self, kind: &str, data: &[u8]) -> Result<(), JsError> {
        if data.is_empty() {
            self.files.remove(kind);
            return Ok(());
        }
        match kind {
            "border" | "bottom" => {
                load_image(data).map_err(js)?;
            }
            "neogeo_bios" => {
                nsui_core::neo3ds::Zip::abrir(data).map_err(js)?;
            }
            "gba_bios" if data.len() != 16384 => return Err(JsError::new("La BIOS de GBA debe medir 16 KB.")),
            "fds_bios" if data.len() != 8192 => return Err(JsError::new("La BIOS del Famicom Disk System (disksys.rom) debe medir 8 KB.")),
            _ => {}
        }
        self.files.insert(kind.to_string(), data.to_vec());
        Ok(())
    }

    pub fn has_file(&self, kind: &str) -> bool {
        self.files.contains_key(kind)
    }

    /// Parches IPS, en orden.
    pub fn add_ips(&mut self, data: &[u8]) -> Result<(), JsError> {
        if data.len() < 8 || &data[..5] != b"PATCH" {
            return Err(JsError::new("No es un parche IPS (falta la marca PATCH)."));
        }
        self.ips.push(data.to_vec());
        Ok(())
    }

    pub fn clear_ips(&mut self) {
        self.ips.clear();
    }

    pub fn ips_count(&self) -> usize {
        self.ips.len()
    }

    /// Todo lo que se puede configurar de un método (JSON).
    pub fn method_options(platform_id: &str, method_id: &str) -> Result<String, JsError> {
        let p = platform(platform_id)?;
        let m = p.method(method_id).ok_or_else(|| JsError::new("método desconocido"))?;
        let defaults: HashMap<String, String> = p.default_core_options().into_iter().collect();
        let core: Vec<serde_json::Value> = m
            .core_options
            .iter()
            .map(|k| {
                let (label, values) = core_options::CORE_OPTIONS.iter().find(|(key, _, _)| key == k).map(|(_, l, v)| (*l, v.to_vec())).unwrap_or((k, vec![]));
                serde_json::json!({ "key": k, "label": label, "values": values, "default": defaults.get(*k) })
            })
            .collect();
        let borders: Vec<serde_json::Value> = vc::border_choices(p, m.id).iter().map(|(id, n)| serde_json::json!({ "id": id, "name": n })).collect();
        let default_border = match vc::default_border(p, m.id) {
            vc::Border::Asset(n) => n,
            _ => "none".into(),
        };
        let bottoms: Vec<serde_json::Value> = console::bottom_choices(p, m.id).into_iter().map(|(l, id)| serde_json::json!({ "lang": l, "id": id })).collect();
        let funcs: Vec<serde_json::Value> = console::mapping_functions(p, m).into_iter().map(|(id, n)| serde_json::json!({ "id": id, "name": n })).collect();
        let buttons: Vec<serde_json::Value> = console::BUTTONS_3DS.iter().map(|(id, n)| serde_json::json!({ "id": id, "name": n })).collect();
        let dm = p.default_mapping();
        let default_mapping: serde_json::Map<String, serde_json::Value> = dm.named().iter().map(|(b, f)| (b.to_string(), serde_json::json!(f))).collect();
        let screens: Vec<serde_json::Value> = console::screen_presets(p, m).into_iter().map(|(w, h, n)| serde_json::json!({ "w": w, "h": h, "name": n })).collect();
        let vc = m.kind == MethodKind::VirtualConsole;
        let homebrew = m.kind == MethodKind::Homebrew;
        let ra = m.kind == MethodKind::RetroArch;
        let gbvc = vc && matches!(p, Platform::Gb | Platform::Gbc);
        let c = |c: vc::Rgb| format!("#{:02x}{:02x}{:02x}", c[0], c[1], c[2]);
        let pal = |pl: &vc::Palette| { let mut v = vec![c(pl.lcd)]; v.extend(pl.colors.iter().map(|x| c(*x))); v };
        let d = vc::VcOptions::default();
        Ok(serde_json::json!({
            "kind": format!("{:?}", m.kind),
            "core_options": core,
            "borders": borders,
            "default_border": default_border,
            "bottoms": bottoms,
            "functions": funcs,
            "buttons": buttons,
            "default_mapping": default_mapping,
            "screens": screens,
            "features": {
                // La VC de Game Gear y PC Engine no tiene opciones de pantalla en NSUI-Exp.
                "screen": (p != Platform::Gba || ra) && !(vc && matches!(p, Platform::Gg | Platform::Pce)) && !matches!(p, Platform::Ps1 | Platform::Web | Platform::Arcade),
                "bilinear": ra,
                "rewind": ra,
                "autosave": ra || homebrew,
                "dark_filter": vc && !matches!(p, Platform::Snes | Platform::Gg | Platform::Pce),
                "multisample": gbvc,
                "power_led": gbvc,
                "palettes": vc && p == Platform::Gb,
                "gbc_border_color": vc && p == Platform::Gbc,
                "border": gbvc || homebrew,
                "overscan": p.checks_overscan() && !vc,
                "clips": p.checks_overscan() && vc,
                "snes_volume": vc && p == Platform::Snes,
                "bottom": !vc && m.id != "neo3ds",
                "fds_bios": p == Platform::Fds && !vc,
                "gba_bios": p == Platform::Gba && ra,
                "gba_vc": p == Platform::Gba && vc,
                "gba_sleep": p == Platform::Gba,
                "vc_patch": vc && matches!(p, Platform::Gb | Platform::Gbc | Platform::Nes | Platform::Fds),
                // neo3ds trae su propia pantalla de botones dentro del juego.
                "mapping": !vc && m.id != "neo3ds",
                "neogeo_bios": m.id == "neo3ds",
                "download_play": vc && m.id == "vc" && matches!(p, Platform::Nes | Platform::Fds),
                "ips": m.id != "neo3ds",
            },
            "palettes": {
                "default": pal(&d.default_palette), "alternative": pal(&d.alternative_palette),
                "bg": d.bg_palette.iter().map(|x| c(*x)).collect::<Vec<_>>(),
                "obj0": d.obj0_palette.iter().map(|x| c(*x)).collect::<Vec<_>>(),
                "obj1": d.obj1_palette.iter().map(|x| c(*x)).collect::<Vec<_>>(),
            },
            "gbc_border_color": c(vc::GBC_DEFAULT_BORDER_COLOR),
        })
        .to_string())
    }

    /// Vista previa de un borde de NSUI o del propio (RGBA de 400×240).
    pub fn preview_border(&self, options: &str) -> Result<Vec<u8>, JsError> {
        let o: Options = serde_json::from_str(options).map_err(js)?;
        let p = self.project(Vec::new(), &o)?;
        Ok(p.vc.border_image(&self.assets).map_err(js)?.map(|i| i.into_raw()).unwrap_or_default())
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
        pr.rom_name = o.rom_name.clone();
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
        let d = Overscan::default();
        pr.overscan = Overscan {
            enable: o.overscan,
            horizontal: o.overscan_h,
            vertical: o.overscan_v,
            stretch_to_fill: o.overscan_stretch,
            clip_up: o.clip_up.unwrap_or(d.clip_up).min(64),
            clip_down: o.clip_down.unwrap_or(d.clip_down).min(64),
            clip_left: o.clip_left.unwrap_or(d.clip_left).min(64),
            clip_right: o.clip_right.unwrap_or(d.clip_right).min(64),
        };
        pr.legacy_product_code = !o.fix_product_code.unwrap_or(true);
        pr.set_method(&pr.method.clone());
        if let (Some(w), Some(h)) = (o.screen_w, o.screen_h) {
            pr.retroarch.screen_width = w.clamp(16, 400);
            pr.retroarch.screen_height = h.clamp(16, 240);
        }
        for (b, f) in &o.mapping {
            pr.retroarch.mapping.set(b, f);
        }
        for (k, v) in &o.core_options {
            match pr.core_options.iter_mut().find(|(key, _)| key == k) {
                Some(e) => e.1 = v.clone(),
                None => pr.core_options.push((k.clone(), v.clone())),
            }
        }
        let vco = &mut pr.vc;
        vco.dark_filter = o.dark_filter;
        vco.sound_multisample = o.sound_multisample.min(4);
        vco.gbc_border_color = hex_color(&o.border_color, vc::GBC_DEFAULT_BORDER_COLOR);
        match o.border.as_str() {
            "" => {}
            "none" => vco.border = vc::Border::None,
            "custom" => {
                vco.border = match self.files.get("border") {
                    Some(b) => vc::Border::Image(load_image(b).map_err(js)?),
                    None => vc::Border::None,
                }
            }
            n => vco.border = vc::Border::Asset(n.to_string()),
        }
        if let Some(l) = o.power_led {
            vco.show_power_led = l;
        }
        vco.colorization = match o.colorization.as_str() {
            "bootstrap1" => vc::Colorization::Bootstrap1,
            "bootstrap2" => vc::Colorization::Bootstrap2,
            _ => vc::Colorization::Old,
        };
        let four = |v: &[String], def: [vc::Rgb; 4]| -> [vc::Rgb; 4] {
            let mut out = def;
            for (i, s) in v.iter().take(4).enumerate() {
                out[i] = hex_color(s, def[i]);
            }
            out
        };
        let five = |v: &[String], def: vc::Palette| -> vc::Palette {
            if v.is_empty() {
                return def;
            }
            vc::Palette { lcd: hex_color(&v[0], def.lcd), colors: four(&v[1..], def.colors) }
        };
        vco.default_palette = five(&o.palette_default, vco.default_palette);
        vco.alternative_palette = five(&o.palette_alternative, vco.alternative_palette);
        vco.bg_palette = four(&o.palette_bg, vco.bg_palette);
        vco.obj0_palette = four(&o.palette_obj0, vco.obj0_palette);
        vco.obj1_palette = four(&o.palette_obj1, vco.obj1_palette);
        vco.download_play = o.download_play;
        vco.menu_zh = o.menu_zh;
        if let Some(v) = o.snes_volume {
            vco.snes_volume = v;
        }
        if o.use_vc_patch.unwrap_or(true) {
            vco.vc_patch = self.files.get("vc_patch").cloned();
        }
        pr.bottom_image = match o.bottom.as_str() {
            "" | "none" => None,
            "custom" => self.files.get("bottom").map(|b| load_image(b)).transpose().map_err(js)?,
            n => nsui_core::gfx::asset_image(&self.assets, n).ok(),
        };
        pr.gba_ghosting = o.ghosting;
        pr.gba_sleep = o.gba_sleep;
        pr.gba_reset = o.gba_reset;
        for (i, combo) in o.gba_combos.iter().take(3).enumerate() {
            use nsui_core::gba::sleephack::buttons as b;
            let m = combo.iter().fold(0u32, |acc, n| {
                acc | match n.as_str() {
                    "a" => b::A, "b" => b::B, "select" => b::SELECT, "start" => b::START, "right" => b::RIGHT,
                    "left" => b::LEFT, "up" => b::UP, "down" => b::DOWN, "r" => b::R, "l" => b::L, _ => 0,
                }
            });
            if m != 0 {
                pr.gba_combos[i] = m;
            }
        }
        if o.use_ips.unwrap_or(true) {
            pr.ips_patches = self.ips.clone();
        }
        if o.use_gba_bios.unwrap_or(true) {
            pr.gba_bios = self.files.get("gba_bios").cloned();
        }
        if o.use_fds_bios.unwrap_or(true) {
            pr.fds_bios = self.files.get("fds_bios").cloned();
        }
        pr.neogeo_bios = self.files.get("neogeo_bios").cloned();
        if o.use_icon_bin {
            pr.imported_icon = self.files.get("icon_bin").cloned();
        }
        if o.use_banner_bin {
            pr.imported_banner = self.files.get("banner_bin").cloned();
        }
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

    /// Vista previa 3D del cartucho como en NSUI: [ancho u32][alto u32][RGBA].
    /// Vacío si faltan las imágenes de vista previa.
    pub fn preview_banner_3d(&self, options: &str) -> Result<Vec<u8>, JsError> {
        let o: Options = serde_json::from_str(options).map_err(js)?;
        let p = self.project(Vec::new(), &o)?;
        let Ok(img) = nsui_core::banner::preview::preview(&self.assets, &p.banner) else { return Ok(Vec::new()) };
        let mut out = Vec::with_capacity(8 + img.as_raw().len());
        out.extend_from_slice(&img.width().to_le_bytes());
        out.extend_from_slice(&img.height().to_le_bytes());
        out.extend_from_slice(img.as_raw());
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
