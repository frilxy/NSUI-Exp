//! Virtual Console y emuladores homebrew (VirtuaNES, Snes9x): lo que NSUI hacía
//! dentro de `ExportCIA` de cada consola para los métodos que no son RetroArch.
pub mod dlp;
pub(crate) mod menu_zh;
pub mod fds;
pub mod gb;
pub mod gg;
pub mod pce;
pub mod nes;
pub mod snes;

use crate::{
    assets::Assets,
    gfx::{asset_image, color_blend, composite_over, resize},
    Result,
};
use image::RgbaImage;

/// Color de 8 bits por canal.
pub type Rgb = [u8; 3];

/// `Palette.From5BitColor` de NSUI.
pub const fn from5(v: u8) -> u8 {
    // Math.Round(v * 255 / 31) (redondeo bancario; ningún caso cae en .5).
    ((v as u32 * 255 * 2 + 31) / 62) as u8
}

/// `Palette.To5BitColor` de NSUI.
pub const fn to5(v: u8) -> u8 {
    v >> 3
}

const fn c5(r: u8, g: u8, b: u8) -> Rgb {
    [from5(r), from5(g), from5(b)]
}

/// Paleta de Game Boy (color de la pantalla + 4 tonos).
#[derive(Clone, Copy, Debug, PartialEq)]
pub struct Palette {
    pub lcd: Rgb,
    pub colors: [Rgb; 4],
}

impl Palette {
    /// Paleta «gris» (DMG_COLOR_GRAY) por defecto de NSUI.
    pub const DEFAULT_GB: Palette = Palette { lcd: c5(25, 25, 21), colors: [c5(25, 25, 21), c5(20, 20, 17), c5(13, 13, 10), c5(5, 5, 3)] };
    /// Paleta «verde» (DMG_COLOR) por defecto de NSUI.
    pub const ALTERNATIVE_GB: Palette = Palette { lcd: c5(20, 27, 7), colors: [c5(23, 31, 4), c5(19, 29, 5), c5(11, 17, 8), c5(9, 9, 9)] };
    pub const BG_GB: [Rgb; 4] = [[248, 248, 248], [225, 128, 150], [127, 56, 72], [0, 0, 0]];
    pub const OBJ0_GB: [Rgb; 4] = [[248, 248, 248], [31, 186, 31], [55, 96, 25], [9, 54, 9]];
    pub const OBJ1_GB: [Rgb; 4] = [[248, 248, 248], [113, 182, 208], [15, 62, 170], [0, 0, 0]];
}

/// `Palette.GetHexPalette`: 4 colores BGR555 en little endian.
pub fn hex_palette(colors: &[Rgb; 4]) -> [u8; 8] {
    let mut out = [0u8; 8];
    for (i, c) in colors.iter().enumerate() {
        let v = (to5(c[2]) as u16) << 10 | (to5(c[1]) as u16) << 5 | to5(c[0]) as u16;
        out[i * 2..i * 2 + 2].copy_from_slice(&v.to_le_bytes());
    }
    out
}

/// Cómo se colorea un juego de Game Boy clásico en la VC.
#[derive(Clone, Copy, Debug, PartialEq, Eq, Default)]
pub enum Colorization {
    /// Paletas «gris» y «verde» de la VC (se cambian con L+R en la consola).
    #[default]
    Old,
    /// Arranque de Game Boy Color con 3 paletas (fondo, objetos 0 y 1).
    Bootstrap1,
    /// Arranque de Game Boy Color con 2 paletas (fondo y objetos).
    Bootstrap2,
}

/// Borde de la pantalla superior (VC de GB/GBC, VirtuaNES y Snes9x).
#[derive(Clone, Debug, Default)]
pub enum Border {
    #[default]
    None,
    /// Uno de los bordes de NSUI (`border_gb`, `border_poke_red`...).
    Asset(String),
    /// Borde de GBC con el color de `VcOptions::gbc_border_color`.
    GbcColor,
    /// Imagen propia de 400×240.
    Image(RgbaImage),
}

