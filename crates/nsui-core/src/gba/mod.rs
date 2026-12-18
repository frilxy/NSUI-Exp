//! Inyección de GBA: Virtual Console (AGB_FIRM) y forwarders de RetroArch
//! (mGBA, gpSP). Replica `frmGBAInject.ExportCIA` de NSUI.
pub mod cart;
pub mod sleephack;

use crate::banner::gba::{self as gba_banner, GbaBanner};
use crate::db::XmlDb;
use crate::gfx::RgbaImage;
use crate::icon::{apply_flags, build_smdh, compose_icon, IconFlags, IconFrame};
use crate::retroarch::{core_options_cfg, retroarch_cfg, Mapping, RetroArchOptions};
use crate::text::safe_game_name;
use crate::{Assets, BaseCia, Error, Result};
use cart::{cart_info, next_pow2, vc_save_flag, CartInfo, SaveType};

pub const PIXEL_PERFECT: (u32, u32) = (240, 160);
pub const RECOMMENDED: (u32, u32) = (360, 240);
pub const PRODUCT_CODE_PREFIX: &str = "AGB-P-";
const VC_FOOTER_SIZE: usize = 864;
pub const CORE_OPTIONS_MGBA: [&str; 6] =
    ["mgba_solar_sensor_level", "mgba_allow_opposing_directions", "mgba_use_bios", "mgba_skip_bios", "mgba_idle_optimization", "mgba_frameskip"];
pub const CORE_OPTIONS_GPSP: [&str; 1] = ["gpsp_drc"];

#[derive(Clone, Copy, Debug, PartialEq, Eq)]
pub enum Method {
    VirtualConsole,
    MgbaForwarder,
    GpspForwarder,
}

impl Method {
    pub fn base_asset(self) -> &'static str {
        match self {
            Method::VirtualConsole => "base_cia_gba_vc",
            Method::MgbaForwarder => "base_cia_gba_mgba",
            Method::GpspForwarder => "base_cia_gba_gpsp",
        }
    }
    pub fn is_forwarder(self) -> bool {
        self != Method::VirtualConsole
    }
}

#[derive(Clone, Copy, Debug, PartialEq, Eq)]
pub enum ColorConfig {
    Original,
    Darker1,
    Darker2,
}

/// Opciones del proyecto GBA (las que guardaba un `.uip`, sin imágenes).
#[derive(Clone, Debug)]
pub struct GbaProject {
    pub rom: Vec<u8>,
    /// Extensión de la ROM en minúsculas, sin punto (`gba`).
    pub rom_ext: String,
    pub method: Method,
    pub title_id: String,
    pub product_code: String,
    pub short_name: String,
    pub long_name: String,
    pub publisher: String,
    pub minor: u8,
    pub micro: u8,
    /// Imagen para el ícono (portada o pantalla de título). `None` = negro.
    pub icon_image: Option<RgbaImage>,
    pub icon_frame: IconFrame,
    pub icon_fit_by_height: bool,
    /// SMDH importado (reemplaza al ícono generado; se le aplican las banderas).
    pub imported_icon: Option<Vec<u8>>,
    pub banner: GbaBanner,
    /// `banner.bnr` importado (reemplaza al generado).
    pub imported_banner: Option<Vec<u8>>,
    /// TTF/OTF para el pie del banner (`None` = Liberation Sans Bold incluida).
    pub footer_font: Option<Vec<u8>>,
    pub hide_from_activity_log: bool,
    pub ips_patches: Vec<Vec<u8>>,
    /// Opción de guardado elegida (`GBAVCSaveTypesIndex`), 0 = automática.
    pub save_type_index: i32,
    /// Fantasma de pantalla de la VC (0 = el de NSUI por defecto).
    pub ghosting: u8,
    pub color: ColorConfig,
    pub apply_sleep_patch: bool,
    pub apply_reboot_patch: bool,
    /// Base distinta a la de NSUI (forwarders nuevos de RetroArch 1.22).
    pub base_override: Option<&'static str>,
    /// Combinaciones de botones (máscaras de `sleephack::buttons`).
    pub sleep_combo: u32,
    pub wake_combo: u32,
    pub reboot_combo: u32,
    pub retroarch: RetroArchOptions,
    pub core_options: Vec<(String, String)>,
    /// BIOS de GBA para los forwarders (opcional; mGBA trae uno integrado).
    pub gba_bios: Option<Vec<u8>>,
    /// Imagen de la pantalla inferior ya convertida (`bottom.bin`).
    pub bottom_screen: Option<Vec<u8>>,
    /// Imitar el bug de NSUI que dejaba restos del código anterior (`...3DS`).
    pub legacy_product_code: bool,
}

