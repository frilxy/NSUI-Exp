//! CIA (CTR Importable Archive): cabecera, cadena de certificados, ticket, TMD,
//! contenidos y bloque meta.
use crate::bytes::{align, cstr, slice, u16be, u16le, u32be, u32le, u64be, u64le};
use crate::{Error, Result};
use core::ops::Range;

/// Tamaño de firma + relleno según el tipo de firma de Nintendo.
pub fn signature_block_len(sig_type: u32) -> Result<usize> {
    let (sig, pad) = match sig_type {
        0x10000 | 0x10003 => (0x200, 0x3C), // RSA-4096
        0x10001 | 0x10004 => (0x100, 0x3C), // RSA-2048
        0x10002 | 0x10005 => (0x3C, 0x40),  // ECDSA
        other => return Err(Error::Invalid(format!("tipo de firma desconocido 0x{other:X}"))),
    };
    Ok(4 + sig + pad)
}

#[derive(Debug, Clone)]
pub struct CiaHeader {
    pub header_size: u32,
    pub kind: u16,
    pub version: u16,
    pub cert_size: u32,
    pub ticket_size: u32,
    pub tmd_size: u32,
    pub meta_size: u32,
    pub content_size: u64,
    pub content_index: Vec<u8>,
}

impl CiaHeader {
    pub fn parse(d: &[u8]) -> Result<Self> {
        Ok(Self {
            header_size: u32le(d, 0)?,
            kind: u16le(d, 4)?,
            version: u16le(d, 6)?,
            cert_size: u32le(d, 8)?,
            ticket_size: u32le(d, 0xC)?,
            tmd_size: u32le(d, 0x10)?,
            meta_size: u32le(d, 0x14)?,
            content_size: u64le(d, 0x18)?,
            content_index: slice(d, 0x20, 0x2000, "índice de contenidos CIA")?.to_vec(),
        })
    }

    /// ¿Está presente el contenido con índice `i` en el CIA?
    pub fn has_content(&self, i: u16) -> bool {
        let byte = self.content_index.get(i as usize / 8).copied().unwrap_or(0);
        byte & (0x80 >> (i % 8)) != 0
    }
}

#[derive(Debug, Clone)]
pub struct Ticket {
    pub sig_type: u32,
    pub issuer: String,
    pub title_key: [u8; 16],
    pub ticket_id: u64,
    pub console_id: u32,
    pub title_id: u64,
}

impl Ticket {
    pub fn parse(d: &[u8]) -> Result<Self> {
        let sig_type = u32be(d, 0)?;
        let b = signature_block_len(sig_type)?;
        Ok(Self {
            sig_type,
            issuer: cstr(slice(d, b, 0x40, "ticket")?),
            title_key: slice(d, b + 0x7F, 16, "ticket")?.try_into().unwrap(),
            ticket_id: u64be(d, b + 0x90)?,
            console_id: u32be(d, b + 0x98)?,
            title_id: u64be(d, b + 0x9C)?,
        })
    }
}

#[derive(Debug, Clone)]
pub struct ContentChunk {
    pub id: u32,
    pub index: u16,
    pub kind: u16,
    pub size: u64,
    pub hash: [u8; 32],
}

impl ContentChunk {
    /// Bit 0 del tipo: contenido cifrado con la title key.
    pub fn encrypted(&self) -> bool {
        self.kind & 1 != 0
    }
}

#[derive(Debug, Clone)]
pub struct Tmd {
    pub sig_type: u32,
    pub issuer: String,
    pub title_id: u64,
    pub save_data_size: u32,
    pub title_version: u16,
    pub contents: Vec<ContentChunk>,
}

impl Tmd {
    pub fn parse(d: &[u8]) -> Result<Self> {
        let sig_type = u32be(d, 0)?;
        let h = signature_block_len(sig_type)?;
        let count = u16be(d, h + 0x9E)? as usize;
        let chunks = h + 0xC4 + 64 * 0x24;
        let mut contents = Vec::with_capacity(count);
        for i in 0..count {
            let o = chunks + i * 0x30;
            contents.push(ContentChunk {
                id: u32be(d, o)?,
                index: u16be(d, o + 4)?,
                kind: u16be(d, o + 6)?,
                size: u64be(d, o + 8)?,
                hash: slice(d, o + 0x10, 32, "TMD")?.try_into().unwrap(),
            });
        }
        Ok(Self {
            sig_type,
            issuer: cstr(slice(d, h, 0x40, "TMD")?),
            title_id: u64be(d, h + 0x4C)?,
            save_data_size: u32le(d, h + 0x5A)?,
            title_version: u16be(d, h + 0x9C)?,
            contents,
        })
    }
}

