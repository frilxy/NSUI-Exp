//! VC de Super Nintendo y forwarder de Snes9x para Old 3DS (`frmSNESInject`).
use super::{function_mask, option_index, png_bytes, replace_at, VcOptions, FONT_TABLE, FRAMESKIP_TABLE, VOLUME_TABLE};
use crate::{assets::Assets, base::BaseCia, retroarch::Mapping, Error, Result};

#[derive(Clone, Copy, Debug, PartialEq, Eq, Default)]
pub enum MapType {
    #[default]
    LoRom,
    HiRom,
    ExLoRom,
    ExHiRom,
    SuperFxRom,
    Sa1Rom,
    Spc7110Rom,
    BsxRom,
    BscLoRom,
    BscHiRom,
    StRom,
}

/// `cart_info_snes` de NSUI (heurística de bsnes).
#[derive(Clone, Copy, Debug, Default)]
pub struct SnesCartInfo {
    pub map_type: MapType,
    pub pal: bool,
    pub has_bsx_slot: bool,
    pub has_superfx: bool,
    pub has_sa1: bool,
    pub has_srtc: bool,
    pub has_sdd1: bool,
    pub has_spc7110: bool,
    pub has_spc7110rtc: bool,
    pub has_cx4: bool,
    pub has_dsp1: bool,
    pub has_dsp2: bool,
    pub has_dsp3: bool,
    pub has_dsp4: bool,
    pub has_obc1: bool,
    pub has_st010: bool,
    pub has_st011: bool,
    pub has_st018: bool,
    pub rom_size: u8,
}

fn at(d: &[u8], i: usize) -> u8 {
    d.get(i).copied().unwrap_or(0)
}

fn score_header(d: &[u8], addr: usize) -> u32 {
    if d.len() < addr + 64 {
        return 0;
    }
    let mut s: i32 = 0;
    let reset = at(d, addr + 60) as usize | (at(d, addr + 61) as usize) << 8;
    let checksum = at(d, addr + 30) as usize | (at(d, addr + 31) as usize) << 8;
    let complement = at(d, addr + 28) as usize | (at(d, addr + 29) as usize) << 8;
    let op = at(d, (addr & !0x7FFF) | (reset & 0x7FFF));
    let mapper = at(d, addr + 21) & 0xEF;
    if reset < 0x8000 {
        return 0;
    }
    if matches!(op, 0x78 | 0x18 | 0x38 | 0x9C | 0x4C | 0x5C) {
        s += 8;
    }
    if matches!(op, 0xC2 | 0xE2 | 0xAD | 0xAE | 0xAC | 0xAF | 0xA9 | 0xA2 | 0xA0 | 0x20 | 0x22) {
        s += 4;
    }
    if matches!(op, 0x40 | 0x60 | 0x6B | 0xCD | 0xEC | 0xCC) {
        s -= 4;
    }
    if matches!(op, 0x00 | 0x02 | 0xDB | 0x42 | 0xFF) {
        s -= 8;
    }
    if checksum + complement == 0xFFFF && checksum != 0 && complement != 0 {
        s += 4;
    }
    if (addr == 0x7FC0 && mapper == 0x20) || (addr == 0xFFC0 && mapper == 0x21) || (addr == 0x7FC0 && mapper == 0x22) || (addr == 0x40FFC0 && mapper == 0x25) {
        s += 2;
    }
    if at(d, addr + 26) == 0x33 {
        s += 2;
    }
    if at(d, addr + 22) < 8 {
        s += 1;
    }
    if at(d, addr + 23) < 16 {
        s += 1;
    }
    if at(d, addr + 23) < 8 {
        s += 1;
    }
    if at(d, addr + 25) < 14 {
        s += 1;
    }
    s.max(0) as u16 as u32
}

fn find_header(d: &[u8]) -> usize {
    let a = score_header(d, 0x7FC0);
    let b = score_header(d, 0xFFC0);
    let mut c = score_header(d, 0x40FFC0);
    if c != 0 {
        c += 4;
    }
    if a >= b && a >= c {
        0x7FC0
    } else if b >= c {
        0xFFC0
    } else {
        0x40FFC0
    }
}

