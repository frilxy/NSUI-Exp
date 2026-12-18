//! Todos los estilos de banner de NSUI (`CreateBannerBinary` de cada consola).
use crate::footer::{render_footer, FooterText};
use crate::gfx::{asset_image, blit, color_blend, composite_over, resize, solid, RgbaImage};
use crate::platform::Platform;
use crate::{Assets, Error, Result};
use image::Rgba;
use nsui_formats::banner_build::build_banner;
use nsui_formats::texture::{encode_etc1, encode_la8, encode_rgb565, encode_rgba8};

#[derive(Clone, Copy, Debug, PartialEq, Eq)]
pub enum BannerStyle {
    /// Cartucho de GBA (el de la VC de GBA).
    Gba3d,
    /// Cartucho estilo GBA con marco de color (sirve para cualquier consola).
    ColoredFrame,
    Gb3d,
    Gbc3d,
    Nes3d,
    Famicom3d,
    FamicomDisk3d,
    Snes3d,
    SuperFamicom3d,
    MegaDrive3d,
    /// Imagen plana de 256×128 (como `bannertool makebanner`).
    Flat2d,
}

impl BannerStyle {
    pub fn id(self) -> &'static str {
        match self {
            BannerStyle::Gba3d => "gba3d",
            BannerStyle::ColoredFrame => "colored_frame",
            BannerStyle::Gb3d => "gb3d",
            BannerStyle::Gbc3d => "gbc3d",
            BannerStyle::Nes3d => "nes3d",
            BannerStyle::Famicom3d => "famicom3d",
            BannerStyle::FamicomDisk3d => "fds3d",
            BannerStyle::Snes3d => "snes3d",
            BannerStyle::SuperFamicom3d => "sfc3d",
            BannerStyle::MegaDrive3d => "md3d",
            BannerStyle::Flat2d => "flat2d",
        }
    }

    pub fn name(self) -> &'static str {
        match self {
            BannerStyle::Gba3d => "Cartucho de GBA 3D",
            BannerStyle::ColoredFrame => "Cartucho con marco de color 3D",
            BannerStyle::Gb3d => "Game Boy 3D",
            BannerStyle::Gbc3d => "Game Boy Color 3D",
            BannerStyle::Nes3d => "Cartucho de NES 3D",
            BannerStyle::Famicom3d => "Cartucho de Famicom 3D",
            BannerStyle::FamicomDisk3d => "Disco de Famicom Disk System 3D",
            BannerStyle::Snes3d => "Cartucho de SNES 3D",
            BannerStyle::SuperFamicom3d => "Cartucho de Super Famicom 3D",
            BannerStyle::MegaDrive3d => "Cartucho de Mega Drive 3D",
            BannerStyle::Flat2d => "Imagen plana 2D",
        }
    }

    pub fn from_id(id: &str) -> Option<Self> {
        use BannerStyle::*;
        [Gba3d, ColoredFrame, Gb3d, Gbc3d, Nes3d, Famicom3d, FamicomDisk3d, Snes3d, SuperFamicom3d, MegaDrive3d, Flat2d].into_iter().find(|s| s.id() == id)
    }

    /// ¿Usa el color del marco? ¿Y el del cartucho?
    pub fn uses_frame_color(self) -> bool {
        matches!(self, BannerStyle::Gba3d | BannerStyle::ColoredFrame | BannerStyle::Gbc3d)
    }
    pub fn uses_cart_color(self) -> bool {
        matches!(self, BannerStyle::Gb3d | BannerStyle::Famicom3d)
    }

    /// Tamaño del recuadro donde va la imagen del juego.
    pub fn screen_size(self) -> (u32, u32) {
        match self {
            BannerStyle::Gba3d | BannerStyle::ColoredFrame => (116, 78),
            BannerStyle::Gb3d | BannerStyle::Gbc3d => (80, 72),
            BannerStyle::Nes3d | BannerStyle::Famicom3d | BannerStyle::FamicomDisk3d | BannerStyle::MegaDrive3d => (122, 103),
            BannerStyle::Snes3d | BannerStyle::SuperFamicom3d => (120, 101),
            BannerStyle::Flat2d => (256, 128),
        }
    }
}

#[derive(Clone, Debug)]
pub struct BannerSpec {
    pub style: BannerStyle,
    pub inner: Option<RgbaImage>,
    pub fit_by_height: bool,
    pub offset_x: i32,
    pub offset_y: i32,
    pub frame_color: [u8; 3],
    pub cart_color: [u8; 3],
    pub footer: FooterText,
    pub footer_image: Option<RgbaImage>,
}