impl GbaProject {
    pub fn new(rom: Vec<u8>, method: Method) -> Self {
        Self {
            rom,
            rom_ext: "gba".into(),
            method,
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
            banner: GbaBanner::default(),
            imported_banner: None,
            footer_font: None,
            hide_from_activity_log: false,
            ips_patches: Vec::new(),
            save_type_index: 0,
            ghosting: 0,
            color: ColorConfig::Original,
            apply_sleep_patch: false,
            apply_reboot_patch: false,
            base_override: None,
            sleep_combo: sleephack::DEFAULT_SLEEP,
            wake_combo: sleephack::DEFAULT_WAKE_UP,
            reboot_combo: sleephack::DEFAULT_HARD_RESET,
            retroarch: RetroArchOptions {
                screen_width: RECOMMENDED.0,
                screen_height: RECOMMENDED.1,
                bilinear_filter: true,
                rewind: false,
                auto_save_and_load: true,
                mapping: Mapping::default_gba(),
            },
            core_options: default_core_options(),
            gba_bios: None,
            bottom_screen: None,
            legacy_product_code: false,
        }
    }
}

pub fn default_core_options() -> Vec<(String, String)> {
    [
        ("mgba_solar_sensor_level", "0"),
        ("mgba_allow_opposing_directions", "OFF"),
        ("mgba_use_bios", "ON"),
        ("mgba_skip_bios", "OFF"),
        ("mgba_idle_optimization", "Remove Known"),
        ("mgba_frameskip", "0"),
        ("gpsp_drc", "enabled"),
    ]
    .iter()
    .map(|(k, v)| (k.to_string(), v.to_string()))
    .collect()
}

/// Bases de datos para detectar el guardado (opcionales: sin ellas se busca la firma en la ROM).
pub struct GbaDbs {
    pub mame: Option<XmlDb>,
    pub savetypes: Option<XmlDb>,
}

impl GbaDbs {
    pub fn load(assets: &Assets) -> Self {
        Self {
            mame: assets.text("db_mame_gba").ok().map(XmlDb::parse),
            savetypes: assets.text("db_savetype_gba").ok().map(XmlDb::parse),
        }
    }
}

/// Parche IPS (incluye RLE y la extensión de truncado).
pub fn apply_ips(rom: &mut Vec<u8>, ips: &[u8]) -> Result<()> {
    if !ips.starts_with(b"PATCH") {
        return Err(Error::Invalid("el parche no es IPS (falta la cabecera PATCH)".into()));
    }
    let mut p = 5;
    let rd = |p: usize, n: usize| ips.get(p..p + n).ok_or_else(|| Error::Invalid("parche IPS incompleto".into()));
    loop {
        let o = rd(p, 3)?;
        if o == b"EOF" {
            p += 3;
            if let Ok(t) = rd(p, 3) {
                let len = ((t[0] as usize) << 16) | ((t[1] as usize) << 8) | t[2] as usize;
                rom.truncate(len);
            }
            return Ok(());
        }
        let off = ((o[0] as usize) << 16) | ((o[1] as usize) << 8) | o[2] as usize;
        let s = rd(p + 3, 2)?;
        let size = ((s[0] as usize) << 8) | s[1] as usize;
        p += 5;
        if size == 0 {
            let r = rd(p, 3)?;
            let n = ((r[0] as usize) << 8) | r[1] as usize;
            if rom.len() < off + n {
                rom.resize(off + n, 0);
            }
            rom[off..off + n].fill(r[2]);
            p += 3;
        } else {
            let d = rd(p, size)?;
            if rom.len() < off + size {
                rom.resize(off + size, 0);
            }
            rom[off..off + size].copy_from_slice(d);
            p += size;
        }
    }
}