/// `frmSNESInject.GetSNESCartInfo`.
pub fn cart_info(d: &[u8]) -> SnesCartInfo {
    let mut c = SnesCartInfo::default();
    let n = find_header(d);
    let b = at(d, n + 21);
    let b2 = at(d, n + 22);
    let b3 = at(d, n + 23);
    let b4 = at(d, n + 26);
    let region = at(d, n + 25) & 0x7F;
    c.pal = region > 1 && region < 13;
    // Igual que NSUI: sin «return» temprano, así que BS-X y Sufami Turbo se
    // sobrescriben con el tipo de mapa de abajo.
    if (at(d, n + 19) == 0 || at(d, n + 19) == 0xFF) && at(d, n + 20) == 0 {
        let t = at(d, n + 21);
        if matches!(t, 0x00 | 0x80 | 0x84 | 0x9C | 0xBC | 0xFC) && (at(d, n + 26) == 0x33 || at(d, n + 26) == 0xFF) {
            c.map_type = MapType::BsxRom;
            c.pal = false;
        }
    }
    if d.len() >= 14 && &d[..14] == b"BANDAI SFC-ADX" {
        c.map_type = MapType::StRom;
        c.pal = false;
    }
    if n >= 14 && at(d, n - 14) == 0x5A && at(d, n - 11) == 0x4A {
        let b7 = at(d, n - 13);
        if (b7.is_ascii_uppercase() || b7.is_ascii_digit()) && (b4 == 0x33 || (at(d, n - 10) == 0 && at(d, n - 4) == 0)) {
            c.has_bsx_slot = true;
        }
    }
    if c.has_bsx_slot {
        if d.len() >= n + 21 && &d[n..n + 21] == b"Satellaview BS-X     " {
            c.map_type = MapType::BsxRom;
        } else {
            c.map_type = if n == 0x7FC0 { MapType::BscLoRom } else { MapType::BscHiRom };
        }
        c.pal = false;
    } else {
        c.map_type = if n == 0x7FC0 && d.len() >= 0x401000 {
            MapType::ExLoRom
        } else if n == 0x7FC0 && b == 0x32 {
            MapType::ExLoRom
        } else {
            match n {
                0x7FC0 => MapType::LoRom,
                0xFFC0 => MapType::HiRom,
                _ => MapType::ExHiRom,
            }
        };
    }
    if b == 0x20 && matches!(b2, 0x13 | 0x14 | 0x15 | 0x1A) {
        c.has_superfx = true;
        c.map_type = MapType::SuperFxRom;
    }
    if b == 0x23 && matches!(b2, 0x32 | 0x34 | 0x35) {
        c.has_sa1 = true;
        c.map_type = MapType::Sa1Rom;
    }
    if b == 0x35 && b2 == 0x55 {
        c.has_srtc = true;
    }
    if b == 0x32 && matches!(b2, 0x43 | 0x45) {
        c.has_sdd1 = true;
    }
    if b == 0x3A && matches!(b2, 0xF5 | 0xF9) {
        c.has_spc7110 = true;
        c.has_spc7110rtc = b2 == 0xF9;
        c.map_type = MapType::Spc7110Rom;
    }
    if b == 0x20 && b2 == 0xF3 {
        c.has_cx4 = true;
    }
    if (b == 0x20 || b == 0x21) && b2 == 0x03 {
        c.has_dsp1 = true;
    }
    if b == 0x30 && b2 == 0x05 && b4 != 0xB2 {
        c.has_dsp1 = true;
    }
    if b == 0x31 && matches!(b2, 0x03 | 0x05) {
        c.has_dsp1 = true;
    }
    if b == 0x20 && b2 == 0x05 {
        c.has_dsp2 = true;
    }
    if b == 0x30 && b2 == 0x05 && b4 == 0xB2 {
        c.has_dsp3 = true;
    }
    if b == 0x30 && b2 == 0x03 {
        c.has_dsp4 = true;
    }
    if b == 0x30 && b2 == 0x25 {
        c.has_obc1 = true;
    }
    if b == 0x30 && b2 == 0xF6 && b3 >= 10 {
        c.has_st010 = true;
    }
    if b == 0x30 && b2 == 0xF6 && b3 < 10 {
        c.has_st011 = true;
    }
    if b == 0x30 && b2 == 0xF5 {
        c.has_st018 = true;
    }
    c.rom_size = (d.len() >> 16) as u8;
    c
}

