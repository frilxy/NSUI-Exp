//! Ícono del menú HOME (SMDH): marco + imagen, nombres y banderas.
use crate::gfx::{asset_image, blit, resize, solid, RgbaImage};
use crate::{Assets, Error, Result};
use nsui_formats::texture::encode_rgb565;

#[derive(Clone, Copy, Debug, PartialEq, Eq)]
pub enum IconFrame {
    Nintendo,
    Sega,
    None,
}

/// Arma el ícono de 24×24 o 48×48 (`CreateIcon24/48FromBitmap`).
/// `wide_gba`: en GBA la imagen se ajusta a 46 px de ancho en el ícono grande
/// (se recorta un poco de los lados) y a 24 en el chico.
pub fn compose_icon(assets: &Assets, inner: Option<&RgbaImage>, frame: IconFrame, fit_by_height: bool, size: u32, wide_gba: bool) -> Result<RgbaImage> {
    if size != 24 && size != 48 {
        return Err(Error::Invalid("el ícono solo puede ser de 24 o 48 px".into()));
    }
    let frame_name = match frame {
        IconFrame::Sega => format!("icon_{size}_frame_sega"),
        _ => format!("icon_{size}_frame_nintendo"),
    };
    let mut out = asset_image(assets, &frame_name)?;
    let (hole, offset) = match (frame, size) {
        (IconFrame::None, s) => (s, 0),
        (_, 48) => (40, 4),
        _ => (20, 2),
    };
    let mut inner_canvas = solid(hole, hole, [0, 0, 0, 255]);
    if let Some(img) = inner {
        let (sw, sh) = (img.width() as i64, img.height() as i64);
        let (w, h) = if fit_by_height {
            let h = hole as i64;
            (sw * h / sh, h)
        } else {
            let w = match (frame, size, wide_gba) {
                (IconFrame::None, s, _) => s as i64,
                (_, 48, true) => 46,
                (_, 24, true) => 24,
                _ => hole as i64,
            };
            (w, sh * w / sw)
        };
        let (w, h) = (w + w % 2, h + h % 2);
        let scaled = resize(img, w.max(1) as u32, h.max(1) as u32, true);
        blit(&mut inner_canvas, &scaled, hole as i64 / 2 - w / 2, hole as i64 / 2 - h / 2);
    }
    blit(&mut out, &inner_canvas, offset, offset);
    Ok(out)
}

#[derive(Clone, Copy, Debug, Default)]
pub struct IconFlags {
    pub auto_save_on_exit: bool,
    pub show_on_activity_log: bool,
    pub disable_save_backups: bool,
    pub new3ds_exclusive: bool,
}

/// `ApplyFlags`: región libre, calificaciones y banderas del SMDH.
pub fn apply_flags(smdh: &mut [u8], f: IconFlags) {
    smdh[0x2008..0x2018].fill(0x20);
    smdh[0x2018..0x201C].copy_from_slice(&[0x7F, 0xFF, 0xFF, 0xFF]);
    let mut v: u32 = 0x1 | 0x4 | 0x80;
    if f.auto_save_on_exit {
        v |= 0x10;
    }
    if f.show_on_activity_log {
        v |= 0x100;
    }
    if f.disable_save_backups {
        v |= 0x400;
    }
    if f.new3ds_exclusive {
        v |= 0x1000;
    }
    smdh[0x2028..0x202C].copy_from_slice(&v.to_le_bytes());
}

fn utf16_field(s: &str, len: usize) -> Vec<u8> {
    let s = s.replace("\r\n", "\n");
    let mut b: Vec<u8> = s.trim().encode_utf16().flat_map(|c| c.to_le_bytes()).collect();
    b.resize(len, 0);
    b
}

/// `CreateIconBinary`: plantilla + nombres en los 16 idiomas + íconos + banderas.
pub fn build_smdh(assets: &Assets, short: &str, long: &str, publisher: &str, icon24: &RgbaImage, icon48: &RgbaImage, flags: IconFlags) -> Result<Vec<u8>> {
    let mut s = assets.get("icon_bin_template")?.to_vec();
    if s.len() != 0x36C0 || &s[..4] != b"SMDH" {
        return Err(Error::Invalid("icon_bin_template no es un SMDH válido".into()));
    }
    if (icon24.width(), icon24.height(), icon48.width(), icon48.height()) != (24, 24, 48, 48) {
        return Err(Error::Invalid("los íconos deben ser de 24×24 y 48×48".into()));
    }
    let (sn, ln, pb) = (utf16_field(short, 128), utf16_field(long, 256), utf16_field(publisher, 128));
    for i in 0..16 {
        let o = 8 + i * 512;
        s[o..o + 128].copy_from_slice(&sn);
        s[o + 128..o + 384].copy_from_slice(&ln);
        s[o + 384..o + 512].copy_from_slice(&pb);
    }
    s[0x2040..0x2040 + 24 * 24 * 2].copy_from_slice(&encode_rgb565(icon24.as_raw(), 24, 24));
    s[0x24C0..0x24C0 + 48 * 48 * 2].copy_from_slice(&encode_rgb565(icon48.as_raw(), 48, 48));
    apply_flags(&mut s, flags);
    Ok(s)
}

/// `ImportIconBinary`: acepta un SMDH ajeno y le pone las partes fijas de la plantilla.
pub fn import_smdh(assets: &Assets, data: &[u8]) -> Result<Vec<u8>> {
    if data.len() < 0x36C0 || &data[..4] != b"SMDH" {
        return Err(Error::Invalid("el archivo no es un ícono SMDH".into()));
    }
    let t = assets.get("icon_bin_template")?;
    let mut s = data[..0x36C0].to_vec();
    s[4..8].copy_from_slice(&t[4..8]);
    s[0x2008..0x2040].copy_from_slice(&t[0x2008..0x2040]);
    Ok(s)
}
