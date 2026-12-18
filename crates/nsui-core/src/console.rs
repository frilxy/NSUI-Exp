//! Proyecto y exportación genéricos para todas las consolas.
//!
//! GBA usa su módulo propio (verificado contra NSUI beta 27). El resto de las
//! consolas usan aquí el camino de los forwarders de RetroArch; la Virtual
//! Console y los emuladores homebrew de NES/SNES llegan en la siguiente pasada.
use crate::banner::styles::{self, BannerSpec};
use crate::gba::{self, ColorConfig, GbaDbs, GbaProject, Method as GbaMethod};
use crate::gfx::RgbaImage;
use crate::icon::{apply_flags, build_smdh, compose_icon, import_smdh, IconFlags, IconFrame};
use crate::platform::{MethodInfo, MethodKind, Platform};
use crate::retroarch::{core_options_cfg, retroarch_cfg_ex, Overscan, RetroArchOptions};
use crate::text::safe_game_name;
use crate::{Assets, BaseCia, Error, Result};

#[derive(Clone, Debug)]
pub struct Project {
    pub platform: Platform,
    pub method: String,
    pub rom: Vec<u8>,
    /// Extensión de la ROM en minúsculas, sin punto.
    pub rom_ext: String,
    pub title_id: String,
    pub product_code: String,
    pub short_name: String,
    pub long_name: String,
    pub publisher: String,
    pub minor: u8,
    pub micro: u8,
    pub icon_image: Option<RgbaImage>,
    pub icon_frame: IconFrame,
    pub icon_fit_by_height: bool,
    pub imported_icon: Option<Vec<u8>>,
    pub banner: BannerSpec,
    pub imported_banner: Option<Vec<u8>>,
    pub footer_font: Option<Vec<u8>>,
    pub hide_from_activity_log: bool,
    pub ips_patches: Vec<Vec<u8>>,
    pub retroarch: RetroArchOptions,
    pub overscan: Overscan,
    pub core_options: Vec<(String, String)>,
    pub bottom_screen: Option<Vec<u8>>,
    pub legacy_product_code: bool,
    // Solo GBA (VC)
    pub gba_save_index: i32,
    pub gba_color: ColorConfig,
    pub gba_bios: Option<Vec<u8>>,
}

impl Project {
    pub fn new(platform: Platform, rom: Vec<u8>) -> Self {
        let (w, h) = if platform == Platform::Gba { platform.recommended() } else { platform.pixel_perfect() };
        Self {
            platform,
            method: platform.methods()[0].id.to_string(),
            rom,
            rom_ext: platform.extensions()[0].to_string(),
            title_id: String::new(),
            product_code: String::new(),
            short_name: String::new(),
            long_name: String::new(),
            publisher: String::new(),
            minor: 0,
            micro: 0,
            icon_image: None,
            icon_frame: IconFrame::Nintendo,
            icon_fit_by_height: false,
            imported_icon: None,
            banner: BannerSpec::for_platform(platform),
            imported_banner: None,
            footer_font: None,
            hide_from_activity_log: false,
            ips_patches: Vec::new(),
            retroarch: RetroArchOptions {
                screen_width: w,
                screen_height: h,
                bilinear_filter: true,
                rewind: false,
                auto_save_and_load: true,
                mapping: platform.default_mapping(),
            },
            overscan: Overscan::default(),
            core_options: platform.default_core_options(),
            bottom_screen: None,
            legacy_product_code: false,
            gba_save_index: 0,
            gba_color: ColorConfig::Original,
            gba_bios: None,
        }
    }

    pub fn method_info(&self) -> Result<&'static MethodInfo> {
        self.platform
            .method(&self.method)
            .ok_or_else(|| Error::Invalid(format!("método «{}» no existe para {}", self.method, self.platform.name())))
    }
}

pub struct Export {
    pub cia: Vec<u8>,
    pub warnings: Vec<String>,
    /// Tipo de guardado detectado (solo GBA).
    pub save_type: Option<String>,
}

fn icon_flags(p: &Project, m: &MethodInfo) -> IconFlags {
    let forwarder = m.kind == MethodKind::RetroArch;
    IconFlags {
        auto_save_on_exit: if forwarder { p.retroarch.auto_save_and_load } else { m.kind == MethodKind::VirtualConsole && m.id != "vc_linking" },
        show_on_activity_log: !p.hide_from_activity_log,
        disable_save_backups: forwarder || p.platform == Platform::Gba,
        new3ds_exclusive: p.platform == Platform::Snes && m.kind == MethodKind::VirtualConsole,
    }
}