/// Base de VC que corresponde a la ROM (normal, Cx4 o S-DD1).
pub fn vc_base_name(rom: &[u8]) -> &'static str {
    let c = cart_info(rom);
    if c.has_cx4 {
        "base_cia_snes_vc_cx4"
    } else if c.has_sdd1 {
        "base_cia_snes_vc_sdd1"
    } else {
        "base_cia_snes_vc"
    }
}

fn le(v: usize) -> [u8; 4] {
    (v as u32).to_le_bytes()
}

/// `frmSNESInject.GetVirtualConsoleSNESHeader` + armado de `data.bin`.
pub fn vc_data_bin(rom: &[u8], volume: u8, assets: &Assets) -> Result<Vec<u8>> {
    let c = cart_info(rom);
    let incompatible = || Error::Invalid("Esta ROM usa un chip que la Virtual Console de SNES no soporta (SA-1, Super FX, DSP-2/3/4, etc.). Usa Snes9x o un forwarder de RetroArch.".into());
    if c.has_dsp2 || c.has_dsp3 || c.has_dsp4 || c.has_obc1 || c.has_sa1 || c.has_spc7110 || c.has_spc7110rtc || c.has_srtc || c.has_st010 || c.has_st011 || c.has_st018 || c.has_superfx {
        return Err(incompatible());
    }
    let mut h;
    if c.has_cx4 {
        h = assets.get("data_bin_header_snes_cx4")?.to_vec();
        let n = h.len() + rom.len();
        replace_at(&mut h, &le(n + 16), 4);
        for o in [20, 24, 32] {
            replace_at(&mut h, &le(n), o);
        }
    } else if c.has_sdd1 {
        h = assets.get("data_bin_header_snes_sdd1")?.to_vec();
        let footer = assets.get("data_bin_footer_snes_sdd1")?.len();
        let hl = h.len();
        replace_at(&mut h, &le(hl + rom.len() + footer), 4);
        replace_at(&mut h, &le(hl + rom.len()), 20);
        replace_at(&mut h, &le(hl + rom.len() + 1830368), 24);
        replace_at(&mut h, &le(hl + rom.len() + 1830944), 32);
    } else {
        h = assets.get("data_bin_header_snes")?.to_vec();
        let n = h.len() + rom.len();
        for o in [4, 20, 24, 32] {
            replace_at(&mut h, &le(n), o);
        }
    }
    if c.has_dsp1 {
        h[61] = 186;
    }
    h[64] = volume;
    h[65] = match c.map_type {
        MapType::LoRom | MapType::ExLoRom => 20,
        MapType::HiRom | MapType::ExHiRom => 21,
        _ => return Err(incompatible()),
    };
    h[51] = c.rom_size;
    let mut out = h.clone();
    out.extend_from_slice(rom);
    if c.has_cx4 {
        let mut tail = [0u8; 16];
        tail[..4].copy_from_slice(&h[4..8]);
        out.extend_from_slice(&tail);
    } else if c.has_sdd1 {
        out.extend_from_slice(assets.get("data_bin_footer_snes_sdd1")?);
    }
    Ok(out)
}

pub fn apply_vc(base: &mut BaseCia, rom: &[u8], o: &VcOptions, assets: &Assets) -> Result<()> {
    base.set_romfs_file("data.bin", vc_data_bin(rom, o.snes_volume, assets)?);
    Ok(())
}

pub const PIXEL_PERFECT: (u32, u32) = (256, 224);
pub const RECOMMENDED_SNES9X: (u32, u32) = (292, 224);

fn snes9x_button(v: &str) -> u32 {
    match v {
        "input_player1_a_" => 128,
        "input_player1_b_" => 32768,
        "input_player1_x_" => 64,
        "input_player1_y_" => 16384,
        "input_player1_l_" => 32,
        "input_player1_r_" => 16,
        "input_player1_select_" => 8192,
        "input_player1_start_" => 4096,
        _ => 0,
    }
}