/// Tamaño de la ROM en `code.bin` (potencia de 2 en MB). NSUI daba 0 con ROMs
/// de menos de 1 MB; aquí se usa 1 MB como mínimo.
pub fn vc_body_size(rom_size: u32) -> u32 {
    ((next_pow2(rom_size) >> 20) << 20).max(1 << 20)
}

/// Pie de 864 bytes que la VC de GBA espera al final de `code.bin`.
pub fn vc_footer(assets: &Assets, info: &CartInfo, ghosting: u8, color: ColorConfig, save_flag: u8) -> Result<Vec<u8>> {
    let mut f = assets.get("code_bin_footer_gba")?.to_vec();
    if f.len() != VC_FOOTER_SIZE {
        return Err(Error::Invalid("code_bin_footer_gba con tamaño inesperado".into()));
    }
    let size = vc_body_size(info.rom_size).to_le_bytes();
    f[4..8].copy_from_slice(&size);
    f[8] = save_flag;
    f[32] = 254u8.wrapping_sub(ghosting);
    let patch = assets.get(match color {
        ColorConfig::Original => "code_bin_gba_color_patch_original",
        ColorConfig::Darker1 => "code_bin_gba_color_patch_dark1",
        ColorConfig::Darker2 => "code_bin_gba_color_patch_dark2",
    })?;
    f[36..36 + patch.len()].copy_from_slice(patch);
    f[824..828].copy_from_slice(&size);
    f[836..840].copy_from_slice(&size);
    f[858] = size[2];
    f[859] = size[3];
    Ok(f)
}

/// Resultado del armado, con datos útiles para mostrar al usuario.
pub struct GbaExport {
    pub cia: Vec<u8>,
    pub cart: CartInfo,
    pub warnings: Vec<String>,
}