/// Ícono SMDH del proyecto.
pub fn build_icon(p: &Project, assets: &Assets) -> Result<Vec<u8>> {
    let m = p.method_info()?;
    let flags = icon_flags(p, m);
    Ok(match &p.imported_icon {
        Some(s) => {
            let mut s = import_smdh(assets, s)?;
            apply_flags(&mut s, flags);
            s
        }
        None => {
            let wide = p.platform.wide_icon();
            let i24 = compose_icon(assets, p.icon_image.as_ref(), p.icon_frame, p.icon_fit_by_height, 24, wide)?;
            let i48 = compose_icon(assets, p.icon_image.as_ref(), p.icon_frame, p.icon_fit_by_height, 48, wide)?;
            let long = if p.long_name.is_empty() { &p.short_name } else { &p.long_name };
            build_smdh(assets, &p.short_name, long, &p.publisher, &i24, &i48, flags)?
        }
    })
}

pub fn build_banner(p: &Project, assets: &Assets) -> Result<Vec<u8>> {
    match &p.imported_banner {
        Some(b) => Ok(b.clone()),
        None => styles::build(assets, p.platform, &p.banner, p.footer_font.as_deref()),
    }
}

pub fn export(p: &Project, assets: &Assets, gba_dbs: Option<&GbaDbs>) -> Result<Export> {
    let m = p.method_info()?;
    if p.platform == Platform::Gba {
        return export_gba(p, m, assets, gba_dbs);
    }
    match m.kind {
        MethodKind::RetroArch => export_retroarch(p, m, assets),
        MethodKind::VirtualConsole => Err(Error::Invalid(format!(
            "{} con Virtual Console todavía no está en NSUI-Exp (llega en la siguiente pasada). Usa un forwarder de RetroArch.",
            p.platform.name()
        ))),
        MethodKind::Homebrew => Err(Error::Invalid(format!("{} todavía no está en NSUI-Exp (llega en la siguiente pasada).", m.name))),
    }
}

fn export_gba(p: &Project, m: &MethodInfo, assets: &Assets, dbs: Option<&GbaDbs>) -> Result<Export> {
    let method = match m.id {
        "mgba" => GbaMethod::MgbaForwarder,
        "gpsp" => GbaMethod::GpspForwarder,
        _ => GbaMethod::VirtualConsole,
    };
    let mut g = GbaProject::new(p.rom.clone(), method);
    g.rom_ext = p.rom_ext.clone();
    g.title_id = p.title_id.clone();
    g.product_code = p.product_code.clone();
    g.short_name = p.short_name.clone();
    g.long_name = p.long_name.clone();
    g.publisher = p.publisher.clone();
    g.minor = p.minor;
    g.micro = p.micro;
    g.icon_image = p.icon_image.clone();
    g.icon_frame = p.icon_frame;
    g.icon_fit_by_height = p.icon_fit_by_height;
    g.imported_icon = p.imported_icon.clone();
    g.imported_banner = Some(build_banner(p, assets)?);
    g.hide_from_activity_log = p.hide_from_activity_log;
    g.ips_patches = p.ips_patches.clone();
    g.save_type_index = p.gba_save_index;
    g.color = p.gba_color;
    g.retroarch = p.retroarch.clone();
    g.core_options = p.core_options.clone();
    g.gba_bios = p.gba_bios.clone();
    g.bottom_screen = p.bottom_screen.clone();
    g.legacy_product_code = p.legacy_product_code;
    let owned;
    let dbs = match dbs {
        Some(d) => d,
        None => {
            owned = GbaDbs::load(assets);
            &owned
        }
    };
    let out = gba::export_cia(&g, assets, dbs)?;
    Ok(Export { cia: out.cia, warnings: out.warnings, save_type: Some(format!("{:?}", out.cart.save_type)) })
}