/// CIA abierto sobre un búfer en memoria (sin copias).
#[derive(Debug, Clone)]
pub struct Cia<'a> {
    pub data: &'a [u8],
    pub header: CiaHeader,
    pub cert_range: Range<usize>,
    pub ticket_range: Range<usize>,
    pub tmd_range: Range<usize>,
    pub content_range: Range<usize>,
    pub meta_range: Option<Range<usize>>,
    pub ticket: Ticket,
    pub tmd: Tmd,
    /// Rango de cada contenido dentro del CIA, en el orden del TMD.
    pub content_ranges: Vec<Range<usize>>,
}

impl<'a> Cia<'a> {
    pub fn parse(data: &'a [u8]) -> Result<Self> {
        let header = CiaHeader::parse(data)?;
        let a = |x: u64| align(x, 64) as usize;
        let cert = a(header.header_size as u64);
        let ticket = cert + a(header.cert_size as u64);
        let tmd = ticket + a(header.ticket_size as u64);
        let content = tmd + a(header.tmd_size as u64);
        let meta = content + a(header.content_size);
        let r = |start: usize, len: usize, what: &'static str| -> Result<Range<usize>> {
            slice(data, start, len, what)?;
            Ok(start..start + len)
        };
        let cert_range = r(cert, header.cert_size as usize, "certificados CIA")?;
        let ticket_range = r(ticket, header.ticket_size as usize, "ticket CIA")?;
        let tmd_range = r(tmd, header.tmd_size as usize, "TMD CIA")?;
        let content_range = r(content, header.content_size as usize, "contenidos CIA")?;
        let meta_range = if header.meta_size > 0 {
            Some(r(meta, header.meta_size as usize, "meta CIA")?)
        } else {
            None
        };
        let ticket_p = Ticket::parse(&data[ticket_range.clone()])?;
        let tmd_p = Tmd::parse(&data[tmd_range.clone()])?;
        let mut content_ranges = Vec::new();
        let mut off = content;
        for c in &tmd_p.contents {
            if !header.has_content(c.index) {
                continue;
            }
            content_ranges.push(r(off, c.size as usize, "contenido CIA")?);
            off += align(c.size, 64) as usize;
        }
        Ok(Self {
            data,
            header,
            cert_range,
            ticket_range,
            tmd_range,
            content_range,
            meta_range,
            ticket: ticket_p,
            tmd: tmd_p,
            content_ranges,
        })
    }

    /// Bytes del contenido `n` (en orden del TMD). Error si está cifrado.
    pub fn content(&self, n: usize) -> Result<&'a [u8]> {
        let chunk = self.tmd.contents.get(n).ok_or_else(|| Error::Invalid(format!("no existe el contenido {n}")))?;
        if chunk.encrypted() {
            return Err(Error::Invalid(format!(
                "el contenido {n} está cifrado con la title key; NSUI-Exp solo trabaja con CIAs sin cifrar"
            )));
        }
        let range = self.content_ranges.get(n).ok_or_else(|| Error::Invalid(format!("contenido {n} ausente")))?;
        Ok(&self.data[range.clone()])
    }

    /// Verifica el SHA-256 de cada contenido contra el TMD.
    pub fn verify_contents(&self) -> Result<()> {
        for (n, chunk) in self.tmd.contents.iter().enumerate() {
            if chunk.encrypted() || n >= self.content_ranges.len() {
                continue;
            }
            if crate::sha256(self.content(n)?) != chunk.hash {
                return Err(Error::HashMismatch("contenido del CIA (TMD)"));
            }
        }
        Ok(())
    }

    /// SMDH guardado en el bloque meta (copia del ícono), si existe.
    pub fn meta_icon(&self) -> Option<&'a [u8]> {
        let m = self.meta_range.clone()?;
        let d = &self.data[m];
        (d.len() >= 0x400 + 0x36C0).then(|| &d[0x400..0x400 + 0x36C0])
    }
}