/// Opciones de contenido de NSUI que no son de RetroArch.
#[derive(Clone, Debug)]
pub struct VcOptions {
    pub dark_filter: bool,
    pub sound_multisample: u8,
    pub border: Border,
    pub show_power_led: bool,
    pub gbc_border_color: Rgb,
    pub colorization: Colorization,
    pub default_palette: Palette,
    pub alternative_palette: Palette,
    pub bg_palette: [Rgb; 4],
    pub obj0_palette: [Rgb; 4],
    pub obj1_palette: [Rgb; 4],
    /// Parche de la VC (`rom.bin.patch`).
    pub vc_patch: Option<Vec<u8>>,
    /// Volumen de la VC de SNES (0–255; NSUI usa 100).
    pub snes_volume: u8,
    /// Descarga Simple en la VC de NES/FDS (juego por red local).
    pub download_play: bool,
    pub menu_zh: bool,
}

pub const GBC_DEFAULT_BORDER_COLOR: Rgb = [75, 21, 101];

impl Default for VcOptions {
    fn default() -> Self {
        Self {
            dark_filter: false,
            sound_multisample: 0,
            border: Border::None,
            show_power_led: true,
            gbc_border_color: GBC_DEFAULT_BORDER_COLOR,
            colorization: Colorization::Old,
            default_palette: Palette::DEFAULT_GB,
            alternative_palette: Palette::ALTERNATIVE_GB,
            bg_palette: Palette::BG_GB,
            obj0_palette: Palette::OBJ0_GB,
            obj1_palette: Palette::OBJ1_GB,
            vc_patch: None,
            snes_volume: 100,
            download_play: false,
            menu_zh: false,
        }
    }
}

/// Bordes de NSUI que ofrece cada consola (nombre del recurso, nombre visible).
pub fn border_choices(platform: crate::platform::Platform, method: &str) -> &'static [(&'static str, &'static str)] {
    use crate::platform::Platform::*;
    match (platform, method) {
        (Gb, "vc" | "vc_linking" | "vc_alternative") => &[
            ("border_gb", "Game Boy"),
            ("border_poke_red", "Pokémon Rojo"),
            ("border_poke_blue", "Pokémon Azul"),
            ("border_kirby", "Kirby"),
        ],
        (Gbc, "vc" | "vc_linking" | "vc_alternative") => &[
            ("border_gbc", "Game Boy Color"),
            ("border_transparent_gbc", "Game Boy Color (transparente)"),
            ("gbc_color", "Game Boy Color (color propio)"),
            ("border_poke_gold", "Pokémon Oro"),
            ("border_poke_silver", "Pokémon Plata"),
            ("border_poke_tcg", "Pokémon Trading Card Game"),
        ],
        (Nes | Fds, "virtuanes") => &[
            ("border_nes_mario", "Mario"),
            ("border_nes_metroid", "Metroid"),
            ("border_nes_zelda", "Zelda"),
            ("border_nes_mario_blocks", "Bloques de Mario"),
            ("border_nes_mario_bricks", "Ladrillos de Mario"),
        ],
        (Snes, "snes9x_3ds") => &[
            ("border_snes_gray", "SNES gris"),
            ("border_snes_sfc_flat", "Super Famicom"),
            ("border_snes_old_tv", "Televisión antigua"),
        ],
        _ => &[],
    }
}

/// Borde por defecto de NSUI para el método.
pub fn default_border(platform: crate::platform::Platform, method: &str) -> Border {
    use crate::platform::Platform::*;
    match (platform, method) {
        (Gb, "vc" | "vc_linking" | "vc_alternative") => Border::Asset("border_gb".into()),
        (Gbc, "vc" | "vc_linking" | "vc_alternative") => Border::Asset("border_gbc".into()),
        _ => Border::None,
    }
}

impl VcOptions {
    /// Imagen del borde (400×240) o `None` si no lleva.
    pub fn border_image(&self, assets: &Assets) -> Result<Option<RgbaImage>> {
        Ok(match &self.border {
            Border::None => None,
            Border::Asset(n) if n == "gbc_color" => Some(gbc_colored_border(assets, self.gbc_border_color)?),
            Border::Asset(n) => Some(asset_image(assets, n)?),
            Border::GbcColor => Some(gbc_colored_border(assets, self.gbc_border_color)?),
            Border::Image(i) => Some(if i.dimensions() == (400, 240) { i.clone() } else { resize(i, 400, 240, false) }),
        })
    }
}

