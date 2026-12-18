//! Banner del ExeFS (`3dstool -c -t banner`): cabecera CBMD + modelos CGFX
//! comprimidos con LZ11 + sonido BCWAV.
use crate::lz11::compress_lz11;
use crate::{Error, Result};

const HEADER: usize = 0x88;

/// `cbmd` = archivo `banner.cbmd` de la plantilla (sus primeros 0x88 bytes),
/// `cgfx[i]` = `banner{i}.bcmdl` (0 = común), `bcwav` = sonido.
pub fn build_banner(cbmd: &[u8], cgfx: &[Option<&[u8]>], bcwav: &[u8]) -> Result<Vec<u8>> {
    if cbmd.len() < HEADER || &cbmd[..4] != b"CBMD" {
        return Err(Error::Invalid("plantilla CBMD no válida".into()));
    }
    if cgfx.len() > 31 {
        return Err(Error::Invalid("demasiados modelos CGFX".into()));
    }
    let mut out = cbmd[..HEADER].to_vec();
    for i in 0..31 {
        out[8 + i * 4..12 + i * 4].fill(0);
    }
    for (i, c) in cgfx.iter().enumerate() {
        if let Some(c) = c {
            let off = out.len() as u32;
            out[8 + i * 4..12 + i * 4].copy_from_slice(&off.to_le_bytes());
            out.extend_from_slice(&compress_lz11(c));
        }
    }
    while out.len() % 0x20 != 0 {
        out.push(0);
    }
    let cwav = out.len() as u32;
    out[0x84..0x88].copy_from_slice(&cwav.to_le_bytes());
    out.extend_from_slice(bcwav);
    Ok(out)
}
