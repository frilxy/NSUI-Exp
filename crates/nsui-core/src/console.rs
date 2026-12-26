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
    /// Nombre del archivo de la ROM (arcade: el .zip debe conservar su nombre, p. ej. `mslug3.zip`).
    pub rom_name: String,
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
    /// Opciones de la VC y de VirtuaNES/Snes9x (bordes, paletas, filtro...).
    pub vc: crate::vc::VcOptions,
    /// Imagen de la pantalla inferior (320×240) para los forwarders.
    pub bottom_image: Option<RgbaImage>,
    /// BIOS del Famicom Disk System (`disksys.rom`) para RetroArch y VirtuaNES.
    pub fds_bios: Option<Vec<u8>>,
    /// `neogeo.zip` propio para neo3ds (p. ej. con la BIOS de consola, que la base no trae).
    pub neogeo_bios: Option<Vec<u8>>,
    /// Efecto fantasma de la VC de GBA (0 = como NSUI por defecto).
    pub gba_ghosting: u8,
    /// Parches de suspensión y reinicio de GBA (sleephack de Asdolo) y sus combinaciones.
    pub gba_sleep: bool,
    pub gba_reset: bool,
    pub gba_combos: [u32; 3],
}

impl Project {
    pub fn new(platform: Platform, rom: Vec<u8>) -> Self {
        let (w, h) = if matches!(platform, Platform::Gba | Platform::Gb | Platform::Gbc) {
            platform.recommended()
        } else {
            platform.pixel_perfect()
        };
        Self {
            platform,
            method: platform.methods()[0].id.to_string(),
            rom,
            rom_ext: platform.extensions()[0].to_string(),
            rom_name: String::new(),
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
            vc: crate::vc::VcOptions { border: crate::vc::default_border(platform, platform.methods()[0].id), ..Default::default() },
            bottom_image: None,
            fds_bios: None,
            neogeo_bios: None,
            gba_ghosting: 0,
            gba_sleep: false,
            gba_reset: false,
            gba_combos: [gba::sleephack::DEFAULT_SLEEP, gba::sleephack::DEFAULT_WAKE_UP, gba::sleephack::DEFAULT_HARD_RESET],
        }
    }

    /// Cambia el método y pone el borde por defecto de NSUI para ese método.
    pub fn set_method(&mut self, method: &str) {
        self.method = method.to_string();
        self.vc.border = crate::vc::default_border(self.platform, method);
    }