/// `frmGBCContentOptionsEditor.CreateColorizedBorder`.
pub fn gbc_colored_border(assets: &Assets, color: Rgb) -> Result<RgbaImage> {
    if color == GBC_DEFAULT_BORDER_COLOR {
        return asset_image(assets, "border_gbc");
    }
    let mut out = color_blend(&asset_image(assets, "border_color_gbc_mask")?, [color[0], color[1], color[2], 255]);
    composite_over(&mut out, &asset_image(assets, "border_color_gbc")?, 0, 0);
    Ok(out)
}

/// `Utils.ReplaceByOffset`: copia `src` en `dst[at..]`, creciendo si hace falta.
pub fn replace_at(dst: &mut Vec<u8>, src: &[u8], at: usize) {
    if dst.len() < at + src.len() {
        dst.resize(at + src.len(), 0);
    }
    dst[at..at + src.len()].copy_from_slice(src);
}

/// Pantalla inferior de los forwarders (`bottom.bin`): 320×240, canales
/// invertidos y girada 90° (como `magick -separate -reverse -combine -rotate 90`).
pub fn bottom_bin(img: &RgbaImage) -> Vec<u8> {
    let img = if img.dimensions() == (320, 240) { img.clone() } else { resize(img, 320, 240, true) };
    let (w, h) = (320u32, 240u32);
    let mut out = Vec::with_capacity((w * h * 3) as usize);
    // Girada en sentido horario: ancho nuevo = 240, alto nuevo = 320.
    for ny in 0..w {
        for nx in 0..h {
            let p = img.get_pixel(ny, h - 1 - nx).0;
            // Sin transparencia (GDI dibuja sobre un mapa de 24 bits en negro).
            let a = p[3] as u32;
            let c = |v: u8| ((v as u32 * a + 127) / 255) as u8;
            out.extend_from_slice(&[c(p[2]), c(p[1]), c(p[0])]);
        }
    }
    out
}

/// Texto de 3DS con la mayoría de botones (`Mapping3DS.ButtonTo3DSBitmask`).
pub fn button_bitmask(button: &str) -> u32 {
    match button {
        "a" => 1,
        "b" => 2,
        "x" => 1024,
        "y" => 2048,
        "l" => 512,
        "r" => 256,
        "zl" => 16384,
        "zr" => 32768,
        _ => 0,
    }
}

/// Primer botón (en el orden de NSUI) asignado a `function`, como máscara de 3DS.
pub fn function_mask(m: &crate::retroarch::Mapping, function: &str) -> u32 {
    for (name, v) in m.named() {
        if v == function {
            return button_bitmask(name);
        }
    }
    0
}

/// Índice de una opción (para las plantillas de VirtuaNES y Snes9x).
pub fn option_index(options: &[(String, String)], key: &str, table: &[(&str, u32)], default: u32) -> u32 {
    let v = options.iter().find(|(k, _)| k == key).map(|(_, v)| v.as_str()).unwrap_or("");
    table.iter().find(|(n, _)| *n == v).map(|(_, i)| *i).unwrap_or(default)
}

pub const VOLUME_TABLE: &[(&str, u32)] = &[
    ("100% Default volume", 0),
    ("125%", 1),
    ("150%", 2),
    ("175%", 3),
    ("200%", 4),
    ("225%", 5),
    ("250%", 6),
    ("275%", 7),
    ("300%", 8),
];
pub const FONT_TABLE: &[(&str, u32)] = &[("Tempesta", 0), ("Ronda", 1), ("Arial", 2)];
pub const FRAMESKIP_TABLE: &[(&str, u32)] = &[
    ("disable", 0),
    ("max 1 consecutive skipped frame", 1),
    ("max 2 consecutive skipped frames", 2),
    ("max 3 consecutive skipped frames", 3),
    ("max 4 consecutive skipped frames", 4),
];

/// Borde como PNG (VirtuaNES y Snes9x lo leen del RomFS).
pub fn png_bytes(img: &RgbaImage) -> Result<Vec<u8>> {
    let mut out = std::io::Cursor::new(Vec::new());
    img.write_to(&mut out, image::ImageFormat::Png).map_err(|e| crate::Error::Invalid(format!("no se pudo guardar el borde: {e}")))?;
    Ok(out.into_inner())
}