fn export_retroarch(p: &Project, m: &MethodInfo, assets: &Assets) -> Result<Export> {
    let mut warnings = Vec::new();
    let icon = build_icon(p, assets)?;
    let banner = build_banner(p, assets)?;
    let mut base = BaseCia::open(assets.get(m.base)?)?;
    let mut rom = p.rom.clone();
    for ips in &p.ips_patches {
        gba::apply_ips(&mut rom, ips)?;
    }
    if p.platform == Platform::Gb && rom.len() > 323 {
        // NSUI fuerza el modo Game Boy clásico (bandera CGB del encabezado).
        rom[323] = 0;
    }
    if rom.len() > 16 * 1024 * 1024 {
        warnings.push(format!("ROM de {} MB: en una Old 3DS puede no caber en memoria.", rom.len() / (1024 * 1024)));
    }
    let ext = p.rom_ext.to_lowercase();
    base.set_romfs_file(&format!("rom.{ext}"), rom);
    if let Some(b) = &p.bottom_screen {
        base.set_romfs_file("bottom.bin", b.clone());
    }
    let internal = format!("{}_{}_{}", p.platform.id(), p.title_id.to_lowercase(), safe_game_name(&p.short_name));
    let overscan = if p.platform.checks_overscan() { Some((p.overscan, p.platform.recommended())) } else { None };
    let cfg = retroarch_cfg_ex(assets.text("retroarch_cfg")?, &p.retroarch, &internal, p.platform.pixel_perfect(), overscan);
    base.set_romfs_file("retroarch.cfg", cfg.into_bytes());
    base.set_romfs_file("internal_name.txt", internal.clone().into_bytes());
    base.set_romfs_file("rom_path.txt", format!("romfs:/rom.{ext}").into_bytes());
    let mut opts = if m.core_options.is_empty() && m.id == "quicknes" { String::new() } else { core_options_cfg(&p.core_options, m.core_options) };
    let ov_prefix = match m.id {
        "fceumm" => Some("fceumm"),
        "nestopia" => Some("nestopia"),
        "quicknes" => Some("quicknes"),
        _ => None,
    };
    if let (Some(pre), true) = (ov_prefix, p.platform.checks_overscan()) {
        let st = |b: bool| if p.overscan.enable && b { "enabled" } else { "disabled" };
        opts.push_str(&format!("{pre}_overscan_h = \"{}\"\n{pre}_overscan_v = \"{}\"\n", st(p.overscan.horizontal), st(p.overscan.vertical)));
    }
    base.set_romfs_file("retroarch-core-options.cfg", opts.into_bytes());
    base.set_exefs("icon", icon)?;
    base.set_exefs("banner", banner)?;
    base.set_title_id(&p.title_id)?;
    base.set_product_code(&format!("{}{}", p.platform.product_prefix(), p.product_code), p.legacy_product_code)?;
    Ok(Export { cia: base.build(p.minor, p.micro)?, warnings, save_type: None })
}

/// ¿El método ya está implementado en NSUI-Exp?
pub fn method_ready(p: Platform, m: &MethodInfo) -> bool {
    p == Platform::Gba || m.kind == MethodKind::RetroArch
}

/// Recursos de una consola: (nombre, obligatorio).
pub fn asset_requirements(p: Platform) -> Vec<(&'static str, bool)> {
    let mut v: Vec<(&'static str, bool)> = Vec::new();
    let mut add = |n: &'static str, req: bool| {
        if let Some(e) = v.iter_mut().find(|(x, _)| *x == n) {
            e.1 |= req;
        } else {
            v.push((n, req));
        }
    };
    for n in ["icon_bin_template", "icon_24_frame_nintendo", "icon_48_frame_nintendo", "footer_banner_preview", "retroarch_cfg"] {
        add(n, true);
    }
    add("icon_24_frame_sega", false);
    add("icon_48_frame_sega", false);
    for m in p.methods() {
        add(m.base, method_ready(p, m));
    }
    if p == Platform::Gba {
        for n in ["code_bin_footer_gba", "code_bin_gba_color_patch_original", "code_bin_gba_color_patch_dark1", "code_bin_gba_color_patch_dark2", "db_mame_gba", "db_savetype_gba"] {
            add(n, true);
        }
    } else {
        add(match p {
            Platform::Nes => "db_mame_nes",
            Platform::Fds => "db_mame_fds",
            Platform::Snes => "db_mame_snes",
            Platform::Gb => "db_mame_gb",
            Platform::Gbc => "db_mame_gbc",
            _ => "db_mame_gen",
        }, false);
    }
    for (i, s) in p.banner_styles().iter().enumerate() {
        for n in s.assets(p) {
            add(n, i == 0);
        }
    }
    v
}

/// Datos del juego en la base MAME de la consola (nombre, año, editor).
pub fn game_meta(p: Platform, rom: &[u8], db: &crate::db::XmlDb) -> Option<crate::gba::cart::GameMeta> {
    let mut candidates: Vec<&[u8]> = vec![rom];
    if p == Platform::Nes && rom.len() > 16 && &rom[..4] == b"NES\x1a" {
        candidates.push(&rom[16..]);
    }
    if p == Platform::Snes && rom.len() % 1024 == 512 {
        candidates.push(&rom[512..]);
    }
    if p == Platform::Fds && rom.len() > 16 && &rom[..4] == b"FDS\x1a" {
        candidates.push(&rom[16..]);
    }
    for c in candidates {
        let crc = format!("{:08x}", crc32fast::hash(c));
        if let Some(meta) = db.find_text("crc=\"", &crc, "\"") {
            let un = |s: &str| s.replace("&lt;", "<").replace("&gt;", ">").replace("&quot;", "\"").replace("&apos;", "'").replace("&amp;", "&");
            return Some(crate::gba::cart::GameMeta {
                description: un(crate::db::between("<description>", "</description>", &meta).unwrap_or_default()),
                year: un(crate::db::between("<year>", "</year>", &meta).unwrap_or_default()),
                publisher: un(crate::db::between("<publisher>", "</publisher>", &meta).unwrap_or_default()),
                serial: String::new(),
            });
        }
    }
    None
}
