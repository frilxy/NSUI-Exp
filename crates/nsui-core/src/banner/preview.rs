//! Vista previa del banner como la de NSUI: el cartucho en 3D con la imagen del
//! juego en perspectiva (`FreeTransform` con interpolación bilineal).
use super::styles::{screen, BannerSpec, BannerStyle};
use crate::{
    assets::Assets,
    gfx::{asset_image, blit, color_blend, composite_over, solid},
    Result,
};
use image::RgbaImage;

/// Deforma `src` al cuadrilátero `q` (arriba-izq, arriba-der, abajo-der, abajo-izq).
fn free_transform(src: &RgbaImage, q: [(f32, f32); 4]) -> RgbaImage {
    let max_x = q.iter().map(|p| p.0).fold(0.0, f32::max).ceil() as u32;
    let max_y = q.iter().map(|p| p.1).fold(0.0, f32::max).ceil() as u32;
    let mut out = RgbaImage::new(max_x.max(1), max_y.max(1));
    let (sw, sh) = (src.width() as f32, src.height() as f32);
    let [a, b, c, d] = q;
    for y in 0..out.height() {
        for x in 0..out.width() {
            let (px, py) = (x as f32 + 0.5, y as f32 + 0.5);
            // Inversa de la interpolación bilineal con unas iteraciones de Newton.
            let (mut u, mut v) = (0.5f32, 0.5f32);
            for _ in 0..8 {
                let fx = (1.0 - v) * ((1.0 - u) * a.0 + u * b.0) + v * ((1.0 - u) * d.0 + u * c.0) - px;
                let fy = (1.0 - v) * ((1.0 - u) * a.1 + u * b.1) + v * ((1.0 - u) * d.1 + u * c.1) - py;
                let dxu = (1.0 - v) * (b.0 - a.0) + v * (c.0 - d.0);
                let dyu = (1.0 - v) * (b.1 - a.1) + v * (c.1 - d.1);
                let dxv = (1.0 - u) * (d.0 - a.0) + u * (c.0 - b.0);
                let dyv = (1.0 - u) * (d.1 - a.1) + u * (c.1 - b.1);
                let det = dxu * dyv - dxv * dyu;
                if det.abs() < 1e-6 {
                    break;
                }
                u -= (fx * dyv - fy * dxv) / det;
                v -= (fy * dxu - fx * dyu) / det;
            }
            if !(0.0..=1.0).contains(&u) || !(0.0..=1.0).contains(&v) {
                continue;
            }
            let (sx, sy) = ((u * sw - 0.5).clamp(0.0, sw - 1.0), (v * sh - 0.5).clamp(0.0, sh - 1.0));
            let (x0, y0) = (sx.floor() as u32, sy.floor() as u32);
            let (x1, y1) = ((x0 + 1).min(src.width() - 1), (y0 + 1).min(src.height() - 1));
            let (fx, fy) = (sx - x0 as f32, sy - y0 as f32);
            let mut px_out = [0u8; 4];
            for k in 0..4 {
                let p = |xx, yy| src.get_pixel(xx, yy).0[k] as f32;
                let top = p(x0, y0) * (1.0 - fx) + p(x1, y0) * fx;
                let bot = p(x0, y1) * (1.0 - fx) + p(x1, y1) * fx;
                px_out[k] = (top * (1.0 - fy) + bot * fy).round() as u8;
            }
            out.put_pixel(x, y, image::Rgba(px_out));
        }
    }
    out
}

fn rgba(c: [u8; 3]) -> [u8; 4] {
    [c[0], c[1], c[2], 255]
}