impl BannerSpec {
    pub fn for_platform(p: Platform) -> Self {
        Self {
            style: p.banner_styles()[0],
            inner: None,
            fit_by_height: false,
            offset_x: 0,
            offset_y: 0,
            frame_color: p.default_frame_color(),
            cart_color: p.default_cart_color(),
            footer: FooterText::default(),
            footer_image: None,
        }
    }
}

/// La imagen del juego ajustada al recuadro, sobre negro (igual en todas las consolas).
pub(crate) fn screen(b: &BannerSpec, w: u32, h: u32, opaque: bool) -> RgbaImage {
    let mut canvas = if opaque { solid(w, h, [0, 0, 0, 255]) } else { solid(w, h, [0, 0, 0, 0]) };
    let src = match &b.inner {
        Some(i) => i.clone(),
        None => return canvas,
    };
    let (sw, sh, cw, ch) = (src.width() as i64, src.height() as i64, w as i64, h as i64);
    let (nw, nh) = if b.fit_by_height { (sw * ch / sh, ch) } else { (cw, sh * cw / sw) };
    let (nw, nh) = ((nw + nw % 2).max(1), (nh + nh % 2).max(1));
    let scaled = resize(&src, nw as u32, nh as u32, opaque);
    let ox = b.offset_x.clamp(-100, 100) as i64 * (cw - nw) / 2 / 100;
    let oy = b.offset_y.clamp(-100, 100) as i64 * (ch - nh) / 2 / 100;
    let x = (cw - nw) / 2 + if b.fit_by_height { ox } else { 0 };
    let y = (ch - nh) / 2 + if b.fit_by_height { 0 } else { oy };
    if opaque {
        blit(&mut canvas, &scaled, x, y);
    } else {
        composite_over(&mut canvas, &scaled, x, y);
    }
    canvas
}

fn rgb(c: [u8; 3]) -> [u8; 4] {
    [c[0], c[1], c[2], 255]
}

/// `Utils.FillColor` (rellena el rectángulo con el color opaco).
fn fill(img: &mut RgbaImage, color: [u8; 3], x0: u32, y0: u32, x1: u32, y1: u32) {
    for x in x0..x1.min(img.width()) {
        for y in y0..y1.min(img.height()) {
            img.put_pixel(x, y, Rgba(rgb(color)));
        }
    }
}

/// `Utils.ReplaceColor` (cambia un color exacto por otro).
fn replace_color(img: &mut RgbaImage, from: [u8; 4], to: [u8; 3]) {
    for p in img.pixels_mut() {
        if p.0 == from {
            p.0 = rgb(to);
        }
    }
}

/// La textura frontal (lo que se ve en el modelo 3D o la imagen plana).
pub fn front(assets: &Assets, b: &BannerSpec) -> Result<RgbaImage> {
    use BannerStyle::*;
    let (w, h) = b.style.screen_size();
    Ok(match b.style {
        Gba3d => {
            let gb = crate::banner::gba::GbaBanner {
                inner: b.inner.clone(),
                fit_by_height: b.fit_by_height,
                offset_x: b.offset_x,
                offset_y: b.offset_y,
                frame_color: b.frame_color,
                footer: b.footer.clone(),
                footer_image: None,
            };
            crate::banner::gba::front_texture(assets, &gb)?
        }
        ColoredFrame => {
            let mut tex = solid(128, 128, [0, 0, 0, 0]);
            blit(&mut tex, &screen(b, w, h, true), 6, 25);
            let overlay = color_blend(&asset_image(assets, "banner_cgfx_inner_png_gba_mask")?, rgb(b.frame_color));
            composite_over(&mut tex, &overlay, 0, 0);
            tex
        }
        Gb3d => {
            let mut tex = asset_image(assets, "banner_cgfx_inner_png_gb")?;
            blit(&mut tex, &screen(b, w, h, true), 24, 14);
            tex
        }
        Gbc3d => {
            let mut tex = asset_image(assets, "banner_cgfx_inner_png_gbc")?;
            if b.frame_color != Platform::Gbc.default_frame_color() {
                replace_color(&mut tex, [81, 12, 125, 255], b.frame_color);
            }
            fill(&mut tex, b.frame_color, 0, 0, 128, 8);
            blit(&mut tex, &screen(b, w, h, true), 24, 29);
            tex
        }
        Nes3d | Famicom3d | FamicomDisk3d => {
            let mut tex = asset_image(assets, "banner_cgfx_inner_png_nes")?;
            blit(&mut tex, &screen(b, w, h, true), 3, 5);
            tex
        }
        MegaDrive3d => {
            let mut tex = asset_image(assets, "banner_cgfx_inner_png_gen")?;
            blit(&mut tex, &screen(b, w, h, true), 3, 5);
            tex
        }
        Snes3d | SuperFamicom3d => {
            let mut tex = asset_image(assets, "banner_cgfx_inner_png_snes")?;
            blit(&mut tex, &screen(b, w, h, true), 4, 6);
            tex
        }
        Flat2d => screen(b, w, h, false),
    })
}