/// `snes9x_3ds.cfg` y `rom.cfg` del forwarder de Snes9x.
pub fn snes9x_cfgs(tpl_3ds: &str, tpl_rom: &str, core_options: &[(String, String)], mapping: &Mapping, auto_save: bool, screen: (u32, u32)) -> (String, String) {
    let (mut a, mut r) = (tpl_3ds.to_string(), tpl_rom.to_string());
    let mut s = screen;
    if s != PIXEL_PERFECT && s != RECOMMENDED_SNES9X && s != (400, 240) {
        s = RECOMMENDED_SNES9X;
    }
    let stretch = if s == PIXEL_PERFECT {
        0
    } else if s == RECOMMENDED_SNES9X {
        6
    } else {
        2
    };
    a = a.replace("ScreenStretch=X", &format!("ScreenStretch={stretch}"));
    a = a.replace("Font=X", &format!("Font={}", option_index(core_options, "snes9x_font", FONT_TABLE, 0)));
    a = a.replace("AutoSavestate=X", &format!("AutoSavestate={}", auto_save as u8));
    r = r.replace("Frameskips=X", &format!("Frameskips={}", option_index(core_options, "snes9x_frameskips", FRAMESKIP_TABLE, 1)));
    r = r.replace(
        "Framerate=X",
        &format!(
            "Framerate={}",
            option_index(core_options, "snes9x_framerate", &[("Default based on ROM region", 0), ("50 FPS", 1), ("60 FPS", 2), ("Match 3DS refresh rate", 3)], 0)
        ),
    );
    let vol = option_index(core_options, "snes9x_vol", VOLUME_TABLE, 4);
    a = a.replace("Vol=X", &format!("Vol={vol}"));
    r = r.replace("Vol=X", &format!("Vol={vol}"));
    r = r.replace(
        "PalFix=X",
        &format!(
            "PalFix={}",
            option_index(
                core_options,
                "snes9x_palFix",
                &[("Enabled - Best (not 100% accurate); slower", 1), ("Disabled Style 1 - Faster than \"Enabled\"", 2), ("Disabled Style 2 - Faster than \"Enabled\"", 3)],
                3
            )
        ),
    );
    r = r.replace(
        "SRAMInterval=X",
        &format!("SRAMInterval={}", option_index(core_options, "snes9x_sram_interval", &[("1 second", 1), ("10 seconds", 2), ("60 seconds", 3), ("Never", 4)], 3)),
    );
    r = r.replace("ForceSRAMWrite=X", &format!("ForceSRAMWrite={}", option_index(core_options, "snes9x_force_sram_write", &[("Disabled", 0), ("Enabled", 1)], 1)));
    let m = mapping.for_snes9x();
    for (key, field) in [("A", "a"), ("B", "b"), ("X", "x"), ("Y", "y"), ("L", "l"), ("R", "r"), ("ZL", "zl"), ("ZR", "zr"), ("SELECT", "select"), ("START", "start")] {
        let v = snes9x_button(m.get(field).unwrap_or("nul"));
        let pat = format!("ButtonMap{key}_0=X");
        a = a.replace(&pat, &format!("ButtonMap{key}_0={v}"));
        r = r.replace(&pat, &format!("ButtonMap{key}_0={v}"));
    }
    for f in ["ButtonMappingDisableFramelimitHold_0", "ButtonMappingOpenEmulatorMenu_0"] {
        let v = function_mask(&m, f);
        a = a.replace(&format!("{f}=X"), &format!("{f}={v}"));
        r = r.replace(&format!("{f}=X"), &format!("{f}={v}"));
    }
    (a.replace("\r\n", "\n"), r.replace("\r\n", "\n"))
}

#[allow(clippy::too_many_arguments)]
pub fn apply_snes9x(
    base: &mut BaseCia,
    rom: &[u8],
    ext: &str,
    internal_name: &str,
    core_options: &[(String, String)],
    mapping: &Mapping,
    auto_save: bool,
    screen: (u32, u32),
    o: &VcOptions,
    assets: &Assets,
) -> Result<()> {
    base.set_romfs_file(&format!("rom.{ext}"), rom.to_vec());
    let (a, r) = snes9x_cfgs(assets.text("template_snes9x_3ds_cfg")?, assets.text("template_snes9x_3ds_rom_cfg")?, core_options, mapping, auto_save, screen);
    base.set_romfs_file("snes9x_3ds.cfg", a.into_bytes());
    base.set_romfs_file("rom.cfg", r.into_bytes());
    if let Some(b) = o.border_image(assets)? {
        base.set_romfs_file("snes9x_3ds_border.png", png_bytes(&b)?);
    }
    base.set_romfs_file("internal_name.txt", internal_name.as_bytes().to_vec());
    base.set_romfs_file("rom_path.txt", format!("romfs:/rom.{ext}").into_bytes());
    Ok(())
}
