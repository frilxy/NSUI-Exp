//! VC de NES/Famicom Disk System y el forwarder de VirtuaNES (`frmNESInject`, `frmFDSInject`).
use super::{function_mask, option_index, png_bytes, replace_at, VcOptions, FONT_TABLE, FRAMESKIP_TABLE, VOLUME_TABLE};
use crate::{
    assets::Assets,
    base::BaseCia,
    db::XmlDb,
    retroarch::{Mapping, Overscan},
    Error, Result,
};

/// `cart_info_nes` de NSUI.
#[derive(Clone, Copy, Debug, Default)]
pub struct NesCartInfo {
    pub mapper: i32,
    pub prg: u8,
    pub chr: u8,
    pub wram: u8,
    pub mirror: u8,
    pub vram: u8,
}

/// `frmNESInject.GetNESCartInfo` (con las bases MAME y NesCartDB para WRAM/VRAM).
pub fn cart_info(data: &[u8], db_mame: Option<&XmlDb>, db_cart: Option<&XmlDb>) -> NesCartInfo {
    let mut c = NesCartInfo::default();
    let b = ((data[6] & 0xF0) >> 4).wrapping_add(data[8] & 0xF0);
    c.mapper = match b {
        0 => 0,
        1 => 1,
        2 => 6,
        3 => 7,
        4 => 3,
        5 => 5,
        7 => 9,
        9 => 2,
        10 => 4,
        71 => 6,
        _ => -1,
    };
    c.prg = data[4] << 1;
    c.chr = data[5];
    c.mirror = if data[6] & 8 == 8 {
        0
    } else if data[6] & 1 == 0 {
        1
    } else {
        2
    };
    let body = &data[16.min(data.len())..];
    let crc = format!("{:08x}", crc32fast::hash(body));
    let sha1 = {
        use sha1::{Digest, Sha1};
        let mut h = Sha1::new();
        h.update(body);
        h.finalize().iter().map(|b| format!("{b:02x}")).collect::<String>()
    };
    let find = |db: Option<&XmlDb>, pre: &str, key: &str| db.and_then(|d| d.find(pre, key, "\"")).filter(|s| !s.is_empty());
    let raw = find(db_mame, "crc=\"", &crc)
        .or_else(|| find(db_cart, "crc=\"", &crc.to_uppercase()))
        .or_else(|| find(db_mame, "sha1=\"", &sha1))
        .or_else(|| find(db_cart, "sha1=\"", &sha1.to_uppercase()));
    if let Some(r) = raw {
        c.vram = (r.contains("vram") || r.contains("VRAM")) as u8;
        c.wram = (r.contains("wram") || r.contains("WRAM")) as u8;
    }
    c
}

/// `frmNESInject.GetVirtualConsoleNESHeader`: cabecera `TNES` de 10 bytes.
pub fn vc_header(data: &[u8], db_mame: Option<&XmlDb>, db_cart: Option<&XmlDb>) -> Option<[u8; 10]> {
    if data.len() < 16 {
        return None;
    }
    if &data[..4] == b"NES\x1a" {
        let c = cart_info(data, db_mame, db_cart);
        if c.mapper < 0 {
            return None;
        }
        return Some([b'T', b'N', b'E', b'S', c.mapper as u8, c.prg, c.chr, c.wram, c.mirror, c.vram]);
    }
    if &data[..4] == b"TNES" {
        let mut h = [0u8; 10];
        h.copy_from_slice(&data[..10]);
        return Some(h);
    }
    None
}

/// `config.ini` de la VC de NES/FDS.
pub fn config_ini(template: &str, dark_filter: bool, ov: &Overscan, width: u32, height: u32) -> String {
    let (up, down, left, right) = if ov.enable { (ov.clip_up, ov.clip_down, ov.clip_left, ov.clip_right) } else { (1, 1, 0, 0) };
    template
        .replace("Width = XXX", &format!("Width = {width}"))
        .replace("Height = XXX", &format!("Height = {height}"))
        .replace("DarkEnable0 = X", &format!("DarkEnable0 = {}", if dark_filter { "1" } else { "0" }))
        .replace("ClipUp = X", &format!("ClipUp = {up}"))
        .replace("ClipDown = X", &format!("ClipDown = {down}"))
        .replace("ClipLeft = X", &format!("ClipLeft = {left}"))
        .replace("ClipRight = X", &format!("ClipRight = {right}"))
}

