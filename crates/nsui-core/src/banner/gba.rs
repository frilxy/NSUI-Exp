//! Banner 3D de GBA (cartucho con la imagen del juego), como
//! `frmGBAInject.CreateBannerBinary` con `BANNER_3D_GBA`.
use crate::footer::{render_footer, FooterText};
use crate::gfx::{asset_image, blit, color_blend, composite_over, resize, solid, RgbaImage};
use crate::{Assets, Error, Result};
use nsui_formats::banner_build::build_banner;
use nsui_formats::texture::{encode_etc1, encode_la8, encode_rgba8};

pub const DEFAULT_FRAME_COLOR: [u8; 3] = [128, 80, 186];

const OFF_RGBA128: usize = 22656;
const OFF_MIPS: [(usize, u32); 4] = [(88192, 64), (104576, 32), (108672, 16), (109696, 8)];
pub const OFF_FOOTER_LA8: usize = 109952;
const OFF_FRAME_ETC1: usize = 142720;

#[derive(Clone, Debug)]
pub struct GbaBanner {
    pub inner: Option<RgbaImage>,
    pub fit_by_height: bool,
    /// Desplazamiento en % (-100..100) del eje que sobra.
    pub offset_x: i32,
    pub offset_y: i32,
    pub frame_color: [u8; 3],
    pub footer: FooterText,
    /// Pie ya hecho (256×64) en lugar de generarlo con texto.
    pub footer_image: Option<RgbaImage>,
}

impl Default for GbaBanner {
    fn default() -> Self {
        Self { inner: None, fit_by_height: false, offset_x: 0, offset_y: 0, frame_color: DEFAULT_FRAME_COLOR, footer: FooterText::default(), footer_image: None }
    }
}

/// La textura de 128×128 de la cara del cartucho.
pub fn front_texture(assets: &Assets, b: &GbaBanner) -> Result<RgbaImage> {
    let mut screen = solid(116, 78, [0, 0, 0, 255]);
    let src = b.inner.clone().unwrap_or_else(|| screen.clone());
    let (sw, sh) = (src.width() as i64, src.height() as i64);
    let (w, h) = if b.fit_by_height { (sw * 78 / sh, 78) } else { (116, sh * 116 / sw) };
    let (w, h) = (w + w % 2, h + h % 2);
    let scaled = resize(&src, w.max(1) as u32, h.max(1) as u32, true);
    let ox = b.offset_x as i64 * (116 - w) / 2 / 100;
    let oy = b.offset_y as i64 * (78 - h) / 2 / 100;
    let x = (116 - w) / 2 + if b.fit_by_height { ox } else { 0 };
    let y = (78 - h) / 2 + if b.fit_by_height { 0 } else { oy };
    blit(&mut screen, &scaled, x, y);
    let mut tex = solid(128, 128, [0, 0, 0, 0]);
    blit(&mut tex, &screen, 6, 25);
    let overlay = if b.frame_color == DEFAULT_FRAME_COLOR {
        asset_image(assets, "banner_cgfx_inner_png_gba_original")?
    } else {
        color_blend(&asset_image(assets, "banner_cgfx_inner_png_gba_mask")?, [b.frame_color[0], b.frame_color[1], b.frame_color[2], 255])
    };
    composite_over(&mut tex, &overlay, 0, 0);
    Ok(tex)
}

pub fn frame_texture(assets: &Assets, color: [u8; 3]) -> Result<RgbaImage> {
    if color == DEFAULT_FRAME_COLOR {
        asset_image(assets, "banner_cgfx_frame_color_gba_original")
    } else {
        Ok(color_blend(&asset_image(assets, "banner_cgfx_frame_color_gba_mask")?, [color[0], color[1], color[2], 255]))
    }
}

/// El modelo CGFX (`banner0.bcmdl`) con las texturas puestas.
pub fn build_cgfx(assets: &Assets, b: &GbaBanner, font: Option<&[u8]>) -> Result<Vec<u8>> {
    let mut cgfx = assets.get("banner_cgfx_gba")?.to_vec();
    if cgfx.len() < OFF_FRAME_ETC1 + 8192 {
        return Err(Error::Invalid("banner_cgfx_gba con tamaño inesperado".into()));
    }
    let front = front_texture(assets, b)?;
    cgfx[OFF_RGBA128..OFF_RGBA128 + 65536].copy_from_slice(&encode_rgba8(front.as_raw(), 128, 128));
    for (off, s) in OFF_MIPS {
        let m = resize(&front, s, s, false);
        let n = (s * s * 4) as usize;
        cgfx[off..off + n].copy_from_slice(&encode_rgba8(m.as_raw(), s as usize, s as usize));
    }
    let footer = match &b.footer_image {
        Some(f) if (f.width(), f.height()) == (256, 64) => f.clone(),
        Some(_) => return Err(Error::Invalid("el pie del banner debe medir 256×64".into())),
        None => render_footer(assets, &b.footer, font)?,
    };
    cgfx[OFF_FOOTER_LA8..OFF_FOOTER_LA8 + 32768].copy_from_slice(&encode_la8(footer.as_raw(), 256, 64));
    let frame = frame_texture(assets, b.frame_color)?;
    cgfx[OFF_FRAME_ETC1..OFF_FRAME_ETC1 + 8192].copy_from_slice(&encode_etc1(frame.as_raw(), 128, 128));
    Ok(cgfx)
}

/// `banner` del ExeFS listo (CBMD + CGFX comprimido + sonido).
pub fn build(assets: &Assets, b: &GbaBanner, font: Option<&[u8]>) -> Result<Vec<u8>> {
    let cgfx = build_cgfx(assets, b, font)?;
    Ok(build_banner(assets.get("banner_cbmd_gba")?, &[Some(&cgfx)], assets.get("banner_bcwav_gba")?)?)
}
