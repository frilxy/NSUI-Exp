//! Datos fijos de cada consola (los mismos que usaba NSUI).
use crate::banner::styles::BannerStyle;
use crate::retroarch::Mapping;

#[derive(Clone, Copy, Debug, PartialEq, Eq, Hash)]
pub enum Platform {
    Nes,
    Fds,
    Snes,
    Gb,
    Gbc,
    Gba,
    Gen,
    Gg,
    Pce,
    Ps1,
    Web,
    Arcade,
}

/// Un método de inyección: emulador (base CIA) y sus opciones.
#[derive(Clone, Copy, Debug)]
pub struct MethodInfo {
    pub id: &'static str,
    pub name: &'static str,
    pub base: &'static str,
    pub kind: MethodKind,
    /// Opciones del núcleo que van en `retroarch-core-options.cfg`.
    pub core_options: &'static [&'static str],
    /// Nota para mostrar (compatibilidad con Old 3DS, etc.).
    pub note: &'static str,
}

#[derive(Clone, Copy, Debug, PartialEq, Eq)]
pub enum MethodKind {
    /// Forwarder de RetroArch (ROM y configuración en el RomFS).
    RetroArch,
    /// Virtual Console de Nintendo.
    VirtualConsole,
    /// Emulador homebrew propio (VirtuaNES / Snes9x para 3DS).
    Homebrew,
    /// Emulador propio con la ROM en el RomFS (PS1: PSX3D/BreadBox).
    Standalone,
}

const GAMBATTE: &[&str] = &[
    "gambatte_gb_colorization", "gambatte_gb_internal_palette", "gambatte_gbc_color_correction", "gambatte_gb_hwmode",
    "gambatte_gb_link_mode", "gambatte_gb_link_network_port", "gambatte_gb_link_network_server_ip_octet1",
    "gambatte_gb_link_network_server_ip_octet2", "gambatte_gb_link_network_server_ip_octet3", "gambatte_gb_link_network_server_ip_octet4",
];
const TGBDUAL: &[&str] = &["tgbdual_gblink_enable", "tgbdual_screen_placement", "tgbdual_switch_screens", "tgbdual_single_screen_mp"];
const FCEUMM: &[&str] = &[
    "fceumm_region", "fceumm_aspect", "fceumm_palette", "fceumm_use_ntsc", "fceumm_nospritelimit", "fceumm_sndvolume", "fceumm_sndquality",
    "fceumm_swapduty", "fceumm_turbo_enable", "fceumm_turbo_delay", "fceumm_zapper_mode", "fceumm_show_crosshair", "fceumm_overclocking",
];
const NESTOPIA: &[&str] = &[
    "nestopia_blargg_ntsc_filter", "nestopia_palette", "nestopia_nospritelimit", "nestopia_overclock", "nestopia_fds_auto_insert",
    "nestopia_aspect", "nestopia_genie_distortion", "nestopia_favored_system", "nestopia_ram_power_state", "nestopia_turbo_pulse",
];
const VIRTUANES: &[&str] = &["virtuanes_font", "virtuanes_vol", "virtuanes_frameskips", "virtuanes_framerate", "virtuanes_allSprites"];
const CATSFC: &[&str] = &["catsfc_VideoMode"];
const SNES9X3DS: &[&str] = &["snes9x_font", "snes9x_frameskips", "snes9x_framerate", "snes9x_vol", "snes9x_palFix", "snes9x_sram_interval", "snes9x_force_sram_write"];
const PICODRIVE: &[&str] = &[
    "picodrive_input1", "picodrive_input2", "picodrive_sprlim", "picodrive_ramcart", "picodrive_region", "picodrive_region_fps", "picodrive_aspect", "picodrive_drc",
];
const GENESIS_PLUS_GX: &[&str] = &[
    "genesis_plus_gx_system_hw", "genesis_plus_gx_region_detect", "genesis_plus_gx_force_dtack", "genesis_plus_gx_bios", "genesis_plus_gx_bram",
    "genesis_plus_gx_addr_error", "genesis_plus_gx_lock_on", "genesis_plus_gx_ym2413", "genesis_plus_gx_dac_bits", "genesis_plus_gx_blargg_ntsc_filter",
    "genesis_plus_gx_lcd_filter", "genesis_plus_gx_overscan", "genesis_plus_gx_gg_extra", "genesis_plus_gx_aspect_ratio", "genesis_plus_gx_render",
    "genesis_plus_gx_gun_cursor", "genesis_plus_gx_invert_mouse",
];
const MGBA: &[&str] = &["mgba_solar_sensor_level", "mgba_allow_opposing_directions", "mgba_use_bios", "mgba_skip_bios", "mgba_idle_optimization", "mgba_frameskip"];
const GPSP: &[&str] = &["gpsp_drc"];
const NEO3DS: &[&str] = &["neo3ds_sistema", "neo3ds_region"];

