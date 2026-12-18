//! Virtual Console de Game Boy y Game Boy Color (`frmGBInject` / `frmGBCInject`).
use super::{hex_palette, replace_at, to5, Colorization, Palette, VcOptions};
use crate::{
    assets::Assets,
    base::BaseCia,
    gfx::{asset_image, blit, composite_over, solid},
    platform::Platform,
    Result,
};
use image::RgbaImage;
use nsui_formats::texture::{encode_rgb8, encode_rgba8};

/// `frmGBInject.GetBootstrapedROM`.
pub fn bootstrapped_rom(rom: &[u8], o: &VcOptions, assets: &Assets) -> Result<Vec<u8>> {
    let mut out = rom.to_vec();
    let name = match o.colorization {
        Colorization::Old => return Ok(out),
        Colorization::Bootstrap1 => "bootstrap1_gb",
        Colorization::Bootstrap2 => "bootstrap2_gb",
    };
    let mut boot = assets.get(name)?.to_vec();
    replace_at(&mut boot, &hex_palette(&o.bg_palette), 41);
    replace_at(&mut boot, &hex_palette(&o.obj0_palette), 49);
    if o.colorization == Colorization::Bootstrap1 {
        replace_at(&mut boot, &hex_palette(&o.obj1_palette), 57);
    }
    replace_at(&mut out, &boot, 256);
    Ok(out)
}

fn c5(c: [u8; 3]) -> String {
    format!("c{},{},{}", to5(c[0]), to5(c[1]), to5(c[2]))
}

/// `config.ini` de la VC de GB/GBC.
pub fn config_ini(template: &str, o: &VcOptions, width: u32, height: u32, gb_palettes: bool, has_border: bool) -> String {
    let dark = if o.dark_filter { "1" } else { "0" };
    let mut s = template
        .replace("Width = XXX", &format!("Width = {width}"))
        .replace("Height = XXX", &format!("Height = {height}"))
        .replace("DarkEnable0 = X", &format!("DarkEnable0 = {dark}"))
        .replace("DarkEnable1 = X", &format!("DarkEnable1 = {dark}"))
        .replace("DarkEnable2 = X", &format!("DarkEnable2 = {dark}"))
        .replace("SoundMultiSample = X", &format!("SoundMultiSample = {}", o.sound_multisample));
    if !gb_palettes {
        return s;
    }
    if o.colorization == Colorization::Old {
        let lcd = |p: &Palette| if has_border { c5(p.lcd) } else { "c0,0,0".to_string() };
        for (tag, p) in [("YY,YY,YY", &o.alternative_palette), ("XX,XX,XX", &o.default_palette)] {
            for (i, c) in p.colors.iter().enumerate() {
                s = s.replace(&format!("Color{i} = c{tag}"), &format!("Color{i} = {}", c5(*c)));
            }
            s = s.replace(&format!("ColorLCD = c{tag}"), &format!("ColorLCD = {}", lcd(p)));
        }
    } else {
        s = s.replace("ColorLCD = cXX,XX,XX", "ColorLCD = c31,31,31");
    }
    s
}

/// Desplazamientos dentro de `layout.arc` (VC normal/alternativa, cable link).
struct LayoutOffsets {
    default1: usize,
    default2: usize,
    default3: usize,
    alternative: usize,
    texture: usize,
    float1: usize,
    float2: usize,
}

const LAYOUT_NORMAL: LayoutOffsets = LayoutOffsets {
    default1: 1022360,
    default2: 1023000,
    default3: 1023240,
    alternative: 1022440,
    texture: 1249280,
    float1: 1023596,
    float2: 1023724,
};
const LAYOUT_LINKING: LayoutOffsets = LayoutOffsets {
    default1: 1746364,
    default2: 1747004,
    default3: 1747244,
    alternative: 1746444,
    texture: 2023552,
    float1: 1747600,
    float2: 1747728,
};

/// Paletas y textura de fondo dentro de `layout.arc` (solo modo de paletas «Old»).
fn patch_layout(arc: &mut Vec<u8>, o: &VcOptions, border: &RgbaImage, linking: bool, width: u32) {
    let off = if linking { LAYOUT_LINKING } else { LAYOUT_NORMAL };
    for i in 0..6 {
        for (at, p) in [
            (off.default1, &o.default_palette),
            (off.default2, &o.default_palette),
            (off.default3, &o.default_palette),
            (off.alternative, &o.alternative_palette),
        ] {
            replace_at(arc, &p.colors[1], at + i * 4);
        }
    }
    // Recorte de 66×66 del borde sobre negro, repetido hacia abajo en 128×128.
    let crop = image::imageops::crop_imm(border, 333, 167, 66, 66).to_image();
    let mut tex = solid(128, 128, [0, 0, 0, 255]);
    for y in [0i64, 66, 132] {
        composite_over(&mut tex, &crop, 0, y);
    }
    replace_at(arc, &encode_rgb8(tex.as_raw(), 128, 128), off.texture);
    for at in [off.float1, off.float2] {
        replace_at(arc, &[0], at + 4);
        replace_at(arc, &[160], at + 6);
    }
    let v = ((width as f32 + 66.0) / 2.0).max(167.0);
    replace_at(arc, &v.to_le_bytes(), off.float1);
}

/// `face_cgb.ttp`: el borde dibujado en (56, 8) de una textura de 512×256.
fn face_cgb(template: &[u8], border: &RgbaImage, show_power_led: bool) -> Vec<u8> {
    let mut img = RgbaImage::new(512, 256);
    blit(&mut img, border, 56, 8);
    let tex = encode_rgba8(img.as_raw(), 512, 256);
    let mut out = template.to_vec();
    replace_at(&mut out, &tex, 32);
    if !show_power_led {
        for b in &mut out[32 + tex.len()..] {
            *b = 0;
        }
    }
    out
}

/// Llena la base de la VC de GB/GBC con la ROM y sus opciones.
pub fn apply(
    base: &mut BaseCia,
    platform: Platform,
    method: &str,
    rom: &[u8],
    o: &VcOptions,
    screen: (u32, u32),
    assets: &Assets,
) -> Result<()> {
    let gb = platform == Platform::Gb;
    let rom = if gb { bootstrapped_rom(rom, o, assets)? } else { rom.to_vec() };
    base.set_romfs_file("rom/rom.bin", rom);
    if let Some(p) = &o.vc_patch {
        base.set_romfs_file("rom.bin.patch", p.clone());
    }
    let border = o.border_image(assets)?;
    let border_or_none = match &border {
        Some(b) => b.clone(),
        None => asset_image(assets, "border_none")?,
    };
    let cfg = config_ini(assets.text("config_ini_gb_vc")?, o, screen.0, screen.1, gb, border.is_some());
    if gb && o.colorization == Colorization::Old {
        let path = if method == "vc_alternative" { "VCM/CGBVCM/layout.arc" } else { "layout.arc" };
        let mut arc = base.need_romfs_file(path)?;
        patch_layout(&mut arc, o, &border_or_none, method == "vc_linking", screen.0);
        base.set_romfs_file(path, arc);
    }
    base.set_romfs_file("config.ini", cfg.into_bytes());
    let face = face_cgb(assets.get(if gb { "face_cgb_gb" } else { "face_cgb_gbc" })?, &border_or_none, o.show_power_led);
    base.set_romfs_file("face_cgb.ttp", face);
    Ok(())
}
