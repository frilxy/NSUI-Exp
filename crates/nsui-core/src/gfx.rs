//! Operaciones de imagen que replican lo que NSUI hacía con GDI+.
use crate::{Assets, Error, Result};
pub use image::RgbaImage;
use image::{imageops, Rgba, Rgba32FImage};

/// Decodifica PNG/JPEG/BMP/GIF.
pub fn load_image(bytes: &[u8]) -> Result<RgbaImage> {
    Ok(image::load_from_memory(bytes).map_err(|e| Error::Invalid(format!("imagen no válida: {e}")))?.to_rgba8())
}

/// Imagen de los recursos: `nombre.png`, o el PNG que va dentro del objeto
/// `Bitmap` serializado que guardaba NSUI.
pub fn asset_image(assets: &Assets, name: &str) -> Result<RgbaImage> {
    if let Ok(png) = assets.get(&format!("{name}.png")) {
        return load_image(png);
    }
    let raw = assets.get(name)?;
    let sig = b"\x89PNG\r\n\x1a\n";
    if let Some(start) = raw.windows(8).position(|w| w == sig) {
        return load_image(&raw[start..]);
    }
    // Mapas de bits (pantallas inferiores de NSUI) dentro del recurso.
    for i in 0..raw.len().saturating_sub(18) {
        if &raw[i..i + 2] == b"BM" {
            let size = u32::from_le_bytes(raw[i + 2..i + 6].try_into().unwrap()) as usize;
            let dib = u32::from_le_bytes(raw[i + 14..i + 18].try_into().unwrap());
            if matches!(dib, 12 | 40 | 108 | 124) && size > 54 && i + size <= raw.len() {
                return load_image(&raw[i..i + size]);
            }
        }
    }
    Err(Error::Invalid(format!("«{name}» no contiene una imagen")))
}

pub fn solid(w: u32, h: u32, c: [u8; 4]) -> RgbaImage {
    RgbaImage::from_pixel(w, h, Rgba(c))
}

/// Copia `src` sobre `dst` en (x, y) sin mezclar (recortando a los bordes).
pub fn blit(dst: &mut RgbaImage, src: &RgbaImage, x: i64, y: i64) {
    for sy in 0..src.height() as i64 {
        for sx in 0..src.width() as i64 {
            let (dx, dy) = (x + sx, y + sy);
            if dx >= 0 && dy >= 0 && dx < dst.width() as i64 && dy < dst.height() as i64 {
                dst.put_pixel(dx as u32, dy as u32, *src.get_pixel(sx as u32, sy as u32));
            }
        }
    }
}

/// "src over dst" con la aritmética entera de Pillow (coincide con GDI+ en los
/// banners de NSUI).
pub fn composite_over(dst: &mut RgbaImage, src: &RgbaImage, x: i64, y: i64) {
    let div255 = |v: u32| (v + (v >> 8)) >> 8;
    for sy in 0..src.height() as i64 {
        for sx in 0..src.width() as i64 {
            let (dx, dy) = (x + sx, y + sy);
            if dx < 0 || dy < 0 || dx >= dst.width() as i64 || dy >= dst.height() as i64 {
                continue;
            }
            let s = src.get_pixel(sx as u32, sy as u32).0;
            let d = dst.get_pixel(dx as u32, dy as u32).0;
            let outa255 = s[3] as u32 * 255 + d[3] as u32 * (255 - s[3] as u32);
            let o = if outa255 == 0 {
                [0, 0, 0, 0]
            } else {
                let coef1 = s[3] as u32 * 255 * 255 * 128 / outa255;
                let coef2 = 255 * 128 - coef1;
                let ch = |i: usize| (div255(s[i] as u32 * coef1 + d[i] as u32 * coef2 + (0x80 << 7)) >> 7) as u8;
                [ch(0), ch(1), ch(2), div255(outa255 + 0x80) as u8]
            };
            dst.put_pixel(dx as u32, dy as u32, Rgba(o));
        }
    }
}

/// Redimensiona en alfa premultiplicado (bicúbico, como `HighQualityBicubic`).
/// `opaque = true` equivale a `ResizeBitmap(.., transparency: false)`: el
/// resultado se aplana sobre negro.
pub fn resize(src: &RgbaImage, w: u32, h: u32, opaque: bool) -> RgbaImage {
    if (src.width(), src.height()) == (w, h) && !opaque {
        return src.clone();
    }
    let mut pm = Rgba32FImage::new(src.width(), src.height());
    for (x, y, p) in src.enumerate_pixels() {
        let a = p[3] as f32 / 255.0;
        pm.put_pixel(x, y, Rgba([p[0] as f32 / 255.0 * a, p[1] as f32 / 255.0 * a, p[2] as f32 / 255.0 * a, a]));
    }
    let r = if (src.width(), src.height()) == (w, h) { pm } else { imageops::resize(&pm, w, h, imageops::FilterType::CatmullRom) };
    let mut out = RgbaImage::new(w, h);
    for (x, y, p) in r.enumerate_pixels() {
        let a = p[3].clamp(0.0, 1.0);
        let px = if opaque {
            [p[0], p[1], p[2]].map(|c| (c * 255.0).round().clamp(0.0, 255.0) as u8)
        } else if a > 0.0 {
            [p[0], p[1], p[2]].map(|c| (c / a * 255.0).round().clamp(0.0, 255.0) as u8)
        } else {
            [0, 0, 0]
        };
        out.put_pixel(x, y, Rgba([px[0], px[1], px[2], if opaque { 255 } else { (a * 255.0).round() as u8 }]));
    }
    out
}

/// `Utils.ApplyColorBlend`: mezcla "overlay" canal por canal.
pub fn color_blend(base: &RgbaImage, color: [u8; 4]) -> RgbaImage {
    let ov = |a: u8, b: u8| -> u8 {
        let (x, y) = (a as f32 / 255f32, b as f32 / 255f32);
        let v = if x <= 0.498_039_22f32 { 2f32 * x * y } else { 1f32 - 2f32 * (1f32 - x) * (1f32 - y) };
        (v * 255f32) as u8
    };
    let mut out = base.clone();
    for p in out.pixels_mut() {
        let s = p.0;
        p.0 = [ov(s[0], color[0]), ov(s[1], color[1]), ov(s[2], color[2]), ov(s[3], color[3])];
    }
    out
}
