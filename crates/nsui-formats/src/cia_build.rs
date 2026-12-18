//! Armado de un CIA a partir de un NCCH (contenido 0), igual que `makerom -f cia`.
use crate::bytes::{align, u16le, u64le};
use crate::ncch::{Ncch, MEDIA_UNIT};
use crate::rsa::sign_sha256_tpki;
use crate::{exefs::ExeFs, Error, Result};

const SIG_RSA2048_SHA256: u32 = 0x0001_0004;
const SIG_BLOCK: usize = 0x140; // tipo (4) + firma (0x100) + relleno (0x3C)
const TMD_ISSUER: &[u8] = b"Root-CA00000003-CP0000000b";
const TIK_ISSUER: &[u8] = b"Root-CA00000003-XS0000000c";

#[derive(Debug, Clone)]
pub struct CiaBuildOptions {
    /// Cadena de certificados (CA + XS + CP), 0xA00 bytes. Se toma de cualquier CIA base.
    pub cert_chain: Vec<u8>,
    /// Versión menor y micro (`-minor`, `-micro` de makerom). La mayor sale del ExHeader.
    pub minor: u8,
    pub micro: u8,
    /// makerom llena estos dos con valores aleatorios; aquí son explícitos (deterministas).
    pub title_key: [u8; 16],
    pub ticket_id: u64,
}

fn version(major: u16, minor: u8, micro: u8) -> u16 {
    ((major & 0x3F) << 10) | (((minor as u16) & 0x3F) << 4) | ((micro as u16) & 0xF)
}

/// Valores derivados del Title ID, para no depender de números aleatorios.
pub fn deterministic_ticket_fields(title_id: u64) -> ([u8; 16], u64) {
    let h = crate::sha256(&[b"NSUI-Exp ticket".as_slice(), &title_id.to_be_bytes()].concat());
    let key: [u8; 16] = h[..16].try_into().unwrap();
    let id = u64::from_be_bytes(h[16..24].try_into().unwrap()) & 0x0000_FFFF_FFFF_FFFF | 0x0004_0000_0000_0000;
    (key, id)
}

/// Arma un CIA con un solo contenido (NCCH sin cifrar).
pub fn build_cia(ncch_bytes: &[u8], opt: &CiaBuildOptions) -> Result<Vec<u8>> {
    build_cia_multi(ncch_bytes, &[], opt)
}

