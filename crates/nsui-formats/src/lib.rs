//! Formatos de 3DS para NSUI-Exp.
//!
//! Todo trabaja sobre `&[u8]`: sin acceso a disco ni a red, así compila igual a
//! WebAssembly (sitio web) y a nativo (Tauri / CLI).

pub mod bytes;
pub mod cia;
pub mod cia_build;
pub mod error;
pub mod exefs;
pub mod exefs_build;
pub mod lz;
pub mod ncch;
pub mod ncch_build;
pub mod banner_build;
pub mod lz11;
pub mod romfs;
pub mod romfs_build;
pub mod rsa;
pub mod smdh;
pub mod texture;

pub use error::{Error, Result};

/// SHA-256 de un bloque de bytes.
pub fn sha256(data: &[u8]) -> [u8; 32] {
    use sha2::{Digest, Sha256};
    let mut h = Sha256::new();
    h.update(data);
    h.finalize().into()
}

/// SHA-256 en hexadecimal (minúsculas).
pub fn sha256_hex(data: &[u8]) -> String {
    hex(&sha256(data))
}

pub fn hex(b: &[u8]) -> String {
    const D: &[u8; 16] = b"0123456789abcdef";
    let mut s = String::with_capacity(b.len() * 2);
    for &x in b {
        s.push(D[(x >> 4) as usize] as char);
        s.push(D[(x & 15) as usize] as char);
    }
    s
}
