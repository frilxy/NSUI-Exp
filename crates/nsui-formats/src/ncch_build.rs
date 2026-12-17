//! Armado de NCCH (CXI) sin cifrar, igual que `3dstool -ctf cxi`.
//!
//! Orden: cabecera, ExHeader (0x800), logo, región plana, ExeFS, RomFS. Cada región
//! se alinea a la unidad de medios; ExeFS y RomFS a 0x1000 cuando la plantilla ya
//! venía alineada así. Los offsets, tamaños y hashes se recalculan.
use crate::bytes::{align, u32le};
use crate::{Error, Result};

#[derive(Default)]
pub struct NcchParts<'a> {
    /// Cabecera NCCH de 0x200 bytes que sirve de plantilla.
    pub header: &'a [u8],
    /// ExHeader + descriptor de acceso (0x800 bytes).
    pub exheader: Option<&'a [u8]>,
    pub logo: Option<&'a [u8]>,
    pub plain: Option<&'a [u8]>,
    pub exefs: Option<&'a [u8]>,
    pub romfs: Option<&'a [u8]>,
}

fn put32(h: &mut [u8], off: usize, v: u32) {
    h[off..off + 4].copy_from_slice(&v.to_le_bytes());
}

pub fn build_ncch(p: &NcchParts) -> Result<Vec<u8>> {
    if p.header.len() < 0x200 || &p.header[0x100..0x104] != b"NCCH" {
        return Err(Error::Invalid("plantilla de cabecera NCCH inválida".into()));
    }
    let mut h = p.header[..0x200].to_vec();
    h[0x188 + 7] |= 0x04; // NoCrypto
    let mu = 1usize << (h[0x188 + 6] as u32 + 9);
    let tpl_content = u32le(&h, 0x104)?;
    let tpl_romfs_off = u32le(&h, 0x1B0)?;
    let tpl_romfs_size = u32le(&h, 0x1B4)?;
    let block_align = tpl_content % 8 == 0 && tpl_romfs_off % 8 == 0 && tpl_romfs_size % 8 == 0;
    let late_align = if block_align { 0x1000 } else { mu };

    let mut out = vec![0u8; 0x200];
    let content_units = |out: &mut Vec<u8>, a: usize, h: &mut [u8]| {
        let n = align(out.len() as u64, a as u64) as usize;
        out.resize(n, 0);
        put32(h, 0x104, (n / mu) as u32);
        (n / mu) as u32
    };

    // ExHeader
    match p.exheader {
        Some(x) if x.len() >= 0x800 => {
            put32(&mut h, 0x180, 0x400);
            h[0x160..0x180].copy_from_slice(&crate::sha256(&x[..0x400]));
            out.extend_from_slice(&x[..0x800]);
        }
        _ => {
            put32(&mut h, 0x180, 0);
            h[0x160..0x180].fill(0);
        }
    }
    let mut cur = content_units(&mut out, mu, &mut h);

    // Logo
    match p.logo {
        Some(l) => {
            let size = align(l.len() as u64, mu as u64) as usize;
            let mut buf = l.to_vec();
            buf.resize(size, 0);
            put32(&mut h, 0x198, cur);
            put32(&mut h, 0x19C, (size / mu) as u32);
            h[0x130..0x150].copy_from_slice(&crate::sha256(&buf));
            out.extend_from_slice(&buf);
        }
        None => {
            put32(&mut h, 0x198, 0);
            put32(&mut h, 0x19C, 0);
            h[0x130..0x150].fill(0);
        }
    }
    cur = content_units(&mut out, mu, &mut h);

    // Región plana
    match p.plain {
        Some(pl) => {
            put32(&mut h, 0x190, cur);
            put32(&mut h, 0x194, (align(pl.len() as u64, mu as u64) as usize / mu) as u32);
            out.extend_from_slice(pl);
        }
        None => {
            put32(&mut h, 0x190, 0);
            put32(&mut h, 0x194, 0);
        }
    }
    cur = content_units(&mut out, mu, &mut h);

    // ExeFS
    match p.exefs {
        Some(e) => {
            let sb = align(0x200, mu as u64) as usize;
            if e.len() < sb {
                return Err(Error::Invalid("ExeFS demasiado corto".into()));
            }
            put32(&mut h, 0x1A0, cur);
            put32(&mut h, 0x1A4, (align(e.len() as u64, mu as u64) as usize / mu) as u32);
            put32(&mut h, 0x1A8, (sb / mu) as u32);
            h[0x1C0..0x1E0].copy_from_slice(&crate::sha256(&e[..sb]));
            out.extend_from_slice(e);
        }
        None => {
            for o in [0x1A0, 0x1A4, 0x1A8] {
                put32(&mut h, o, 0);
            }
            h[0x1C0..0x1E0].fill(0);
        }
    }
    cur = content_units(&mut out, late_align, &mut h);

    // RomFS
    match p.romfs {
        Some(r) => {
            if !r.starts_with(b"IVFC") {
                return Err(Error::Invalid("el RomFS no empieza con IVFC".into()));
            }
            let level0 = u32le(r, 0x08)? as u64;
            let sb = align(align(0x5C, 0x20) + level0, mu as u64) as usize;
            if r.len() < sb {
                return Err(Error::Invalid("RomFS demasiado corto".into()));
            }
            put32(&mut h, 0x1B8, (sb / mu) as u32);
            h[0x1E0..0x200].copy_from_slice(&crate::sha256(&r[..sb]));
            put32(&mut h, 0x1B0, cur);
            put32(&mut h, 0x1B4, (align(r.len() as u64, mu as u64) as usize / mu) as u32);
            out.extend_from_slice(r);
        }
        None => {
            for o in [0x1B0, 0x1B4, 0x1B8] {
                put32(&mut h, o, 0);
            }
            h[0x1E0..0x200].fill(0);
        }
    }
    content_units(&mut out, late_align, &mut h);
    out[..0x200].copy_from_slice(&h);
    Ok(out)
}