pub fn export_cia(p: &GbaProject, assets: &Assets, dbs: &GbaDbs) -> Result<GbaExport> {
    let mut warnings = Vec::new();
    let (icon, banner) = build_art(p, assets)?;
    let mut base = BaseCia::open(assets.get(p.base_override.unwrap_or(p.method.base_asset()))?)?;
    let mut rom = p.rom.clone();
    for ips in &p.ips_patches {
        apply_ips(&mut rom, ips)?;
    }
    if p.apply_sleep_patch || p.apply_reboot_patch {
        rom = sleephack::patch_rom(&rom, p.apply_sleep_patch, p.apply_reboot_patch, p.sleep_combo, p.wake_combo, p.reboot_combo)?;
    }
    let info = cart_info(&rom, dbs.mame.as_ref(), dbs.savetypes.as_ref());
    match p.method {
        Method::VirtualConsole => {
            let flag = vc_save_flag(p.save_type_index, info.save_type, info.has_rtc);
            let footer = vc_footer(assets, &info, p.ghosting, p.color, flag)?;
            let body = vc_body_size(info.rom_size) as usize;
            if rom.len() > body {
                return Err(Error::Invalid("la ROM es demasiado chica o mide algo raro para la VC".into()));
            }
            let mut code = vec![0u8; body + VC_FOOTER_SIZE];
            code[..rom.len()].copy_from_slice(&rom);
            code[body..].copy_from_slice(&footer);
            base.set_exefs(".code", code)?;
            if info.rom_size > 32 * 1024 * 1024 {
                warnings.push("la VC de GBA no admite ROMs de más de 32 MB".into());
            }
        }
        Method::MgbaForwarder | Method::GpspForwarder => {
            if rom.len() > 16 * 1024 * 1024 {
                warnings.push(format!(
                    "ROM de {} MB: en una Old 3DS los forwarders de RetroArch con ROMs grandes pueden no arrancar por memoria; usa la Virtual Console si se puede",
                    rom.len() / (1024 * 1024)
                ));
            }
            base.set_romfs_file(&format!("rom.{}", p.rom_ext), rom.clone());
        }
    }
    if p.method.is_forwarder() {
        if let Some(bios) = &p.gba_bios {
            base.set_romfs_file("gba_bios.bin", bios.clone());
        }
        let internal = format!("gba_{}_{}", p.title_id.to_lowercase(), safe_game_name(&p.short_name));
        if let Some(bottom) = &p.bottom_screen {
            base.set_romfs_file("bottom.bin", bottom.clone());
        }
        let mut cfg = retroarch_cfg(assets.text("retroarch_cfg")?, &p.retroarch, &internal, PIXEL_PERFECT);
        if p.base_override.is_some() {
            cfg = crate::retroarch::cfg_forwarder_2026(&cfg, &internal);
        }
        if p.method == Method::GpspForwarder {
            cfg = cfg.replace("video_frame_delay = \"0\"", "video_frame_delay = \"1\"");
        }
        base.set_romfs_file("retroarch.cfg", cfg.into_bytes());
        base.set_romfs_file("internal_name.txt", internal.clone().into_bytes());
        base.set_romfs_file("rom_path.txt", format!("romfs:/rom.{}", p.rom_ext).into_bytes());
        let keys: &[&str] = if p.method == Method::MgbaForwarder { &CORE_OPTIONS_MGBA } else { &CORE_OPTIONS_GPSP };
        base.set_romfs_file("retroarch-core-options.cfg", core_options_cfg(&p.core_options, keys).into_bytes());
    }
    base.set_exefs("icon", icon)?;
    base.set_exefs("banner", banner)?;
    base.set_title_id(&p.title_id)?;
    if p.method == Method::VirtualConsole && info.save_type == SaveType::SomeFlash1m {
        base.exheader[0x1C1] = 4;
        base.exheader[0x1C2] = 4;
    }
    base.set_product_code(&format!("{PRODUCT_CODE_PREFIX}{}", p.product_code), p.legacy_product_code)?;
    let cia = base.build(p.minor, p.micro)?;
    Ok(GbaExport { cia, cart: info, warnings })
}

/// Banderas del SMDH según el método (como NSUI).
pub fn icon_flags(p: &GbaProject) -> IconFlags {
    IconFlags {
        auto_save_on_exit: p.method.is_forwarder() && p.retroarch.auto_save_and_load,
        show_on_activity_log: !p.hide_from_activity_log,
        disable_save_backups: true,
        new3ds_exclusive: false,
    }
}

/// Ícono (SMDH) y banner del proyecto.
pub fn build_art(p: &GbaProject, assets: &Assets) -> Result<(Vec<u8>, Vec<u8>)> {
    let icon = match &p.imported_icon {
        Some(smdh) => {
            let mut s = crate::icon::import_smdh(assets, smdh)?;
            apply_flags(&mut s, icon_flags(p));
            s
        }
        None => {
            let i24 = compose_icon(assets, p.icon_image.as_ref(), p.icon_frame, p.icon_fit_by_height, 24, true)?;
            let i48 = compose_icon(assets, p.icon_image.as_ref(), p.icon_frame, p.icon_fit_by_height, 48, true)?;
            let long = if p.long_name.is_empty() { &p.short_name } else { &p.long_name };
            build_smdh(assets, &p.short_name, long, &p.publisher, &i24, &i48, icon_flags(p))?
        }
    };
    let banner = match &p.imported_banner {
        Some(b) => b.clone(),
        None => gba_banner::build(assets, &p.banner, p.footer_font.as_deref())?,
    };
    Ok((icon, banner))
}