/// Como `makerom -content A:0:0x00 -content B:2:0x02`: el contenido 0 (CXI) y
/// otros contenidos extra (índice, NCCH/CFA). El id de cada contenido es su índice.
pub fn build_cia_multi(ncch_bytes: &[u8], extra: &[(u16, &[u8])], opt: &CiaBuildOptions) -> Result<Vec<u8>> {
    if opt.cert_chain.len() != 0xA00 {
        return Err(Error::Invalid(format!("cadena de certificados de tamaño inesperado: 0x{:X}", opt.cert_chain.len())));
    }
    let ncch = Ncch::parse(ncch_bytes)?;
    let title_id = ncch.header.partition_id; // makerom usa el Title ID de la cabecera NCCH
    let exh = ncch.exheader_bytes()?.ok_or_else(|| Error::Invalid("el NCCH no tiene ExHeader (CFA)".into()))?;
    let remaster = u16le(exh, 0x0E)?;
    let save_size = (u64le(exh, 0x1C0)? & 0xFFFF_FFFF) as u32;
    let ver = version(remaster, opt.minor, opt.micro);
    let content_size = align(ncch.header.content_size as u64 * MEDIA_UNIT as u64, 0x10) as usize;
    if content_size > ncch_bytes.len() + 0x10 {
        return Err(Error::Invalid("el NCCH es más corto de lo que indica su cabecera".into()));
    }
    let mut first = ncch_bytes[..content_size.min(ncch_bytes.len())].to_vec();
    first.resize(content_size, 0);
    // (índice, datos) de todos los contenidos, en orden.
    let mut parts: Vec<(u16, Vec<u8>)> = vec![(0, first)];
    for (idx, data) in extra {
        let n = Ncch::parse(data)?;
        let size = align(n.header.content_size as u64 * MEDIA_UNIT as u64, 0x10) as usize;
        let mut v = data[..size.min(data.len())].to_vec();
        v.resize(size, 0);
        parts.push((*idx, v));
    }
    let count = parts.len();

    // ---- TMD ----
    let mut tmd = vec![0u8; SIG_BLOCK + 0xC4 + 64 * 0x24 + 0x30 * count];
    {
        let rec = SIG_BLOCK + 0xC4 + 64 * 0x24;
        for (i, (idx, data)) in parts.iter().enumerate() {
            let r = rec + i * 0x30;
            tmd[r..r + 4].copy_from_slice(&(*idx as u32).to_be_bytes()); // content id
            tmd[r + 4..r + 6].copy_from_slice(&idx.to_be_bytes()); // index
            tmd[r + 6..r + 8].copy_from_slice(&0u16.to_be_bytes()); // tipo: sin cifrar
            tmd[r + 8..r + 16].copy_from_slice(&(data.len() as u64).to_be_bytes());
            tmd[r + 16..r + 48].copy_from_slice(&crate::sha256(data));
        }
        let info = SIG_BLOCK + 0xC4;
        tmd[info..info + 2].copy_from_slice(&0u16.to_be_bytes());
        tmd[info + 2..info + 4].copy_from_slice(&(count as u16).to_be_bytes());
        let rec_hash = crate::sha256(&tmd[rec..rec + 0x30 * count]);
        tmd[info + 4..info + 36].copy_from_slice(&rec_hash);
        let h = SIG_BLOCK;
        tmd[h..h + TMD_ISSUER.len()].copy_from_slice(TMD_ISSUER);
        tmd[h + 0x40] = 1; // versión de formato
        tmd[h + 0x4C..h + 0x54].copy_from_slice(&title_id.to_be_bytes());
        tmd[h + 0x54..h + 0x58].copy_from_slice(&0x40u32.to_be_bytes()); // tipo de título CTR
        tmd[h + 0x5A..h + 0x5E].copy_from_slice(&save_size.to_le_bytes());
        tmd[h + 0x9C..h + 0x9E].copy_from_slice(&ver.to_be_bytes());
        tmd[h + 0x9E..h + 0xA0].copy_from_slice(&(count as u16).to_be_bytes()); // número de contenidos
        let info_hash = crate::sha256(&tmd[info..info + 64 * 0x24]);
        tmd[h + 0xA4..h + 0xC4].copy_from_slice(&info_hash);
        tmd[..4].copy_from_slice(&SIG_RSA2048_SHA256.to_be_bytes());
        let sig = sign_sha256_tpki(&tmd[h..h + 0xC4]);
        tmd[4..4 + 0x100].copy_from_slice(&sig);
    }

    // ---- Ticket ----
    let mut tik = vec![0u8; SIG_BLOCK + 0x164 + 0x28 + 0x84];
    {
        let h = SIG_BLOCK;
        tik[h..h + TIK_ISSUER.len()].copy_from_slice(TIK_ISSUER);
        tik[h + 0x7C] = 1; // versión de formato
        tik[h + 0x7F..h + 0x8F].copy_from_slice(&opt.title_key);
        tik[h + 0x90..h + 0x98].copy_from_slice(&opt.ticket_id.to_be_bytes());
        tik[h + 0x9C..h + 0xA4].copy_from_slice(&title_id.to_be_bytes());
        tik[h + 0xA6..h + 0xA8].copy_from_slice(&ver.to_be_bytes());
        let ci = h + 0x164;
        let words: [u32; 10] = [0x0001_0014, 0x28 + 0x84, 0x14, 0x0001_0014, 0, 0x28, 1, 0x84, 0x84, 0x0003_0000];
        for (i, w) in words.iter().enumerate() {
            tik[ci + i * 4..ci + i * 4 + 4].copy_from_slice(&w.to_be_bytes());
        }
        let seg = ci + 0x28;
        tik[seg..seg + 4].copy_from_slice(&0u32.to_be_bytes()); // nivel 0
        for (idx, _) in &parts {
            tik[seg + 4 + (*idx as usize / 8)] |= 1 << (idx % 8); // contenidos presentes
        }
        tik[..4].copy_from_slice(&SIG_RSA2048_SHA256.to_be_bytes());
        let len = tik.len();
        let sig = sign_sha256_tpki(&tik[h..len]);
        tik[4..4 + 0x100].copy_from_slice(&sig);
    }

    // ---- Meta (lista de dependencias, versión del núcleo e ícono) ----
    let exefs = ncch.exefs()?.map(ExeFs::parse).transpose()?;
    let meta = match exefs.as_ref().and_then(|e| e.get("icon")) {
        Some(icon) => {
            let mut m = vec![0u8; 0x400 + icon.data.len()];
            m[..0x180].copy_from_slice(&exh[0x40..0x1C0]);
            m[0x300..0x304].copy_from_slice(&exh[0x208..0x20C]);
            m[0x400..].copy_from_slice(icon.data);
            m
        }
        None => Vec::new(),
    };

    // ---- Cabecera y ensamblado ----
    let mut hdr = vec![0u8; 0x2020];
    hdr[0..4].copy_from_slice(&0x2020u32.to_le_bytes());
    hdr[8..12].copy_from_slice(&(opt.cert_chain.len() as u32).to_le_bytes());
    hdr[12..16].copy_from_slice(&(tik.len() as u32).to_le_bytes());
    hdr[16..20].copy_from_slice(&(tmd.len() as u32).to_le_bytes());
    hdr[20..24].copy_from_slice(&(meta.len() as u32).to_le_bytes());
    let content: Vec<u8> = parts.iter().flat_map(|(_, d)| d.iter().copied()).collect();
    hdr[24..32].copy_from_slice(&(content.len() as u64).to_le_bytes());
    for (idx, _) in &parts {
        hdr[0x20 + *idx as usize / 8] |= 0x80 >> (idx % 8); // contenidos presentes
    }

    let a = |x: usize| align(x as u64, 0x40) as usize;
    let cert_off = a(hdr.len());
    let tik_off = a(cert_off + opt.cert_chain.len());
    let tmd_off = a(tik_off + tik.len());
    let content_off = a(tmd_off + tmd.len());
    let meta_off = a(content_off + content.len());
    let total = if meta.is_empty() { content_off + content.len() } else { meta_off + meta.len() };
    let mut out = vec![0u8; total];
    out[..hdr.len()].copy_from_slice(&hdr);
    out[cert_off..cert_off + opt.cert_chain.len()].copy_from_slice(&opt.cert_chain);
    out[tik_off..tik_off + tik.len()].copy_from_slice(&tik);
    out[tmd_off..tmd_off + tmd.len()].copy_from_slice(&tmd);
    out[content_off..content_off + content.len()].copy_from_slice(&content);
    if !meta.is_empty() {
        out[meta_off..meta_off + meta.len()].copy_from_slice(&meta);
    }
    Ok(out)
}

/// Pone en cero el ticket (salvo el Title ID), igual que el oráculo, para comparar CIAs.
pub fn normalize_cia(cia: &[u8]) -> Vec<u8> {
    let mut c = cia.to_vec();
    let hdr = u32::from_le_bytes(c[0..4].try_into().unwrap()) as u64;
    let cert = u32::from_le_bytes(c[8..12].try_into().unwrap()) as u64;
    let tik = u32::from_le_bytes(c[12..16].try_into().unwrap()) as usize;
    let off = (align(hdr, 64) + align(cert, 64)) as usize;
    if tik == 0 || off + tik > c.len() {
        return c;
    }
    let body = off + 0x140;
    let tid: [u8; 8] = c[body + 0x9C..body + 0xA4].try_into().unwrap();
    c[off..off + tik].fill(0);
    c[body + 0x9C..body + 0xA4].copy_from_slice(&tid);
    c
}