fn put(dst: &mut [u8], off: usize, data: &[u8]) -> Result<()> {
    dst.get_mut(off..off + data.len()).ok_or_else(|| Error::Invalid("plantilla de banner más chica de lo esperado".into()))?.copy_from_slice(data);
    Ok(())
}

fn rgba8_mips(cgfx: &mut [u8], tex: &RgbaImage, offs: &[(usize, u32)]) -> Result<()> {
    for &(off, s) in offs {
        let img = if s == tex.width() { tex.clone() } else { resize(tex, s, s, false) };
        put(cgfx, off, &encode_rgba8(img.as_raw(), s as usize, s as usize))?;
    }
    Ok(())
}

fn rgb565_mips(cgfx: &mut [u8], tex: &RgbaImage, offs: &[(usize, u32)]) -> Result<()> {
    for &(off, s) in offs {
        let img = if s == tex.width() { tex.clone() } else { resize(tex, s, s, false) };
        put(cgfx, off, &encode_rgb565(img.as_raw(), s as usize, s as usize))?;
    }
    Ok(())
}

const SNES_REGIONS: [&str; 16] = [
    "EUR_EN", "EUR_FR", "EUR_GE", "EUR_IT", "EUR_SP", "EUR_DU", "EUR_PO", "EUR_RU", "JPN_JP", "USA_EN", "USA_FR", "USA_SP", "USA_PO", "COMMON", "COMMON", "COMMON",
];

/// Imagen del pie (256×64).
pub fn footer_image(assets: &Assets, b: &BannerSpec, font: Option<&[u8]>) -> Result<RgbaImage> {
    match &b.footer_image {
        Some(f) if (f.width(), f.height()) == (256, 64) => Ok(f.clone()),
        Some(_) => Err(Error::Invalid("el pie del banner debe medir 256×64".into())),
        None => render_footer(assets, &b.footer, font),
    }
}

/// Plantilla del banner plano: la cabecera CGFX de bannertool (sin la textura).
pub const FLAT_TEMPLATE: &str = "banner_cgfx_flat";
const FLAT_HEADER_LEN: usize = 0x1580;

/// Saca la cabecera de bannertool.exe si no está el recurso ya preparado.
pub fn flat_template(assets: &Assets) -> Result<Vec<u8>> {
    if let Ok(t) = assets.get(FLAT_TEMPLATE) {
        return Ok(t.to_vec());
    }
    let exe = assets.get("tool_bannertool").map_err(|_| Error::MissingAsset(FLAT_TEMPLATE.into()))?;
    let p = exe.windows(8).position(|w| w == b"CGFX\xff\xfe\x14\x00").ok_or_else(|| Error::Invalid("bannertool sin plantilla CGFX".into()))?;
    Ok(exe[p..p + FLAT_HEADER_LEN].to_vec())
}

/// RGBA4 en mosaicos (la textura del banner plano).
fn encode_rgba4(rgba: &[u8], w: usize, h: usize) -> Vec<u8> {
    const TO: [usize; 16] = [0, 1, 4, 5, 2, 3, 6, 7, 8, 9, 12, 13, 10, 11, 14, 15];
    let mut out = vec![0u8; w * h * 2];
    let mut t = 0;
    for ty in (0..h).step_by(8) {
        for tx in (0..w).step_by(8) {
            for k in 0..64 {
                let (x, y) = (k % 8, k / 8);
                let i = TO[x % 4 + y % 4 * 4] + 16 * (x / 4) + 32 * (y / 4);
                let o = ((ty + y) * w + tx + x) * 4;
                let s = |c: u8| ((c as u32 * 15 + 127) / 255) as u16;
                let v = s(rgba[o]) << 12 | s(rgba[o + 1]) << 8 | s(rgba[o + 2]) << 4 | s(rgba[o + 3]);
                out[t * 128 + i * 2..t * 128 + i * 2 + 2].copy_from_slice(&v.to_le_bytes());
            }
            t += 1;
        }
    }
    out
}

