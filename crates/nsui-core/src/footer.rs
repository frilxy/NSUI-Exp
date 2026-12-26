//! Pie del banner (la franja de abajo con el nombre y el año), como
//! `frmEditFooterBanner.GetBanner`. NSUI usaba GDI+ y la fuente
//! "Microsoft Sans Serif"; aquí se usa Liberation Sans Bold (licencia OFL),
//! con la misma lógica de tamaños y centrado.
use crate::gfx::{asset_image, RgbaImage};
use crate::{Assets, Error, Result};
use ab_glyph::{Font, FontRef, PxScale, ScaleFont};

pub static DEFAULT_FONT: &[u8] = include_bytes!("../../../assets/fonts/LiberationSans-Bold.ttf");

#[derive(Clone, Debug)]
pub struct FooterText {
    pub line1: String,
    pub line2: String,
    /// Tamaño inicial en puntos (NSUI: 18).
    pub size1_pt: f32,
    pub size2_pt: f32,
    /// Gris del texto, 0 = negro (NSUI: 32).
    pub brightness: u8,
}

impl Default for FooterText {
    fn default() -> Self {
        Self { line1: String::new(), line2: String::new(), size1_pt: 18.0, size2_pt: 18.0, brightness: 32 }
    }
}

struct Rect {
    x: f32,
    y: f32,
    w: f32,
    h: f32,
}

fn lines_for(font: &FontRef, px: f32, text: &str, max_w: Option<f32>) -> Vec<(String, f32)> {
    let sf = font.as_scaled(PxScale::from(px));
    let width = |s: &str| {
        let mut w = 0.0;
        let mut prev = None;
        for c in s.chars() {
            let id = sf.glyph_id(c);
            if let Some(p) = prev {
                w += sf.kern(p, id);
            }
            w += sf.h_advance(id);
            prev = Some(id);
        }
        w
    };
    let mut out = Vec::new();
    for raw in text.replace("\r\n", "\n").split('\n') {
        match max_w {
            Some(mw) if width(raw) > mw && raw.contains(' ') => {
                let mut cur = String::new();
                for word in raw.split(' ') {
                    let cand = if cur.is_empty() { word.to_string() } else { format!("{cur} {word}") };
                    if !cur.is_empty() && width(&cand) > mw {
                        out.push((cur.clone(), width(&cur)));
                        cur = word.to_string();
                    } else {
                        cur = cand;
                    }
                }
                out.push((cur.clone(), width(&cur)));
            }
            _ => out.push((raw.to_string(), width(raw))),
        }
    }
    out
}

fn line_height(font: &FontRef, px: f32) -> f32 {
    let sf = font.as_scaled(PxScale::from(px));
    sf.ascent() - sf.descent() + sf.line_gap()
}

/// `MeasureString` aproximado (GDI+ agrega 1/6 de em a cada lado).
fn measure(font: &FontRef, px: f32, text: &str) -> (f32, f32) {
    let lines = lines_for(font, px, text, None);
    let w = lines.iter().map(|l| l.1).fold(0.0, f32::max) + px / 3.0;
    (w, lines.len() as f32 * line_height(font, px))
}

/// `FindGoodFont`. La imagen base es de 72 ppp, así que en GDI+ 1 punto = 1 píxel.
fn fit(font: &FontRef, pt: f32, text: &str, r: &Rect) -> f32 {
    let px = pt;
    let (w, h) = measure(font, px, text);
    if w <= r.w && h <= r.h {
        px
    } else {
        pt * (r.h / h).min(r.w / w)
    }
}

