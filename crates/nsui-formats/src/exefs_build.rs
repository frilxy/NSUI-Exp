//! Armado de ExeFS igual que `3dstool -ctf exefs --header plantilla.bin`.
//!
//! 3dstool parte de la cabecera de la base: conserva los nombres y el orden de las
//! secciones, y reescribe offset, tamaño y SHA-256 de cada una. Cada archivo se
//! alinea a 0x200. El `.code` va sin comprimir (NSUI no usa la opción de compresión).
use crate::{Error, Result};

const BLOCK: usize = 0x200;

/// `template`: cabecera ExeFS de 0x200 bytes. `sections`: (nombre, datos) por nombre.
pub fn build_exefs(template: &[u8], sections: &[(&str, &[u8])]) -> Result<Vec<u8>> {
    if template.len() < BLOCK {
        return Err(Error::Invalid("plantilla de ExeFS demasiado corta".into()));
    }
    let mut hdr = template[..BLOCK].to_vec();
    let mut out = vec![0u8; BLOCK];
    for i in 0..8 {
        let name_bytes = &hdr[i * 0x10..i * 0x10 + 8];
        let end = name_bytes.iter().position(|&b| b == 0).unwrap_or(8);
        let name = String::from_utf8_lossy(&name_bytes[..end]).into_owned();
        if name.is_empty() {
            continue;
        }
        let data = sections
            .iter()
            .find(|(n, _)| *n == name)
            .map(|(_, d)| *d)
            .ok_or_else(|| Error::Invalid(format!("falta la sección '{name}' del ExeFS")))?;
        let offset = (out.len() - BLOCK) as u32;
        hdr[i * 0x10 + 8..i * 0x10 + 12].copy_from_slice(&offset.to_le_bytes());
        hdr[i * 0x10 + 12..i * 0x10 + 16].copy_from_slice(&(data.len() as u32).to_le_bytes());
        let h = 0x100 + (7 - i) * 0x20;
        hdr[h..h + 0x20].copy_from_slice(&crate::sha256(data));
        out.extend_from_slice(data);
        let padded = (out.len() + BLOCK - 1) / BLOCK * BLOCK;
        out.resize(padded, 0);
    }
    out[..BLOCK].copy_from_slice(&hdr);
    Ok(out)
}