const fn m(id: &'static str, name: &'static str, base: &'static str, kind: MethodKind, core_options: &'static [&'static str], note: &'static str) -> MethodInfo {
    MethodInfo { id, name, base, kind, core_options, note }
}
use MethodKind::*;

const GB_METHODS: &[MethodInfo] = &[
    m("vc", "Virtual Console", "base_cia_gb_vc", VirtualConsole, &[], "Funciona en Old y New 3DS."),
    m("vc_linking", "Virtual Console (cable link)", "base_cia_gb_vc_linking", VirtualConsole, &[], "Juego en red local entre dos consolas."),
    m("vc_alternative", "Virtual Console (alternativa)", "base_cia_gb_vc_alternative", VirtualConsole, &[], "Otra base de la VC por si la normal falla."),
    m("gambatte", "Gambatte (RetroArch)", "base_cia_gb_gambatte", RetroArch, GAMBATTE, ""),
    m("gambatte_2026", "Gambatte (RetroArch 1.22)", "base_cia_gb_gambatte_2026", RetroArch, GAMBATTE, "Nuevo (2026), en prueba."),
    m("tgbdual", "TGB Dual (RetroArch)", "base_cia_gb_tgb_dual", RetroArch, TGBDUAL, ""),
    m("tgbdual_2026", "TGB Dual (RetroArch 1.22)", "base_cia_gb_tgb_dual_2026", RetroArch, TGBDUAL, "Nuevo (2026), en prueba."),
];
const GBC_METHODS: &[MethodInfo] = &[
    m("vc", "Virtual Console", "base_cia_gb_vc", VirtualConsole, &[], "Funciona en Old y New 3DS."),
    m("vc_linking", "Virtual Console (cable link)", "base_cia_gbc_vc_new", VirtualConsole, &[], "Juego en red local entre dos consolas."),
    m("vc_alternative", "Virtual Console (alternativa)", "base_cia_gb_vc_alternative", VirtualConsole, &[], "Otra base de la VC por si la normal falla."),
    m("gambatte", "Gambatte (RetroArch)", "base_cia_gb_gambatte", RetroArch, GAMBATTE, ""),
    m("gambatte_2026", "Gambatte (RetroArch 1.22)", "base_cia_gb_gambatte_2026", RetroArch, GAMBATTE, "Nuevo (2026), en prueba."),
    m("tgbdual", "TGB Dual (RetroArch)", "base_cia_gb_tgb_dual", RetroArch, TGBDUAL, ""),
    m("tgbdual_2026", "TGB Dual (RetroArch 1.22)", "base_cia_gb_tgb_dual_2026", RetroArch, TGBDUAL, "Nuevo (2026), en prueba."),
];
const NES_METHODS: &[MethodInfo] = &[
    m("vc", "Virtual Console", "base_cia_nes_vc", VirtualConsole, &[], "Funciona en Old y New 3DS."),
    m("vc_alternative", "Virtual Console (alternativa)", "base_cia_gb_vc", VirtualConsole, &[], ""),
    m("virtuanes", "VirtuaNES para 3DS", "base_cia_nes_virtuanes_for_3ds", Homebrew, VIRTUANES, "Emulador homebrew, rápido en Old 3DS."),
    m("fceumm", "FCEUmm (RetroArch)", "base_cia_nes_fceumm", RetroArch, FCEUMM, ""),
    m("fceumm_2026", "FCEUmm (RetroArch 1.22)", "base_cia_nes_fceumm_2026", RetroArch, FCEUMM, "Nuevo (2026), en prueba."),
    m("quicknes", "QuickNES (RetroArch)", "base_cia_nes_quicknes", RetroArch, &[], ""),
    m("quicknes_2026", "QuickNES (RetroArch 1.22)", "base_cia_nes_quicknes_2026", RetroArch, &[], "Nuevo (2026), en prueba."),
    m("nestopia", "Nestopia (RetroArch)", "base_cia_nes_nestopia", RetroArch, NESTOPIA, ""),
    m("nestopia_2026", "Nestopia (RetroArch 1.22)", "base_cia_nes_nestopia_2026", RetroArch, NESTOPIA, "Nuevo (2026), en prueba."),
];
const FDS_METHODS: &[MethodInfo] = &[
    m("vc", "Virtual Console", "base_cia_nes_vc", VirtualConsole, &[], "Funciona en Old y New 3DS."),
    m("virtuanes", "VirtuaNES para 3DS", "base_cia_nes_virtuanes_for_3ds", Homebrew, VIRTUANES, ""),
    m("fceumm", "FCEUmm (RetroArch)", "base_cia_nes_fceumm", RetroArch, FCEUMM, ""),
    m("fceumm_2026", "FCEUmm (RetroArch 1.22)", "base_cia_nes_fceumm_2026", RetroArch, FCEUMM, "Nuevo (2026), en prueba."),
    m("nestopia", "Nestopia (RetroArch)", "base_cia_nes_nestopia", RetroArch, NESTOPIA, ""),
    m("nestopia_2026", "Nestopia (RetroArch 1.22)", "base_cia_nes_nestopia_2026", RetroArch, NESTOPIA, "Nuevo (2026), en prueba."),
];
const SNES_METHODS: &[MethodInfo] = &[
    m("vc", "Virtual Console", "base_cia_snes_vc", VirtualConsole, &[], "Solo New 3DS (la VC de SNES no corre en Old 3DS)."),
    m("pocketsnes", "PocketSNES (RetroArch)", "base_cia_snes_pocketsnes", RetroArch, &[], ""),
    m("pocketsnes_2026", "PocketSNES (RetroArch 1.22)", "base_cia_snes_pocketsnes_2026", RetroArch, &[], "Nuevo (2026), en prueba."),
    m("catsfc", "CATSFC (RetroArch)", "base_cia_snes_catsfc", RetroArch, CATSFC, ""),
    m("catsfc_2026", "CATSFC (RetroArch 1.22)", "base_cia_snes_catsfc_2026", RetroArch, CATSFC, "Nuevo (2026), en prueba."),
    m("catsfc_plus", "CATSFC Plus (RetroArch)", "base_cia_snes_catsfc_plus", RetroArch, CATSFC, ""),
    m("catsfc_plus_2026", "CATSFC Plus (RetroArch 1.22)", "base_cia_snes_catsfc_plus_2026", RetroArch, CATSFC, "Nuevo (2026), en prueba."),
    m("snes9x_3ds", "Snes9x para Old 3DS", "base_cia_snes_snes9x_for_old_3ds", Homebrew, SNES9X3DS, "Recomendado en Old 3DS."),
];
const GBA_METHODS: &[MethodInfo] = &[
    m("vc", "Virtual Console", "base_cia_gba_vc", VirtualConsole, &[], "Recomendado. Funciona en Old y New 3DS. Hasta 32 MB."),
    m("mgba", "mGBA (RetroArch)", "base_cia_gba_mgba", RetroArch, MGBA, "Mejor en New 3DS."),
    m("mgba_2026", "mGBA (RetroArch 1.22)", "base_cia_gba_mgba_2026", RetroArch, MGBA, "Nuevo (2026), en prueba."),
    m("gpsp", "gpSP (RetroArch)", "base_cia_gba_gpsp", RetroArch, GPSP, "Experimental: puede reiniciar una Old 3DS."),
    m("gpsp_2026", "gpSP (RetroArch 1.22)", "base_cia_gba_gpsp_2026", RetroArch, GPSP, "Nuevo (2026): prueba si ya no reinicia la Old 3DS."),
];
const GG_METHODS: &[MethodInfo] = &[
    m("vc", "Virtual Console", "base_cia_gg_vc", VirtualConsole, &[], "Base: VC de Sonic 2 (Asdolo). Funciona en Old y New 3DS."),
];
const PCE_METHODS: &[MethodInfo] = &[
    m("vc", "Virtual Console", "base_cia_pce_vc", VirtualConsole, &[], "Base: VC de Bomberman '94 (Asdolo). Solo HuCard (.pce), no CD."),
];
const PS1_METHODS: &[MethodInfo] = &[
    m("psx3d", "PSX3D (BreadBox)", "base_cia_ps1_psx3d", Standalone, &[], "Emulador PSX3D de BreadChaser; funciona en Old 3DS. Formatos de un solo archivo: CHD (recomendado), PBP o ISO."),
];
const WEB_METHODS: &[MethodInfo] = &[
    m("navegador", "Navegador de la 3DS", "base_cia_web_navegador", Standalone, &[], "Abre la página en el navegador de la 3DS (Ultimate Web Forwarder de Asdolo)."),
];
const ARCADE_METHODS: &[MethodInfo] = &[
    m("cps2", "CPS2 (FB Alpha)", "base_cia_arcade_cps2", Standalone, &[], "Capcom CPS2 (CPS Forwarder Creator). Incluye qsound.zip. Pesado en Old 3DS."),
    m("cps1", "CPS1 (FB Alpha)", "base_cia_arcade_cps1", Standalone, &[], "Capcom CPS1 (CPS Forwarder Creator). Pesado en Old 3DS."),
    m("neogeo", "Neo Geo (FB Alpha)", "base_cia_arcade_neogeo", Standalone, &[], "Neo Geo (Neo-Geo Forwarder Creator). Incluye neogeo.zip; usa romsets non-merged (sin «parent»). Pesado en Old 3DS."),
    m("neo3ds", "Neo Geo (neo3ds)", "base_cia_arcade_neo3ds", Standalone, NEO3DS, "Motor neo3ds de zzcx88, hecho para la 3DS; recomendado en Old 3DS. Usa el romset de MAME (non-merged). Necesita /3ds/dspfirm.cdc para el sonido. En modo arcade la moneda es SELECT. Los botones, el turbo y la pantalla completa se ajustan dentro del juego. Solo uso no comercial."),
];
const GEN_METHODS: &[MethodInfo] = &[
    m("picodrive", "PicoDrive (RetroArch)", "base_cia_gen_picodrive", RetroArch, PICODRIVE, "Más rápido; recomendado en Old 3DS."),
    m("genesis_plus_gx", "Genesis Plus GX (RetroArch)", "base_cia_gen_genesis_plus_gx", RetroArch, GENESIS_PLUS_GX, "Más preciso; mejor en New 3DS."),
    m("genesis_plus_gx_2026", "Genesis Plus GX (RetroArch 1.22)", "base_cia_gen_genesis_plus_gx_2026", RetroArch, GENESIS_PLUS_GX, "Nuevo (2026), en prueba."),
];

pub const ALL: [Platform; 12] = [Platform::Gb, Platform::Gbc, Platform::Gba, Platform::Nes, Platform::Fds, Platform::Snes, Platform::Gen, Platform::Gg, Platform::Pce, Platform::Ps1, Platform::Web, Platform::Arcade];

impl Platform {
    pub fn id(self) -> &'static str {
        match self {
            Platform::Nes => "nes",
            Platform::Fds => "fds",
            Platform::Snes => "snes",
            Platform::Gb => "gb",
            Platform::Gbc => "gbc",
            Platform::Gba => "gba",
            Platform::Gen => "gen",
            Platform::Gg => "gg",
            Platform::Pce => "pce",
            Platform::Ps1 => "ps1",
            Platform::Web => "web",
            Platform::Arcade => "arcade",
        }
    }

    pub fn from_id(id: &str) -> Option<Self> {
        ALL.iter().copied().find(|p| p.id() == id)
    }

    pub fn name(self) -> &'static str {
        match self {
            Platform::Nes => "NES / Famicom",
            Platform::Fds => "Famicom Disk System",
            Platform::Snes => "Super Nintendo / Super Famicom",
            Platform::Gb => "Game Boy",
            Platform::Gbc => "Game Boy Color",
            Platform::Gba => "Game Boy Advance",
            Platform::Gen => "Mega Drive / Genesis",
            Platform::Gg => "Game Gear",
            Platform::Pce => "TurboGrafx-16 / PC Engine",
            Platform::Ps1 => "PlayStation",
            Platform::Web => "Sitio web",
            Platform::Arcade => "Arcade (CPS1, CPS2, Neo Geo)",
        }
    }

    /// Extensiones de ROM que se aceptan.
    pub fn extensions(self) -> &'static [&'static str] {
        match self {
            Platform::Nes => &["nes", "unf", "unif"],
            Platform::Fds => &["fds"],
            Platform::Snes => &["sfc", "smc", "fig", "swc"],
            Platform::Gb => &["gb"],
            Platform::Gbc => &["gbc"],
            Platform::Gba => &["gba", "agb"],
            Platform::Gen => &["md", "gen", "smd", "bin"],
            Platform::Gg => &["gg"],
            Platform::Pce => &["pce"],
            Platform::Ps1 => &["chd", "pbp", "iso"],
            Platform::Web => &["url"],
            Platform::Arcade => &["zip"],
        }
    }

    pub fn from_extension(ext: &str) -> Option<Self> {
        let e = ext.trim_start_matches('.').to_lowercase();
        ALL.iter().copied().find(|p| p.extensions().contains(&e.as_str()))
    }

    pub fn product_prefix(self) -> &'static str {
        match self {
            Platform::Nes => "NES-P-",
            Platform::Fds => "FDS-P-",
            Platform::Snes => "SMC-P-",
            Platform::Gb => "DMG-P-",
            Platform::Gbc => "CGB-P-",
            Platform::Gba => "AGB-P-",
            Platform::Gen => "GEN-P-",
            Platform::Gg => "SGG-P-",
            Platform::Pce => "PCE-P-",
            Platform::Ps1 => "PS1-P-",
            Platform::Web => "WEB-P-",
            Platform::Arcade => "ARC-P-",
        }
    }

    pub fn methods(self) -> &'static [MethodInfo] {
        match self {
            Platform::Nes => NES_METHODS,
            Platform::Fds => FDS_METHODS,
            Platform::Snes => SNES_METHODS,
            Platform::Gb => GB_METHODS,
            Platform::Gbc => GBC_METHODS,
            Platform::Gba => GBA_METHODS,
            Platform::Gen => GEN_METHODS,
            Platform::Gg => GG_METHODS,
            Platform::Pce => PCE_METHODS,
            Platform::Ps1 => PS1_METHODS,
            Platform::Web => WEB_METHODS,
            Platform::Arcade => ARCADE_METHODS,
        }
    }

    pub fn method(self, id: &str) -> Option<&'static MethodInfo> {
        self.methods().iter().find(|m| m.id == id)
    }

    pub fn pixel_perfect(self) -> (u32, u32) {
        match self {
            Platform::Nes | Platform::Fds => (256, 240),
            Platform::Snes => (256, 224),
            Platform::Gb | Platform::Gbc => (160, 144),
            Platform::Gba => (240, 160),
            Platform::Gen => (320, 224),
            Platform::Gg => (160, 144),
            Platform::Pce => (256, 224),
            Platform::Ps1 => (320, 240),
            Platform::Web => (400, 240),
            Platform::Arcade => (384, 224),
        }
    }

    pub fn recommended(self) -> (u32, u32) {
        match self {
            Platform::Nes | Platform::Fds => (284, 240),
            Platform::Snes => (292, 224),
            Platform::Gb | Platform::Gbc => (267, 240),
            Platform::Gba => (360, 240),
            Platform::Gen => (342, 240),
            Platform::Gg => (267, 240),
            Platform::Pce => (292, 224),
            Platform::Ps1 => (320, 240),
            Platform::Web => (400, 240),
            Platform::Arcade => (384, 224),
        }
    }

    /// NES y FDS recortan el overscan en RetroArch.
    pub fn checks_overscan(self) -> bool {
        matches!(self, Platform::Nes | Platform::Fds)
    }

    pub fn default_mapping(self) -> Mapping {
        let f = |s: &str| format!("input_player1_{s}_");
        let mut mp = Mapping::empty();
        mp.a = f("a");
        mp.b = f("b");
        mp.select = f("select");
        mp.start = f("start");
        mp.dpad_up = f("up");
        mp.dpad_down = f("down");
        mp.dpad_left = f("left");
        mp.dpad_right = f("right");
        mp.circle_up = f("up");
        mp.circle_down = f("down");
        mp.circle_left = f("left");
        mp.circle_right = f("right");
        match self {
            Platform::Fds | Platform::Gba => {
                mp.l = f("l");
                mp.r = f("r");
            }
            Platform::Snes | Platform::Gen => {
                mp.x = f("x");
                mp.y = f("y");
                mp.l = f("l");
                mp.r = f("r");
            }
            _ => {}
        }
        mp
    }

    /// Valores por defecto de las opciones de los núcleos (`CoreOptions`).
    pub fn default_core_options(self) -> Vec<(String, String)> {
        let v: &[(&str, &str)] = match self {
            Platform::Nes | Platform::Fds => &[
                ("fceumm_region", "Auto"), ("fceumm_aspect", "8:7 PAR"), ("fceumm_palette", "default"), ("fceumm_use_ntsc", "disabled"),
                ("fceumm_nospritelimit", "disabled"), ("fceumm_sndvolume", "150"), ("fceumm_sndquality", "Low"), ("fceumm_swapduty", "disabled"),
                ("fceumm_turbo_enable", "None"), ("fceumm_turbo_delay", "3"), ("fceumm_zapper_mode", "pointer"), ("fceumm_show_crosshair", "enabled"),
                ("fceumm_overclocking", "disabled"), ("nestopia_blargg_ntsc_filter", "disabled"), ("nestopia_palette", "cxa2025as"),
                ("nestopia_nospritelimit", "disabled"), ("nestopia_overclock", "1x"), ("nestopia_fds_auto_insert", "enabled"), ("nestopia_aspect", "auto"),
                ("nestopia_genie_distortion", "disabled"), ("nestopia_favored_system", "auto"), ("nestopia_ram_power_state", "0x00"),
                ("nestopia_turbo_pulse", "2"), ("virtuanes_font", "Tempesta"), ("virtuanes_vol", "200%"),
                ("virtuanes_frameskips", "max 1 consecutive skipped frame"), ("virtuanes_framerate", "Default based on ROM"), ("virtuanes_allSprites", "Hardware Accurate"),
            ],
            Platform::Gg | Platform::Pce | Platform::Ps1 | Platform::Web => &[],
            Platform::Arcade => &[("neo3ds_sistema", "Automático"), ("neo3ds_region", "Europa / Asia")],
            Platform::Snes => &[
                ("catsfc_VideoMode", "auto"), ("snes9x_font", "Tempesta"), ("snes9x_frameskips", "max 1 consecutive skipped frame"),
                ("snes9x_framerate", "Default based on ROM region"), ("snes9x_vol", "200%"), ("snes9x_palFix", "Disabled Style 2 - Faster than \"Enabled\""), ("snes9x_sram_interval", "60 seconds"), ("snes9x_force_sram_write", "Enabled"),
            ],
            Platform::Gb | Platform::Gbc => &[
                ("gambatte_gb_colorization", "disabled"), ("gambatte_gb_internal_palette", "GBC - Blue"), ("gambatte_gbc_color_correction", "enabled"),
                ("gambatte_gb_hwmode", "Auto"), ("gambatte_gb_link_mode", "Not Connected"), ("gambatte_gb_link_network_port", "56400"),
                ("gambatte_gb_link_network_server_ip_octet1", "0"), ("gambatte_gb_link_network_server_ip_octet2", "0"),
                ("gambatte_gb_link_network_server_ip_octet3", "0"), ("gambatte_gb_link_network_server_ip_octet4", "0"),
                ("tgbdual_gblink_enable", "disabled"), ("tgbdual_screen_placement", "horizontal"), ("tgbdual_switch_screens", "normal"),
                ("tgbdual_single_screen_mp", "both players"),
            ],
            Platform::Gba => &[
                ("mgba_solar_sensor_level", "0"), ("mgba_allow_opposing_directions", "OFF"), ("mgba_use_bios", "ON"), ("mgba_skip_bios", "OFF"),
                ("mgba_idle_optimization", "Remove Known"), ("mgba_frameskip", "0"), ("gpsp_drc", "enabled"),
            ],
            Platform::Gen => &[
                ("picodrive_input1", "6 button pad"), ("picodrive_input2", "6 button pad"), ("picodrive_sprlim", "disabled"), ("picodrive_ramcart", "disabled"),
                ("picodrive_region", "Auto"), ("picodrive_region_fps", "Auto"), ("picodrive_aspect", "PAR"), ("picodrive_drc", "enabled"),
                ("genesis_plus_gx_system_hw", "auto"), ("genesis_plus_gx_region_detect", "auto"), ("genesis_plus_gx_force_dtack", "enabled"),
                ("genesis_plus_gx_bios", "disabled"), ("genesis_plus_gx_bram", "per bios"), ("genesis_plus_gx_addr_error", "enabled"),
                ("genesis_plus_gx_lock_on", "disabled"), ("genesis_plus_gx_ym2413", "auto"), ("genesis_plus_gx_dac_bits", "disabled"),
                ("genesis_plus_gx_blargg_ntsc_filter", "disabled"), ("genesis_plus_gx_lcd_filter", "disabled"), ("genesis_plus_gx_overscan", "disabled"),
                ("genesis_plus_gx_gg_extra", "disabled"), ("genesis_plus_gx_aspect_ratio", "auto"), ("genesis_plus_gx_render", "single field"),
                ("genesis_plus_gx_gun_cursor", "no"), ("genesis_plus_gx_invert_mouse", "no"),
            ],
        };
        v.iter().map(|(k, x)| (k.to_string(), x.to_string())).collect()
    }

    /// Estilos de banner disponibles (el primero es el predeterminado).
    pub fn banner_styles(self) -> &'static [BannerStyle] {
        use BannerStyle::*;
        match self {
            Platform::Gb => &[Gb3d, ColoredFrame, Flat2d],
            Platform::Gbc => &[Gbc3d, ColoredFrame, Flat2d],
            Platform::Gba => &[Gba3d, Flat2d],
            Platform::Nes => &[Nes3d, Famicom3d, FamicomDisk3d, ColoredFrame, Flat2d],
            Platform::Fds => &[FamicomDisk3d, Famicom3d, Nes3d, ColoredFrame, Flat2d],
            Platform::Snes => &[Snes3d, SuperFamicom3d, ColoredFrame, Flat2d],
            Platform::Gen => &[MegaDrive3d, ColoredFrame, Flat2d],
            Platform::Gg | Platform::Pce | Platform::Ps1 | Platform::Web | Platform::Arcade => &[ColoredFrame, Flat2d],
        }
    }

    /// Color por defecto del marco/pantalla del banner (`DEFAULT_BANNER_COLOR`).
    pub fn default_frame_color(self) -> [u8; 3] {
        match self {
            Platform::Nes | Platform::Fds | Platform::Snes => [192, 192, 192],
            Platform::Gb => [224, 205, 183],
            Platform::Gbc => [81, 12, 125],
            Platform::Gba => [128, 80, 186],
            Platform::Gen | Platform::Gg => [32, 32, 32],
            Platform::Pce | Platform::Ps1 | Platform::Web | Platform::Arcade => [230, 230, 230],
        }
    }

    /// Color por defecto del cartucho (`DEFAULT_CART_COLOR`).
    pub fn default_cart_color(self) -> [u8; 3] {
        match self {
            Platform::Gb => [123, 109, 107],
            _ => [229, 26, 26],
        }
    }

    pub fn bcwav(self) -> &'static str {
        match self {
            Platform::Nes => "banner_bcwav_nes",
            Platform::Fds => "banner_bcwav_nes",
            Platform::Snes => "banner_bcwav_snes",
            Platform::Gb => "banner_bcwav_gb",
            Platform::Gbc => "banner_bcwav_gb",
            Platform::Gba => "banner_bcwav_gba",
            Platform::Gen => "banner_bcwav_gen",
            Platform::Gg => "banner_bcwav_gg",
            Platform::Pce => "banner_bcwav_pce",
            Platform::Ps1 | Platform::Web | Platform::Arcade => "banner_bcwav_gba",
        }
    }

    /// El ícono de GBA usa una imagen más ancha (46 px) que recorta los lados.
    pub fn wide_icon(self) -> bool {
        self == Platform::Gba
    }

    /// Libretro-thumbnails (carpeta del sistema).
    pub fn libretro_system(self) -> &'static str {
        match self {
            Platform::Nes => "Nintendo_-_Nintendo_Entertainment_System",
            Platform::Fds => "Nintendo_-_Family_Computer_Disk_System",
            Platform::Snes => "Nintendo_-_Super_Nintendo_Entertainment_System",
            Platform::Gb => "Nintendo_-_Game_Boy",
            Platform::Gbc => "Nintendo_-_Game_Boy_Color",
            Platform::Gba => "Nintendo_-_Game_Boy_Advance",
            Platform::Gen => "Sega_-_Mega_Drive_-_Genesis",
            Platform::Gg => "Sega_-_Game_Gear",
            Platform::Pce => "NEC_-_PC_Engine_-_TurboGrafx_16",
            Platform::Ps1 => "Sony_-_PlayStation",
            Platform::Web => "",
            Platform::Arcade => "FBNeo_-_Arcade_Games",
        }
    }
}