/// `banner` del ExeFS para cualquier consola.
pub fn build(assets: &Assets, platform: Platform, b: &BannerSpec, font: Option<&[u8]>) -> Result<Vec<u8>> {
    use BannerStyle::*;
    if b.style == Gba3d {
        let gb = crate::banner::gba::GbaBanner {
            inner: b.inner.clone(),
            fit_by_height: b.fit_by_height,
            offset_x: b.offset_x,
            offset_y: b.offset_y,
            frame_color: b.frame_color,
            footer: b.footer.clone(),
            footer_image: b.footer_image.clone(),
        };
        return crate::banner::gba::build(assets, &gb, font);
    }
    let tex = front(assets, b)?;
    let la8 = |assets: &Assets| -> Result<Vec<u8>> { Ok(encode_la8(footer_image(assets, b, font)?.as_raw(), 256, 64)) };
    let a = |n: &str| assets.get(n).map(|x| x.to_vec());
    // (cgfx común, modelos por región, sonido, cbmd)
    let (cgfx0, regions, bcwav, cbmd): (Vec<u8>, Vec<Vec<u8>>, &str, &str) = match b.style {
        Gba3d => unreachable!(),
        ColoredFrame => {
            let mut c = a("banner_cgfx_gba")?;
            rgba8_mips(&mut c, &tex, &[(22656, 128), (88192, 64), (104576, 32), (108672, 16), (109696, 8)])?;
            put(&mut c, 109952, &la8(assets)?)?;
            let frame = color_blend(&asset_image(assets, "banner_cgfx_frame_color_gba_mask")?, rgb(b.frame_color));
            put(&mut c, 142720, &encode_etc1(frame.as_raw(), 128, 128))?;
            (c, vec![], platform.bcwav(), "banner_cbmd_gba")
        }
        Gb3d => {
            let mut c = a("banner_cgfx_gb")?;
            rgba8_mips(&mut c, &tex, &[(45056, 128), (110592, 64), (126976, 32), (131072, 16), (132096, 8)])?;
            put(&mut c, 132352, &la8(assets)?)?;
            let cart = if b.cart_color == Platform::Gb.default_cart_color() {
                asset_image(assets, "banner_cgfx_cart_color_gb_original")?
            } else {
                color_blend(&asset_image(assets, "banner_cgfx_cart_color_gb_mask")?, rgb(b.cart_color))
            };
            rgb565_mips(&mut c, &cart, &[(165120, 128), (197888, 64), (206080, 32)])?;
            (c, vec![], "banner_bcwav_gb", "banner_cbmd_gb")
        }
        Gbc3d => {
            let mut c = a("banner_cgfx_gbc")?;
            rgba8_mips(&mut c, &tex, &[(65152, 128), (130688, 64), (147072, 32), (151168, 16), (152192, 8)])?;
            let mut r = a("banner_bcmdl_nes")?;
            put(&mut r, 384, &la8(assets)?)?;
            (c, vec![r; 16], "banner_bcwav_gbc", "banner_cbmd_gbc")
        }
        Nes3d => {
            let mut c = a("banner_cgfx_nes")?;
            rgb565_mips(&mut c, &tex, &[(61824, 128), (94592, 64), (102784, 32)])?;
            let mut r = a("banner_bcmdl_nes")?;
            put(&mut r, 384, &la8(assets)?)?;
            (c, vec![r; 16], "banner_bcwav_nes", "banner_cbmd_nes")
        }
        Famicom3d => {
            let mut c = a("banner_cgfx_famicom")?;
            rgb565_mips(&mut c, &tex, &[(98816, 128), (131584, 64), (139776, 32)])?;
            put(&mut c, 141824, &la8(assets)?)?;
            put(&mut c, 12736, &b.cart_color)?;
            (c, vec![], "banner_bcwav_famicom", "banner_cbmd_famicom")
        }
        FamicomDisk3d => {
            let mut c = a("banner_cgfx_famicom_disk_system")?;
            rgb565_mips(&mut c, &tex, &[(112896, 128), (145664, 64), (153856, 32)])?;
            put(&mut c, 155904, &la8(assets)?)?;
            (c, vec![], "banner_bcwav_famicom_disk_system", "banner_cbmd_famicom_disk_system")
        }
        Snes3d | SuperFamicom3d => {
            let mut c = a("banner_cgfx_snes")?;
            rgba8_mips(&mut c, &tex, &[(40704, 128), (106240, 64), (122624, 32)])?;
            let (name, off) = if b.style == Snes3d { ("banner_bcmdl_snes", 56832) } else { ("banner_bcmdl_super_famicom", 30464) };
            let mut r = a(name)?;
            put(&mut r, off, &la8(assets)?)?;
            let regions = SNES_REGIONS
                .iter()
                .map(|tag| {
                    let mut x = r.clone();
                    put(&mut x, 12792, tag.as_bytes()).map(|_| x)
                })
                .collect::<Result<Vec<_>>>()?;
            (c, regions, "banner_bcwav_snes", "banner_cbmd_snes")
        }
        MegaDrive3d => {
            let mut c = a("banner_cgfx_mega_drive")?;
            put(&mut c, 150272, &la8(assets)?)?;
            put(&mut c, 183040, &encode_rgb565(tex.as_raw(), 128, 128))?;
            (c, vec![], "banner_bcwav_gen", "banner_cbmd_gen")
        }
        Flat2d => {
            let mut c = flat_template(assets)?;
            c.extend_from_slice(&encode_rgba4(tex.as_raw(), 256, 128));
            (c, vec![], platform.bcwav(), "banner_cbmd_gba")
        }
    };
    let mut models: Vec<Option<&[u8]>> = vec![Some(&cgfx0)];
    for r in &regions {
        models.push(Some(r));
    }
    Ok(build_banner(assets.get(cbmd)?, &models, assets.get(bcwav)?)?)
}

