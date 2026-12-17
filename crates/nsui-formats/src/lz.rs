//! Compresión "BLZ" (LZ77 hacia atrás) del `.code` del ExeFS.
use crate::{Error, Result};

/// Descomprime un `.code` comprimido con BLZ.
pub fn blz_decompress(c: &[u8]) -> Result<Vec<u8>> {
    let n = c.len();
    if n < 8 {
        return Err(Error::Invalid("BLZ: datos demasiado cortos".into()));
    }
    let top_bottom = u32::from_le_bytes(c[n - 8..n - 4].try_into().unwrap());
    let extra = u32::from_le_bytes(c[n - 4..n].try_into().unwrap()) as usize;
    let out_len = n + extra;
    let mut out = vec![0u8; out_len];
    out[..n].copy_from_slice(c);
    let mut index = n
        .checked_sub(((top_bottom >> 24) & 0xFF) as usize)
        .ok_or_else(|| Error::Invalid("BLZ: cabecera inválida".into()))?;
    let stop = n
        .checked_sub((top_bottom & 0xFF_FFFF) as usize)
        .ok_or_else(|| Error::Invalid("BLZ: tamaño inválido".into()))?;
    let mut o = out_len;
    let bad = || Error::Invalid("BLZ: datos corruptos".into());
    while index > stop {
        index -= 1;
        let mut control = c[index];
        for _ in 0..8 {
            if index <= stop || index == 0 || o == 0 {
                break;
            }
            if control & 0x80 != 0 {
                if index < 2 {
                    return Err(bad());
                }
                index -= 2;
                let v = c[index] as usize | (c[index + 1] as usize) << 8;
                let size = ((v >> 12) & 15) + 3;
                let disp = (v & 0x0FFF) + 2;
                if o < size {
                    return Err(bad());
                }
                for _ in 0..size {
                    if o + disp >= out_len {
                        return Err(bad());
                    }
                    let b = out[o + disp];
                    o -= 1;
                    out[o] = b;
                }
            } else {
                index -= 1;
                o -= 1;
                out[o] = c[index];
            }
            control <<= 1;
        }
    }
    Ok(out)
}