/// Ancho del marco en `VCM/HVCVCM/ctrl_change/layout.arc`.
pub fn patch_ctrl_layout(base: &mut BaseCia, width: u32) -> Result<()> {
    let path = "VCM/HVCVCM/ctrl_change/layout.arc";
    let mut arc = base.need_romfs_file(path)?;
    let v = ((width as f32 + 58.0) / 2.0).max(172.0);
    replace_at(&mut arc, &v.to_le_bytes(), 16372);
    base.set_romfs_file(path, arc);
    Ok(())
}

/// Cambia las texturas del banner a `.bclim` en `code.bin` (banner de Famicom/FDS en la VC).
pub fn patch_code_bclim(base: &mut BaseCia, download_play: bool) -> Result<()> {
    let mut code = base.exefs_section(".code").ok_or_else(|| Error::Invalid("la base no tiene code.bin".into()))?.to_vec();
    let rep = [46u8, 98, 99, 108, 105, 109, 0, 0, 0, 0];
    let offs: [usize; 4] = if download_play { [57870, 57909, 57934, 57973] } else { [57882, 57921, 57946, 57985] };
    for o in offs {
        replace_at(&mut code, &rep, o);
    }
    base.set_exefs(".code", code)
}

/// VC de NES: `rom/rom.bin` con la cabecera `TNES`, `config.ini` y el marco.
pub fn apply_vc(
    base: &mut BaseCia,
    method: &str,
    rom: &[u8],
    o: &VcOptions,
    ov: &Overscan,
    screen: (u32, u32),
    assets: &Assets,
    dbs: (Option<&XmlDb>, Option<&XmlDb>),
) -> Result<()> {
    let header = vc_header(rom, dbs.0, dbs.1).ok_or_else(|| {
        Error::Invalid("Esta ROM no es compatible con la Virtual Console de NES (mapper no soportado). Usa VirtuaNES o un forwarder de RetroArch.".into())
    })?;
    let mut rom = rom.to_vec();
    replace_at(&mut rom, &header, 0);
    base.set_romfs_file("rom/rom.bin", rom);
    if let Some(p) = &o.vc_patch {
        base.set_romfs_file("rom.bin.patch", p.clone());
    }
    let alt = method == "vc_alternative";
    let tpl = assets.text(if alt { "config_ini_nes_vc_old" } else { "config_ini_nes_vc_new" })?;
    base.set_romfs_file("config.ini", config_ini(tpl, o.dark_filter, ov, screen.0, screen.1).into_bytes());
    if !alt {
        patch_ctrl_layout(base, screen.0)?;
    }
    Ok(())
}

pub const PIXEL_PERFECT: (u32, u32) = (256, 240);
pub const RECOMMENDED: (u32, u32) = (284, 240);

/// `ScreenStretch` de VirtuaNES según resolución y recorte.
fn screen_stretch(screen: (u32, u32), ov: &Overscan) -> (u32, (u32, u32)) {
    let mut s = screen;
    if s != PIXEL_PERFECT && s != RECOMMENDED && s != (400, 240) {
        s = RECOMMENDED;
    }
    let stretchable = s != PIXEL_PERFECT && (s == RECOMMENDED || s == (400, 240));
    let (h, v) = (ov.horizontal, ov.vertical);
    let n = if s == PIXEL_PERFECT {
        if ov.enable {
            if h && v {
                3
            } else if h {
                2
            } else if v {
                1
            } else {
                0
            }
        } else {
            0
        }
    } else {
        let base = if s == RECOMMENDED { 4 } else { 11 };
        if !ov.enable {
            base
        } else if stretchable && ov.stretch_to_fill {
            if h && v {
                base + 6
            } else if h {
                base + 4
            } else if !v {
                base
            } else {
                base + 2
            }
        } else if h && v {
            base + 5
        } else if h {
            base + 3
        } else if !v {
            base
        } else {
            base + 1
        }
    };
    (n, s)
}

fn virtuanes_button(v: &str) -> u32 {
    match v {
        "input_player1_a_" => 1,
        "input_player1_b_" => 2,
        "input_player1_select_" => 4,
        "input_player1_start_" => 8,
        _ => 0,
    }
}