impl BannerStyle {
    /// Recursos que necesita este estilo.
    pub fn assets(self, p: Platform) -> Vec<&'static str> {
        use BannerStyle::*;
        let mut v = match self {
            Gba3d => vec![
                "banner_cgfx_gba", "banner_cbmd_gba", "banner_bcwav_gba", "banner_cgfx_frame_color_gba_mask", "banner_cgfx_frame_color_gba_original",
                "banner_cgfx_inner_png_gba_original", "banner_cgfx_inner_png_gba_mask",
            ],
            ColoredFrame => vec!["banner_cgfx_gba", "banner_cbmd_gba", "banner_cgfx_frame_color_gba_mask", "banner_cgfx_inner_png_gba_mask"],
            Gb3d => vec!["banner_cgfx_gb", "banner_cbmd_gb", "banner_bcwav_gb", "banner_cgfx_inner_png_gb", "banner_cgfx_cart_color_gb_original", "banner_cgfx_cart_color_gb_mask"],
            Gbc3d => vec!["banner_cgfx_gbc", "banner_bcmdl_nes", "banner_bcwav_gbc", "banner_cbmd_gbc", "banner_cgfx_inner_png_gbc"],
            Nes3d => vec!["banner_cgfx_nes", "banner_bcmdl_nes", "banner_bcwav_nes", "banner_cbmd_nes", "banner_cgfx_inner_png_nes"],
            Famicom3d => vec!["banner_cgfx_famicom", "banner_bcwav_famicom", "banner_cbmd_famicom", "banner_cgfx_inner_png_nes"],
            FamicomDisk3d => vec!["banner_cgfx_famicom_disk_system", "banner_bcwav_famicom_disk_system", "banner_cbmd_famicom_disk_system", "banner_cgfx_inner_png_nes"],
            Snes3d => vec!["banner_cgfx_snes", "banner_bcmdl_snes", "banner_bcwav_snes", "banner_cbmd_snes", "banner_cgfx_inner_png_snes"],
            SuperFamicom3d => vec!["banner_cgfx_snes", "banner_bcmdl_super_famicom", "banner_bcwav_snes", "banner_cbmd_snes", "banner_cgfx_inner_png_snes"],
            MegaDrive3d => vec!["banner_cgfx_mega_drive", "banner_bcwav_gen", "banner_cbmd_gen", "banner_cgfx_inner_png_gen"],
            Flat2d => vec![FLAT_TEMPLATE, "banner_cbmd_gba"],
        };
        if matches!(self, ColoredFrame | Flat2d) {
            v.push(p.bcwav());
        }
        v
    }
}