/// Recursos de las vistas previas (opcionales: sin ellos se muestra la textura plana).
pub const PREVIEW_ASSETS: &[&str] = &[
    "banner_3d_colored_frame_preview_mask",
    "banner_3d_famicom_cart_preview_mask",
    "banner_3d_famicom_disk_system_preview",
    "banner_3d_famicom_preview",
    "banner_3d_gb_back_preview",
    "banner_3d_gb_cart_preview_mask",
    "banner_3d_gb_preview",
    "banner_3d_gbc_preview",
    "banner_3d_gbc_preview_mask",
    "banner_3d_mega_drive_preview",
    "banner_3d_nes_preview",
    "banner_3d_snes_preview",
    "banner_3d_super_famicom_preview",
];

/// Vista previa 3D del banner (como en NSUI).
pub fn preview(assets: &Assets, b: &BannerSpec) -> Result<RgbaImage> {
    use BannerStyle::*;
    let tilted = |bg: &str, w: u32, h: u32, q: [(f32, f32); 4], at: (i64, i64), cart: Option<(&str, (i64, i64))>| -> Result<RgbaImage> {
        let mut img = asset_image(assets, bg)?;
        if let Some((mask, pos)) = cart {
            let m = color_blend(&asset_image(assets, mask)?, rgba(b.cart_color));
            composite_over(&mut img, &m, pos.0, pos.1);
        }
        let t = free_transform(&screen(b, w, h, true), q);
        composite_over(&mut img, &t, at.0, at.1);
        Ok(img)
    };
    let std_q = |w: f32, h: f32| [(0.0, 5.0), (w, 0.0), (w, h), (0.0, h)];
    Ok(match b.style {
        Snes3d => tilted("banner_3d_snes_preview", 120, 101, std_q(68.0, 65.0), (95, 14), None)?,
        SuperFamicom3d => tilted("banner_3d_super_famicom_preview", 120, 101, std_q(68.0, 65.0), (95, 14), None)?,
        Nes3d => tilted("banner_3d_nes_preview", 122, 103, std_q(67.0, 65.0), (115, 14), None)?,
        Famicom3d => tilted("banner_3d_famicom_preview", 122, 103, std_q(67.0, 65.0), (90, 14), Some(("banner_3d_famicom_cart_preview_mask", (18, 58))))?,
        FamicomDisk3d => tilted("banner_3d_famicom_disk_system_preview", 122, 103, std_q(68.0, 66.0), (106, 14), None)?,
        MegaDrive3d => tilted("banner_3d_mega_drive_preview", 122, 103, std_q(68.0, 67.0), (110, 13), None)?,
        Gb3d => {
            // Frente y reverso (con el color del cartucho) uno al lado del otro.
            let mut front = asset_image(assets, "banner_3d_gb_preview")?;
            composite_over(&mut front, &screen(b, 70, 63, true), 62, 27);
            let mut back = asset_image(assets, "banner_3d_gb_back_preview")?;
            let m = color_blend(&asset_image(assets, "banner_3d_gb_cart_preview_mask")?, rgba(b.cart_color));
            composite_over(&mut back, &m, 36, 2);
            let mut out = RgbaImage::new(front.width() + back.width() + 8, front.height().max(back.height()));
            blit(&mut out, &front, 0, 0);
            blit(&mut out, &back, front.width() as i64 + 8, 0);
            out
        }
        Gbc3d => {
            let mut img = color_blend(&asset_image(assets, "banner_3d_gbc_preview_mask")?, rgba(b.frame_color));
            composite_over(&mut img, &asset_image(assets, "banner_3d_gbc_preview")?, 0, 0);
            composite_over(&mut img, &screen(b, 70, 63, true), 61, 20);
            img
        }
        Gba3d | ColoredFrame => {
            let mask = asset_image(assets, "banner_3d_colored_frame_preview_mask")?;
            let mut img = RgbaImage::new(mask.width(), mask.height());
            let scr = if b.inner.is_some() { screen(b, 104, 67, true) } else { solid(104, 67, [32, 32, 32, 255]) };
            blit(&mut img, &scr, 14, 14);
            composite_over(&mut img, &color_blend(&mask, rgba(b.frame_color)), 0, 0);
            img
        }
        Flat2d => screen(b, 256, 128, false),
    })
}