fn draw(img: &mut RgbaImage, font: &FontRef, px: f32, text: &str, r: &Rect, gray: u8) {
    let sf = font.as_scaled(PxScale::from(px));
    let lines = lines_for(font, px, text, Some(r.w + 0.5));
    let lh = line_height(font, px);
    let total = lines.len() as f32 * lh;
    let top = r.y + (r.h - total) / 2.0;
    for (i, (line, lw)) in lines.iter().enumerate() {
        let mut x = r.x + (r.w - lw) / 2.0;
        let base = top + i as f32 * lh + sf.ascent();
        let mut prev = None;
        for c in line.chars() {
            let id = sf.glyph_id(c);
            if let Some(p) = prev {
                x += sf.kern(p, id);
            }
            let g = id.with_scale_and_position(PxScale::from(px), ab_glyph::point(x, base));
            if let Some(o) = font.outline_glyph(g) {
                let bb = o.px_bounds();
                o.draw(|gx, gy, cov| {
                    let (dx, dy) = (bb.min.x as i32 + gx as i32, bb.min.y as i32 + gy as i32);
                    // Recorte al rectángulo (DrawString recorta por defecto) y a la imagen.
                    if (dx as f32) < r.x || (dy as f32) < r.y || dx as f32 >= r.x + r.w || dy as f32 >= r.y + r.h {
                        return;
                    }
                    if dx < 0 || dy < 0 || dx >= img.width() as i32 || dy >= img.height() as i32 {
                        return;
                    }
                    let a = (cov.clamp(0.0, 1.0) * 255.0).round() as u32;
                    let p = img.get_pixel_mut(dx as u32, dy as u32);
                    for ch in 0..3 {
                        p.0[ch] = ((gray as u32 * a + p.0[ch] as u32 * (255 - a) + 127) / 255) as u8;
                    }
                    p.0[3] = (a + p.0[3] as u32 * (255 - a) / 255).min(255) as u8;
                });
            }
            x += sf.h_advance(id);
            prev = Some(id);
        }
    }
}

/// Imagen de 256×64 del pie. `font` = TTF/OTF propio o `None` para la fuente incluida.
pub fn render_footer(assets: &Assets, t: &FooterText, font: Option<&[u8]>) -> Result<RgbaImage> {
    let font = FontRef::try_from_slice(font.unwrap_or(DEFAULT_FONT)).map_err(|_| Error::Invalid("fuente no válida".into()))?;
    let mut img = asset_image(assets, "footer_banner_preview")?;
    if t.line2.trim().is_empty() {
        let r = Rect { x: 93.0, y: 4.0, w: 159.0, h: 56.0 };
        let px = fit(&font, t.size1_pt, &t.line1, &r);
        draw(&mut img, &font, px, &t.line1, &r, t.brightness);
    } else {
        // Las dos líneas forman un bloque: cada una se ajusta a su tamaño inicial
        // y, si no caben juntas en el alto útil, se reducen las dos por igual.
        let r1 = Rect { x: 93.0, y: 4.0, w: 159.0, h: 40.0 };
        let r2 = Rect { x: 93.0, y: 44.0, w: 159.0, h: 18.0 };
        let mut px1 = fit(&font, t.size1_pt, &t.line1, &r1);
        let mut px2 = fit(&font, t.size2_pt, &t.line2, &r2);
        let (_, mut h1) = measure(&font, px1, &t.line1);
        let (_, mut h2) = measure(&font, px2, &t.line2);
        let area_h = 56.0;
        if h1 + h2 > area_h {
            let k = area_h / (h1 + h2);
            px1 *= k;
            px2 *= k;
            let (_, a) = measure(&font, px1, &t.line1);
            let (_, b) = measure(&font, px2, &t.line2);
            h1 = a;
            h2 = b;
        }
        let top = 4.0 + (area_h - (h1 + h2)) / 2.0;
        let b1 = Rect { x: 93.0, y: top, w: 159.0, h: h1 };
        let b2 = Rect { x: 93.0, y: top + h1, w: 159.0, h: h2 };
        draw(&mut img, &font, px1, &t.line1, &b1, t.brightness);
        draw(&mut img, &font, px2, &t.line2, &b2, t.brightness);
    }
    Ok(img)
}
