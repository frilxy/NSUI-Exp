//! RomFS (IVFC nivel 3): árbol de directorios y archivos.
use crate::bytes::{align, slice, u32le, u64le};
use crate::{Error, Result};

const NONE: u32 = 0xFFFF_FFFF;

#[derive(Debug, Clone)]
pub struct RomFsFile<'a> {
    /// Ruta con "/" como separador, sin "/" inicial.
    pub path: String,
    pub data: &'a [u8],
}

/// Devuelve el inicio del nivel 3 dentro del RomFS (con cabecera IVFC).
pub fn level3_offset(d: &[u8]) -> Result<usize> {
    let magic: [u8; 4] = slice(d, 0, 4, "IVFC")?.try_into().unwrap();
    if &magic != b"IVFC" {
        return Err(Error::BadMagic { what: "IVFC", found: magic });
    }
    let master_hash = u32le(d, 0x08)? as u64;
    let l3_block_log2 = u32le(d, 0x4C)?;
    if l3_block_log2 > 24 {
        return Err(Error::Invalid("IVFC: tamaño de bloque inválido".into()));
    }
    Ok(align(0x60 + master_hash, 1u64 << l3_block_log2) as usize)
}

fn utf16_name(b: &[u8]) -> String {
    let u: Vec<u16> = b.chunks_exact(2).map(|c| u16::from_le_bytes([c[0], c[1]])).collect();
    String::from_utf16_lossy(&u)
}

/// Lista todos los archivos del RomFS (se acepta el RomFS con o sin cabecera IVFC).
pub fn list_files(romfs: &[u8]) -> Result<Vec<RomFsFile<'_>>> {
    let l3 = if romfs.starts_with(b"IVFC") { &romfs[level3_offset(romfs)?..] } else { romfs };
    let dir_meta_off = u32le(l3, 0x0C)? as usize;
    let dir_meta_len = u32le(l3, 0x10)? as usize;
    let file_meta_off = u32le(l3, 0x1C)? as usize;
    let file_meta_len = u32le(l3, 0x20)? as usize;
    let data_off = u32le(l3, 0x24)? as usize;
    let dirs = slice(l3, dir_meta_off, dir_meta_len, "RomFS dir meta")?;
    let files = slice(l3, file_meta_off, file_meta_len, "RomFS file meta")?;
    let mut out = Vec::new();
    // Recorrido iterativo para no depender de la profundidad del árbol.
    let mut stack: Vec<(u32, String)> = vec![(0, String::new())];
    let mut guard = 0usize;
    while let Some((dir, prefix)) = stack.pop() {
        guard += 1;
        if guard > 1_000_000 {
            return Err(Error::Invalid("RomFS: ciclo en directorios".into()));
        }
        let d = dir as usize;
        let mut f = u32le(dirs, d + 0x0C)?;
        while f != NONE {
            let fo = f as usize;
            let off = u64le(files, fo + 0x08)? as usize;
            let len = u64le(files, fo + 0x10)? as usize;
            let nlen = u32le(files, fo + 0x1C)? as usize;
            let name = utf16_name(slice(files, fo + 0x20, nlen, "RomFS nombre")?);
            out.push(RomFsFile {
                path: format!("{prefix}{name}"),
                data: slice(l3, data_off + off, len, "RomFS datos")?,
            });
            f = u32le(files, fo + 0x04)?;
        }
        let mut c = u32le(dirs, d + 0x08)?;
        while c != NONE {
            let co = c as usize;
            let nlen = u32le(dirs, co + 0x14)? as usize;
            let name = utf16_name(slice(dirs, co + 0x18, nlen, "RomFS nombre")?);
            stack.push((c, format!("{prefix}{name}/")));
            c = u32le(dirs, co + 0x04)?;
        }
    }
    out.sort_by(|a, b| a.path.cmp(&b.path));
    Ok(out)
}