/// `virtuanes_3ds.cfg` y `rom.cfg` del forwarder de VirtuaNES.
pub fn virtuanes_cfgs(
    tpl_3ds: &str,
    tpl_rom: &str,
    core_options: &[(String, String)],
    mapping: &Mapping,
    auto_save: bool,
    screen: (u32, u32),
    ov: &Overscan,
) -> (String, String) {
    let (mut a, mut r) = (tpl_3ds.to_string(), tpl_rom.to_string());
    let (stretch, _) = screen_stretch(screen, ov);
    a = a.replace("ScreenStretch=X", &format!("ScreenStretch={stretch}"));
    a = a.replace("Font=X", &format!("Font={}", option_index(core_options, "virtuanes_font", FONT_TABLE, 0)));
    let vol = option_index(core_options, "virtuanes_vol", VOLUME_TABLE, 4);
    a = a.replace("Vol=X", &format!("Vol={vol}"));
    r = r.replace("Vol=X", &format!("Vol={vol}"));
    a = a.replace("AutoSavestate=X", &format!("AutoSavestate={}", auto_save as u8));
    let m = mapping.for_virtuanes();
    for (key, field) in [("A", "a"), ("B", "b"), ("X", "x"), ("Y", "y"), ("L", "l"), ("R", "r"), ("ZL", "zl"), ("ZR", "zr"), ("SELECT", "select"), ("START", "start")] {
        let v = virtuanes_button(m.get(field).unwrap_or("nul"));
        let pat = format!("ButtonMap{key}_0=X");
        a = a.replace(&pat, &format!("ButtonMap{key}_0={v}"));
        r = r.replace(&pat, &format!("ButtonMap{key}_0={v}"));
    }
    for f in ["ButtonMappingDisableFramelimitHold", "ButtonMappingOpenEmulatorMenu"] {
        let v = function_mask(&m, f);
        a = a.replace(&format!("{f}_0=X"), &format!("{f}_0={v}"));
        r = r.replace(&format!("{f}=X"), &format!("{f}={v}"));
    }
    for f in ["ButtonMappingInsertCoin1", "ButtonMappingInsertCoin2"] {
        let v = function_mask(&m, f);
        a = a.replace(&format!("{f}=X"), &format!("{f}={v}"));
        r = r.replace(&format!("{f}=X"), &format!("{f}={v}"));
    }
    r = r.replace("Frameskips=X", &format!("Frameskips={}", option_index(core_options, "virtuanes_frameskips", FRAMESKIP_TABLE, 1)));
    r = r.replace(
        "Framerate=X",
        &format!("Framerate={}", option_index(core_options, "virtuanes_framerate", &[("Default based on ROM", 0), ("50 FPS", 1), ("60 FPS", 2)], 0)),
    );
    r = r.replace("AllSprites=X", &format!("AllSprites={}", option_index(core_options, "virtuanes_allSprites", &[("Hardware Accurate", 0), ("Better Visuals", 1)], 0)));
    (a.replace("\r\n", "\n"), r.replace("\r\n", "\n"))
}

/// Forwarder de VirtuaNES (NES y FDS).
#[allow(clippy::too_many_arguments)]
pub fn apply_virtuanes(
    base: &mut BaseCia,
    rom: &[u8],
    ext: &str,
    internal_name: &str,
    core_options: &[(String, String)],
    mapping: &Mapping,
    auto_save: bool,
    screen: (u32, u32),
    ov: &Overscan,
    o: &VcOptions,
    assets: &Assets,
) -> Result<()> {
    base.set_romfs_file(&format!("rom.{ext}"), rom.to_vec());
    let (a, r) = virtuanes_cfgs(assets.text("template_virtuanes_3ds_cfg")?, assets.text("template_virtuanes_rom_cfg")?, core_options, mapping, auto_save, screen, ov);
    base.set_romfs_file("virtuanes_3ds.cfg", a.into_bytes());
    base.set_romfs_file("rom.cfg", r.into_bytes());
    if let Some(b) = o.border_image(assets)? {
        base.set_romfs_file("border.png", png_bytes(&b)?);
    }
    base.set_romfs_file("internal_name.txt", internal_name.as_bytes().to_vec());
    base.set_romfs_file("rom_path.txt", format!("romfs:/rom.{ext}").into_bytes());
    Ok(())
}
