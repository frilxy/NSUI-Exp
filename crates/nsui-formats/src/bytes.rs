//! Lectura segura de enteros y rebanadas.
use crate::{Error, Result};

#[inline]
pub fn slice<'a>(d: &'a [u8], off: usize, len: usize, what: &'static str) -> Result<&'a [u8]> {
    off.checked_add(len)
        .filter(|&end| end <= d.len())
        .map(|end| &d[off..end])
        .ok_or(Error::OutOfBounds { what, offset: off, len, total: d.len() })
}

pub fn u16le(d: &[u8], off: usize) -> Result<u16> {
    Ok(u16::from_le_bytes(slice(d, off, 2, "u16le")?.try_into().unwrap()))
}
pub fn u32le(d: &[u8], off: usize) -> Result<u32> {
    Ok(u32::from_le_bytes(slice(d, off, 4, "u32le")?.try_into().unwrap()))
}
pub fn u64le(d: &[u8], off: usize) -> Result<u64> {
    Ok(u64::from_le_bytes(slice(d, off, 8, "u64le")?.try_into().unwrap()))
}
pub fn u16be(d: &[u8], off: usize) -> Result<u16> {
    Ok(u16::from_be_bytes(slice(d, off, 2, "u16be")?.try_into().unwrap()))
}
pub fn u32be(d: &[u8], off: usize) -> Result<u32> {
    Ok(u32::from_be_bytes(slice(d, off, 4, "u32be")?.try_into().unwrap()))
}
pub fn u64be(d: &[u8], off: usize) -> Result<u64> {
    Ok(u64::from_be_bytes(slice(d, off, 8, "u64be")?.try_into().unwrap()))
}

/// Redondea hacia arriba a múltiplo de `a` (potencia de 2).
#[inline]
pub const fn align(x: u64, a: u64) -> u64 {
    (x + a - 1) & !(a - 1)
}

/// Texto ASCII terminado en cero.
pub fn cstr(b: &[u8]) -> String {
    let end = b.iter().position(|&c| c == 0).unwrap_or(b.len());
    String::from_utf8_lossy(&b[..end]).into_owned()
}