    /// `bottom.bin` ya convertido (imagen o binario importado).
    pub fn bottom_bin(&self) -> Option<Vec<u8>> {
        self.bottom_screen.clone().or_else(|| self.bottom_image.as_ref().map(crate::vc::bottom_bin))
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
    export_generic(p, m, assets)
}

fn export_gba(p: &Project, m: &MethodInfo, assets: &Assets, dbs: Option<&GbaDbs>) -> Result<Export> {
    let method = match m.id {
        "mgba" | "mgba_2026" => GbaMethod::MgbaForwarder,
        "gpsp" | "gpsp_2026" => GbaMethod::GpspForwarder,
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
    g.gba_bios = p.gba_bios.clone().or_else(|| assets.get("gba_bios.bin").ok().filter(|d| d.len() == 16384).map(|d| d.to_vec()));
    g.ghosting = p.gba_ghosting;
    g.apply_sleep_patch = p.gba_sleep;
    if m.id.ends_with("_2026") {
        g.base_override = Some(m.base);
    }
    g.apply_reboot_patch = p.gba_reset;
    [g.sleep_combo, g.wake_combo, g.reboot_combo] = p.gba_combos;
    g.bottom_screen = p.bottom_bin();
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

fn export_generic(p: &Project, m: &MethodInfo, assets: &Assets) -> Result<Export> {
    use crate::vc;
    let mut warnings = Vec::new();
    let icon = build_icon(p, assets)?;
    let banner = build_banner(p, assets)?;
    let mut rom = p.rom.clone();
    let neo3ds = p.platform == Platform::Arcade && m.id == "neo3ds";
    if neo3ds {
        if !p.ips_patches.is_empty() {
            warnings.push("Los parches IPS no se aplican con neo3ds: el romset es un .zip con varios chips.".into());
        }
    } else {
        for ips in &p.ips_patches {
            gba::apply_ips(&mut rom, ips)?;
        }
    }
    if p.platform == Platform::Gb && rom.len() > 323 {
        // NSUI fuerza el modo Game Boy clásico (bandera CGB del encabezado).
        rom[323] = 0;
    }
    let vc_snes = p.platform == Platform::Snes && m.kind == MethodKind::VirtualConsole;
    if vc_snes && rom.len() % 1024 == 512 {
        rom.drain(..512);
        warnings.push("Se quitó la cabecera de copiadora (512 bytes) de la ROM: la Virtual Console no la acepta.".into());
    }
    let dlp = p.vc.download_play && m.id == "vc" && matches!(p.platform, Platform::Nes | Platform::Fds);
    let base_name = if vc_snes {
        vc::snes::vc_base_name(&rom)
    } else if dlp {
        "base_cia_nes_vc_dlp_parent"
    } else {
        m.base
    };
    let mut base = BaseCia::open(assets.get(base_name)?)?;
    if p.vc.menu_zh && m.kind == MethodKind::VirtualConsole && matches!(p.platform, Platform::Gb | Platform::Gbc | Platform::Nes | Platform::Fds | Platform::Snes) {
        vc::menu_zh::apply(&mut base);
    }
    if rom.len() > 16 * 1024 * 1024 && m.kind != MethodKind::VirtualConsole && !neo3ds {
        warnings.push(format!("ROM de {} MB: en una Old 3DS puede no caber en memoria.", rom.len() / (1024 * 1024)));
    }
    let ext = p.rom_ext.to_lowercase();
    let screen = (p.retroarch.screen_width, p.retroarch.screen_height);
    let internal = format!("{}_{}_{}", p.platform.id(), p.title_id.to_lowercase(), safe_game_name(&p.short_name));
    let bottom = p.bottom_bin();
    match (p.platform, m.kind, m.id) {
        (Platform::Gb | Platform::Gbc, MethodKind::VirtualConsole, _) => {
            vc::gb::apply(&mut base, p.platform, m.id, &rom, &p.vc, screen, assets)?;
        }
        (Platform::Nes, MethodKind::VirtualConsole, _) => {
            let (mame, cart) = (load_db(assets, "db_mame_nes"), load_db(assets, "db_cart_nes"));
            vc::nes::apply_vc(&mut base, m.id, &rom, &p.vc, &p.overscan, screen, assets, (mame.as_ref(), cart.as_ref()))?;
            let famicom = matches!(p.banner.style, crate::banner::styles::BannerStyle::Famicom3d | crate::banner::styles::BannerStyle::FamicomDisk3d);
            if m.id == "vc" && famicom && p.imported_banner.is_none() {
                vc::nes::patch_code_bclim(&mut base, dlp)?;
            }
        }
        (Platform::Fds, MethodKind::VirtualConsole, _) => {
            let mut data = assets.get("rom_bin_fds_qd")?.to_vec();
            data.extend_from_slice(&vc::fds::fds_to_qd(&rom)?);
            base.set_romfs_file("rom/rom.bin", data);
            if let Some(pt) = &p.vc.vc_patch {
                base.set_romfs_file("rom.bin.patch", pt.clone());
            }
            let cfg = vc::nes::config_ini(assets.text("config_ini_nes_vc_new")?, p.vc.dark_filter, &p.overscan, screen.0, screen.1);
            base.set_romfs_file("config.ini", cfg.into_bytes());
            vc::nes::patch_ctrl_layout(&mut base, screen.0)?;
            vc::nes::patch_code_bclim(&mut base, dlp)?;
        }
        (Platform::Arcade, _, "neo3ds") => {
            warnings.extend(apply_neo3ds(&mut base, p, &rom, assets)?);
        }
        (Platform::Arcade, _, _) => {
            // Igual que CPS/Neo-Geo Forwarder Creator: el romset .zip (con su nombre de MAME) en el RomFS,
            // `path.txt` con 4 dígitos del Title ID y la carpeta de guardado en retroarch.cfg.
            let nombre = p.rom_name.rsplit(['/', '\\']).next().unwrap_or("").trim().to_string();
            let nombre = if nombre.to_lowercase().ends_with(".zip") { nombre } else { format!("{}.zip", if nombre.is_empty() { "juego" } else { &nombre }) };
            if nombre.chars().any(|c| c.is_ascii_uppercase() || c == ' ') {
                warnings.push(format!("El romset se llama «{nombre}»: FB Alpha reconoce el juego por el nombre corto de MAME en minúsculas (p. ej. mslug3.zip). Si no arranca, renómbralo."));
            }
            let id4: String = p.title_id.chars().rev().take(4).collect::<Vec<_>>().into_iter().rev().collect::<String>().to_uppercase();
            let viejo = base.romfs_file("path.txt").map(|v| String::from_utf8_lossy(v).trim().to_string()).unwrap_or_default();
            if let Some(cfg) = base.romfs_file("retroarch.cfg").map(|v| String::from_utf8_lossy(v).to_string()) {
                let cfg = if viejo.len() == 4 { cfg.replace(&format!("forwarders/{viejo}"), &format!("forwarders/{id4}")) } else { cfg };
                base.set_romfs_file("retroarch.cfg", cfg.into_bytes());
            }
            base.set_romfs_file("path.txt", id4.into_bytes());
            base.set_romfs_file(&nombre, rom.to_vec());
        }
        (Platform::Web, _, _) => {
            // La «ROM» es la dirección: texto, o un acceso directo .url de Windows ([InternetShortcut] URL=...).
            let txt = String::from_utf8_lossy(&rom).to_string();
            let url = txt.lines().find_map(|l| l.trim().strip_prefix("URL=")).unwrap_or(txt.trim()).trim().to_string();
            if !(url.starts_with("http://") || url.starts_with("https://")) {
                return Err(Error::Invalid("la dirección debe empezar con http:// o https://".into()));
            }
            if url.len() > 128 {
                // El forwarder original de Asdolo no acepta más de 128 caracteres.
                return Err(Error::Invalid("la dirección no puede pasar de 128 caracteres".into()));
            }
            base.set_romfs_file("message1.txt", url.into_bytes());
        }
        (Platform::Ps1, _, _) => {
            // PSX3D lee `ps1/startup.txt` (una línea: games/<archivo>) y el juego de `ps1/games/`.
            let ext = if matches!(p.rom_ext.as_str(), "chd" | "pbp" | "iso") {
                p.rom_ext.as_str()
            } else if rom.starts_with(b"MComprHD") {
                "chd"
            } else if rom.starts_with(b"\0PBP") {
                "pbp"
            } else {
                "iso"
            };
            let base_nombre: String = p.short_name.chars()
                .map(|c| if c.is_ascii_alphanumeric() || c == ' ' || c == '-' { c } else { '_' })
                .collect::<String>().trim().to_string();
            let nombre = format!("{}.{ext}", if base_nombre.is_empty() { "juego".into() } else { base_nombre });
            base.set_romfs_file(&format!("ps1/games/{nombre}"), rom.to_vec());
            base.set_romfs_file("ps1/startup.txt", format!("games/{nombre}").into_bytes());
        }
        (Platform::Gg, MethodKind::VirtualConsole, _) => {
            if rom.len() < 0x8000 || &rom[0x7FF0..0x7FF8] != b"TMR SEGA" {
                warnings.push("La ROM no trae la firma «TMR SEGA» (algunos juegos japoneses o de Codemasters no la tienen); el inyector de Asdolo la rechazaba. Puede funcionar o no.".into());
            }
            base.set_romfs_file(vc::gg::ROM_PATH, vc::gg::mdf(&rom));
        }
        (Platform::Pce, MethodKind::VirtualConsole, _) => {
            // Igual que el inyector de Asdolo: quita la cabecera de copiadora de 512 bytes.
            if rom.len() > 512 && rom.len() % 8192 == 512 && rom[496..512].iter().all(|&b| b == 0) {
                rom.drain(..512);
                warnings.push("Se quitó la cabecera de copiadora (512 bytes) de la ROM.".into());
            }
            base.set_romfs_file(vc::pce::PKG_PATH, vc::pce::pkg(&rom));
        }
        (Platform::Snes, MethodKind::VirtualConsole, _) => {
            vc::snes::apply_vc(&mut base, &rom, &p.vc, assets)?;
        }
        (Platform::Nes | Platform::Fds, MethodKind::Homebrew, "virtuanes") => {
            vc::nes::apply_virtuanes(
                &mut base, &rom, &ext, &internal, &p.core_options, &p.retroarch.mapping, p.retroarch.auto_save_and_load, screen, &p.overscan, &p.vc, assets,
            )?;
        }
        (Platform::Snes, MethodKind::Homebrew, "snes9x_3ds") => {
            vc::snes::apply_snes9x(&mut base, &rom, &ext, &internal, &p.core_options, &p.retroarch.mapping, p.retroarch.auto_save_and_load, screen, &p.vc, assets)?;
        }
        (_, MethodKind::RetroArch, _) => {
            base.set_romfs_file(&format!("rom.{ext}"), rom.clone());
            let overscan = if p.platform.checks_overscan() { Some((p.overscan, p.platform.recommended())) } else { None };
            let mut cfg = retroarch_cfg_ex(assets.text("retroarch_cfg")?, &p.retroarch, &internal, p.platform.pixel_perfect(), overscan);
            if m.id.ends_with("_2026") {
                cfg = crate::retroarch::cfg_forwarder_2026(&cfg, &internal);
            }
            base.set_romfs_file("retroarch.cfg", cfg.into_bytes());
            base.set_romfs_file("internal_name.txt", internal.clone().into_bytes());
            base.set_romfs_file("rom_path.txt", format!("romfs:/rom.{ext}").into_bytes());
            let core_id = m.id.trim_end_matches("_2026");
            let mut opts = if m.core_options.is_empty() && core_id == "quicknes" { String::new() } else { core_options_cfg(&p.core_options, m.core_options) };
            let ov_prefix = match core_id {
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
        }
        _ => return Err(Error::Invalid(format!("Método «{}» no disponible para {}.", m.name, p.platform.name()))),
    }
    // Pantalla inferior: forwarders de RetroArch, VirtuaNES y Snes9x.
    if m.kind != MethodKind::VirtualConsole {
        if let Some(b) = bottom {
            base.set_romfs_file("bottom.bin", b);
        }
    }
    if p.platform == Platform::Fds && m.kind != MethodKind::VirtualConsole {
        // La del usuario o, si no hay, la que esté en recursos/ (disksys.rom).
        match p.fds_bios.clone().or_else(|| assets.get("disksys.rom").ok().map(|d| d.to_vec())) {
            Some(b) => base.set_romfs_file("disksys.rom", b),
            None => warnings.push("Sin BIOS del Famicom Disk System (disksys.rom): el emulador no podrá arrancar el disco. Agrégala en las opciones.".into()),
        }
    }
    let product = format!("{}{}", p.platform.product_prefix(), p.product_code);
    base.set_exefs("icon", icon.clone())?;
    base.set_exefs("banner", banner)?;
    base.set_title_id(&p.title_id)?;
    base.set_product_code(&product, p.legacy_product_code)?;
    if dlp {
        let child_product = product.clone();
        let rom_bin = base.need_romfs_file("rom/rom.bin")?;
        let cfg = String::from_utf8_lossy(&base.need_romfs_file("config.ini")?).into_owned();
        let famicom = p.platform == Platform::Fds
            || (matches!(p.banner.style, crate::banner::styles::BannerStyle::Famicom3d | crate::banner::styles::BannerStyle::FamicomDisk3d) && p.imported_banner.is_none());
        let child = vc::dlp::child_cia(&rom_bin, &cfg, screen.0, &icon, &p.title_id, &child_product, p.legacy_product_code, famicom, p.vc.menu_zh, assets)?;
        let cfa = vc::dlp::parent_cfa(assets.get(base_name)?, &child, &p.title_id, &child_product, p.legacy_product_code)?;
        return Ok(Export { cia: base.build_with(p.minor, p.micro, &[(2, &cfa)])?, warnings, save_type: None });
    }
    Ok(Export { cia: base.build(p.minor, p.micro)?, warnings, save_type: None })
}

/// Neo Geo con el motor de neo3ds: convierte el romset y deja los archivos en `game/`.
fn apply_neo3ds(base: &mut BaseCia, p: &Project, rom: &[u8], assets: &Assets) -> Result<Vec<String>> {
    use nsui_neo3ds::{convertir, elegir, Db, Sistema, Zip, Zona};
    use unicode_normalization::UnicodeNormalization;
    let db = Db::leer(assets.get("db_neo3ds")?)?;
    let zip = Zip::abrir(rom)?;
    let juego = elegir(&db, &zip, &p.rom_name)?;
    // La BIOS del usuario primero; si no, la que ya trae la base de Neo Geo de FB Alpha.
    let de_la_base = BaseCia::open(assets.get("base_cia_arcade_neogeo")?)?.romfs_file("neogeo.zip").map(|d| d.to_vec());
    let bios = p.neogeo_bios.iter().chain(de_la_base.iter()).map(|b| Zip::abrir(b)).collect::<std::result::Result<Vec<_>, _>>()?;
    let opcion = |k: &str| p.core_options.iter().find(|(c, _)| c == k).map(|(_, v)| v.as_str()).unwrap_or("");
    let sistema = match opcion("neo3ds_sistema") {
        "Consola (AES)" => Sistema::Aes,
        "Arcade (MVS)" => Sistema::Mvs,
        _ => Sistema::Auto,
    };
    let zona = match opcion("neo3ds_region") {
        "Japón" => Zona::Japon,
        "Estados Unidos" => Zona::Usa,
        _ => Zona::Europa,
    };
    let salida = convertir(juego, &zip, &bios, sistema, zona)?;
    for (n, d) in salida.archivos {
        base.set_romfs_file(&format!("game/{n}"), d);
    }
    // La letra de la pantalla inferior solo tiene ASCII: «Edición» → «Edicion».
    let titulo: String = p.short_name.nfd().filter(|c| (' '..='~').contains(c)).collect();
    let titulo = if titulo.trim().is_empty() { juego.titulo() } else { titulo.trim().to_string() };
    base.set_romfs_file("game/title.txt", titulo.into_bytes());
    base.set_romfs_file("game/version.txt", nsui_neo3ds::VERSION.as_bytes().to_vec());
    Ok(salida.avisos)
}

fn load_db(assets: &Assets, name: &str) -> Option<crate::db::XmlDb> {
    assets.text(name).ok().map(crate::db::XmlDb::parse)
}

/// ¿El método ya está implementado en NSUI-Exp?
pub fn method_ready(_p: Platform, _m: &MethodInfo) -> bool {
    true
}

/// Recursos extra de un método (además de su base): (nombre, obligatorio).
pub fn method_assets(p: Platform, method: &str) -> Vec<(&'static str, bool)> {
    let mut v: Vec<(&'static str, bool)> = Vec::new();
    match (p, method) {
        (Platform::Gb, "vc" | "vc_linking" | "vc_alternative") => {
            v.extend([("config_ini_gb_vc", true), ("bootstrap1_gb", true), ("bootstrap2_gb", true), ("border_none", true), ("face_cgb_gb", true)]);
        }
        (Platform::Gbc, "vc" | "vc_linking" | "vc_alternative") => {
            v.extend([("config_ini_gb_vc", true), ("border_none", true), ("face_cgb_gbc", true), ("border_color_gbc", true), ("border_color_gbc_mask", true)]);
        }
        (Platform::Nes, "vc") => v.extend([
            ("config_ini_nes_vc_new", true),
            ("db_cart_nes", false),
            ("db_mame_nes", false),
            ("base_cia_nes_vc_dlp_parent", false),
            ("base_cia_nes_vc_dlp_child", false),
        ]),
        (Platform::Nes, "vc_alternative") => v.extend([("config_ini_nes_vc_old", true), ("db_cart_nes", false), ("db_mame_nes", false)]),
        (Platform::Fds, "vc") => v.extend([
            ("config_ini_nes_vc_new", true),
            ("rom_bin_fds_qd", true),
            ("base_cia_nes_vc_dlp_parent", false),
            ("base_cia_nes_vc_dlp_child", false),
        ]),
        (Platform::Snes, "vc") => v.extend([
            ("data_bin_header_snes", true),
            ("data_bin_header_snes_cx4", true),
            ("data_bin_header_snes_sdd1", true),
            ("data_bin_footer_snes_sdd1", true),
            ("base_cia_snes_vc_cx4", true),
            ("base_cia_snes_vc_sdd1", true),
        ]),
        (Platform::Nes | Platform::Fds, "virtuanes") => v.extend([("template_virtuanes_3ds_cfg", true), ("template_virtuanes_rom_cfg", true)]),
        // La BIOS (neogeo.zip) se toma de la base de FB Alpha.
        (Platform::Arcade, "neo3ds") => v.extend([("db_neo3ds", true), ("base_cia_arcade_neogeo", true)]),
        (Platform::Snes, "snes9x_3ds") => v.extend([("template_snes9x_3ds_cfg", true), ("template_snes9x_3ds_rom_cfg", true)]),
        _ => {}
    }
    for (b, _) in crate::vc::border_choices(p, method) {
        if *b != "gbc_color" {
            v.push((b, false));
        }
    }
    for (_, n) in bottom_choices(p, method) {
        v.push((n, false));
    }
    v
}

/// Pantallas inferiores de NSUI para el método: (idioma, recurso).
pub fn bottom_choices(p: Platform, method: &str) -> Vec<(&'static str, &'static str)> {
    const LANGS: [&str; 9] = ["en", "de", "es", "fr", "it", "ja", "nl", "pt", "ru"];
    let set: Option<[&'static str; 9]> = match (p, method) {
        (_, "virtuanes") => Some(["virtuanes_bottom_en", "virtuanes_bottom_de", "virtuanes_bottom_es", "virtuanes_bottom_fr", "virtuanes_bottom_it", "virtuanes_bottom_ja", "virtuanes_bottom_nl", "virtuanes_bottom_pt", "virtuanes_bottom_ru"]),
        (_, "snes9x_3ds") => Some(["snes9x_bottom_en", "snes9x_bottom_de", "snes9x_bottom_es", "snes9x_bottom_fr", "snes9x_bottom_it", "snes9x_bottom_ja", "snes9x_bottom_nl", "snes9x_bottom_pt", "snes9x_bottom_ru"]),
        _ if p.method(method).map(|m| m.kind == MethodKind::RetroArch).unwrap_or(false) => {
            Some(["bottom_en", "bottom_de", "bottom_es", "bottom_fr", "bottom_it", "bottom_ja", "bottom_nl", "bottom_pt", "bottom_ru"])
        }
        _ => None,
    };
    match set {
        Some(s) => LANGS.iter().copied().zip(s).collect(),
        None => Vec::new(),
    }
}

/// Recursos que necesita un solo método (lo que se descarga al elegirlo).
pub fn asset_requirements_for(p: Platform, method: &str) -> Vec<(&'static str, bool)> {
    let all = asset_requirements(p);
    let Some(m) = p.method(method) else { return all };
    let other_bases: Vec<&str> = p.methods().iter().filter(|x| x.id != method).map(|x| x.base).collect();
    let mine: Vec<(&'static str, bool)> = method_assets(p, method);
    let others: Vec<&str> = p.methods().iter().filter(|x| x.id != method).flat_map(|x| method_assets(p, x.id)).map(|(n, _)| n).collect();
    all.into_iter()
        .filter(|(n, _)| *n == m.base || mine.iter().any(|(x, _)| x == n) || (!other_bases.contains(n) && !others.contains(n)))
        .collect()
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
    for n in crate::banner::preview::PREVIEW_ASSETS {
        add(n, false);
    }
    // Años de lanzamiento (libretro-database), por CRC.
    match p {
        Platform::Gb => add("db_anio_gb", false),
        Platform::Gbc => add("db_anio_gbc", false),
        Platform::Gba => add("db_anio_gba", false),
        Platform::Nes => add("db_anio_nes", false),
        Platform::Fds => add("db_anio_fds", false),
        Platform::Snes => add("db_anio_snes", false),
        Platform::Gen => add("db_anio_gen", false),
        Platform::Gg => add("db_anio_gg", false),
        Platform::Pce => add("db_anio_pce", false),
        _ => {}
    }
    // BIOS que el usuario pone en recursos/ (opcionales).
    match p {
        Platform::Fds => add("disksys.rom", false),
        Platform::Gba => add("gba_bios.bin", false),
        Platform::Ps1 => add("db_ps1", false),
        Platform::Arcade => add("db_arcade", false),
        _ => {}
    }
    for m in p.methods() {
        add(m.base, method_ready(p, m));
        for (n, req) in method_assets(p, m.id) {
            add(n, req);
        }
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
            Platform::Gg => "db_mame_gg",
            Platform::Pce => "db_mame_pce",
            Platform::Ps1 => "db_mame_ps1",
            Platform::Web => "db_mame_web",
            Platform::Arcade => "db_mame_arcade",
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

/// Funciones que se pueden asignar a un botón de la 3DS: (id, nombre).
pub fn mapping_functions(p: Platform, m: &MethodInfo) -> Vec<(&'static str, String)> {
    let mut v: Vec<(&'static str, String)> = vec![("nul", "Nada".into())];
    let pad = match p {
        Platform::Nes => "NES",
        Platform::Fds => "Famicom",
        Platform::Snes => "SNES",
        Platform::Gb => "Game Boy",
        Platform::Gbc => "Game Boy Color",
        Platform::Gba => "GBA",
        Platform::Gen => "Mega Drive",
        Platform::Gg => "Game Gear",
        Platform::Pce => "PC Engine",
        Platform::Ps1 => "PlayStation",
        Platform::Web => "Navegador",
        Platform::Arcade => "Arcade",
    };
    let mut buttons: Vec<(&'static str, &str)> = vec![
        ("input_player1_up_", "Cruceta arriba"),
        ("input_player1_down_", "Cruceta abajo"),
        ("input_player1_left_", "Cruceta izquierda"),
        ("input_player1_right_", "Cruceta derecha"),
        ("input_player1_a_", "Botón A"),
        ("input_player1_b_", "Botón B"),
    ];
    match p {
        Platform::Snes => buttons.extend([("input_player1_x_", "Botón X"), ("input_player1_y_", "Botón Y"), ("input_player1_l_", "Botón L"), ("input_player1_r_", "Botón R")]),
        Platform::Gba | Platform::Fds => buttons.extend([("input_player1_l_", "Botón L"), ("input_player1_r_", "Botón R")]),
        Platform::Gen => buttons.extend([
            ("input_player1_y_", "Botón A"),
            ("input_player1_a_", "Botón C"),
            ("input_player1_l_", "Botón X"),
            ("input_player1_x_", "Botón Y"),
            ("input_player1_r_", "Botón Z"),
            ("input_player1_select_", "Botón Mode"),
        ]),
        _ => {}
    }
    if p == Platform::Gen {
        // En Mega Drive, B de RetroArch es el botón B y A es C.
        buttons.retain(|(id, n)| !(*id == "input_player1_a_" && *n == "Botón A"));
    }
    buttons.push(("input_player1_start_", "Start"));
    if p != Platform::Gen {
        buttons.push(("input_player1_select_", "Select"));
    }
    for (id, n) in buttons {
        v.push((id, format!("{pad} - {n}")));
    }
    match (m.kind, m.id) {
        (MethodKind::RetroArch, _) => {
            for (id, n) in [
                ("input_toggle_fast_forward_", "Avance rápido (activar)"),
                ("input_hold_fast_forward_", "Avance rápido (mantener)"),
                ("input_load_state_", "Cargar estado"),
                ("input_save_state_", "Guardar estado"),
                ("input_exit_emulator_", "Salir del juego"),
                ("input_rewind_", "Rebobinar"),
                ("input_pause_toggle_", "Pausa"),
                ("input_reset_", "Reiniciar juego"),
                ("input_audio_mute_", "Silenciar"),
                ("input_slowmotion_", "Cámara lenta"),
                ("input_menu_toggle_", "Menú de RetroArch"),
                ("input_player1_turbo_", "Turbo (mantener)"),
                ("input_screenshot_", "Captura de pantalla"),
            ] {
                v.push((id, format!("RetroArch - {n}")));
            }
        }
        (MethodKind::Homebrew, "virtuanes") => {
            for (id, n) in [
                ("ButtonMappingOpenEmulatorMenu", "Abrir menú"),
                ("ButtonMappingDisableFramelimitHold", "Sin límite de velocidad (mantener)"),
                ("ButtonMappingInsertCoin1", "Insertar moneda 1"),
                ("ButtonMappingInsertCoin2", "Insertar moneda 2"),
            ] {
                v.push((id, format!("VirtuaNES - {n}")));
            }
        }
        (MethodKind::Homebrew, "snes9x_3ds") => {
            for (id, n) in [("ButtonMappingOpenEmulatorMenu_0", "Abrir menú"), ("ButtonMappingDisableFramelimitHold_0", "Sin límite de velocidad (mantener)")] {
                v.push((id, format!("Snes9x - {n}")));
            }
        }
        _ => {}
    }
    v
}

/// Botones de la 3DS en el orden de NSUI: (id, nombre).
pub const BUTTONS_3DS: [(&str, &str); 22] = [
    ("a", "A"), ("b", "B"), ("x", "X"), ("y", "Y"), ("l", "L"), ("r", "R"), ("zl", "ZL"), ("zr", "ZR"),
    ("select", "Select"), ("start", "Start"), ("dpad_up", "Cruceta ↑"), ("dpad_down", "Cruceta ↓"),
    ("dpad_left", "Cruceta ←"), ("dpad_right", "Cruceta →"), ("circle_up", "Circle Pad ↑"), ("circle_down", "Circle Pad ↓"),
    ("circle_left", "Circle Pad ←"), ("circle_right", "Circle Pad →"), ("cstick_up", "C-Stick ↑"), ("cstick_down", "C-Stick ↓"),
    ("cstick_left", "C-Stick ←"), ("cstick_right", "C-Stick →"),
];

/// Resoluciones que ofrece el método: (ancho, alto, nombre).
pub fn screen_presets(p: Platform, m: &MethodInfo) -> Vec<(u32, u32, &'static str)> {
    let (pw, ph) = p.pixel_perfect();
    let (rw, rh) = p.recommended();
    match (p, m.id) {
        (Platform::Snes, "snes9x_3ds") => vec![(pw, ph, "Píxel perfecto"), (292, 224, "Recomendada"), (400, 240, "Pantalla completa")],
        (_, "virtuanes") => vec![(pw, ph, "Píxel perfecto"), (rw, rh, "Recomendada"), (400, 240, "Pantalla completa")],
        _ => vec![(pw, ph, "Píxel perfecto"), (rw, rh, "Recomendada")],
    }
}

#[cfg(test)]
mod tests {
    use super::*;

    #[test]
    fn gb_family_defaults_to_recommended_screen() {
        for platform in [Platform::Gb, Platform::Gbc, Platform::Gba] {
            let project = Project::new(platform, vec![0; 16]);
            assert_eq!(
                (project.retroarch.screen_width, project.retroarch.screen_height),
                platform.recommended()
            );
        }
        let project = Project::new(Platform::Nes, vec![0; 16]);
        assert_eq!(
            (project.retroarch.screen_width, project.retroarch.screen_height),
            Platform::Nes.pixel_perfect()
        );
    }
}
