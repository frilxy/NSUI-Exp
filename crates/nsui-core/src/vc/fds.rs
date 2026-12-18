//! Conversión de discos `.fds` al formato QD que usa la VC de Famicom Disk System
//! (`FDSFile`/`FDSDisk`/`FDSChunk` de NSUI, escrito igual byte por byte).
use crate::{Error, Result};

const SIDE: usize = 65500;

/// `frmFDSInject.fds_crc`.
pub fn fds_crc(data: &[u8]) -> u16 {
    let mut crc: u16 = 0x8000;
    for i in 0..data.len() + 2 {
        let b = if i < data.len() { data[i] as u32 } else { 0 };
        for j in 0..8 {
            let bit = (b >> j) & 1;
            let carry = crc & 1;
            crc = (crc >> 1) | ((bit as u16) << 15);
            if carry != 0 {
                crc ^= 0x8408;
            }
        }
    }
    crc
}

struct Reader<'a> {
    d: &'a [u8],
    pos: usize,
}

impl Reader<'_> {
    fn byte(&mut self) -> Option<u8> {
        let b = *self.d.get(self.pos)?;
        self.pos += 1;
        Some(b)
    }
    /// `BinaryReader.ReadBytes`: devuelve menos si se acaba el archivo.
    fn bytes(&mut self, n: usize) -> &[u8] {
        let end = (self.pos + n).min(self.d.len());
        let s = &self.d[self.pos..end];
        self.pos = end;
        s
    }
    fn u16(&mut self) -> Option<u16> {
        if self.pos + 2 > self.d.len() {
            return None;
        }
        let v = u16::from_le_bytes([self.d[self.pos], self.d[self.pos + 1]]);
        self.pos += 2;
        Some(v)
    }
}

struct Chunk {
    hidden: bool,
    number: u8,
    id: u8,
    name: Vec<u8>,
    address: u16,
    kind: u8,
    data: Vec<u8>,
}

impl Chunk {
    fn read(r: &mut Reader) -> Option<Chunk> {
        if r.byte()? != 3 {
            return None;
        }
        let number = r.byte()?;
        let id = r.byte()?;
        let name = r.bytes(8).to_vec();
        let address = r.u16()?;
        let count = r.u16()? as usize;
        let kind = r.byte()?;
        if r.byte()? != 4 {
            return None;
        }
        let data = r.bytes(count).to_vec();
        Some(Chunk { hidden: false, number, id, name, address, kind, data })
    }

    fn raw(&self) -> Vec<u8> {
        let mut v = vec![3, self.number, self.id];
        v.extend_from_slice(&self.name);
        v.extend_from_slice(&self.address.to_le_bytes());
        v.extend_from_slice(&(self.data.len() as u16).to_le_bytes());
        v.push(self.kind);
        let c = fds_crc(&v);
        v.extend_from_slice(&c.to_le_bytes());
        let mut block = vec![4u8];
        block.extend_from_slice(&self.data);
        let c = fds_crc(&block);
        v.extend_from_slice(&block);
        v.extend_from_slice(&c.to_le_bytes());
        v
    }
}

/// Convierte un `.fds` (con o sin cabecera `FDS\x1a`) al formato QD.
pub fn fds_to_qd(rom: &[u8]) -> Result<Vec<u8>> {
    let bad = |m: &str| Error::Invalid(format!("El disco FDS no es válido: {m}."));
    let mut r = Reader { d: rom, pos: 0 };
    let sides = if rom.len() >= 4 && &rom[..4] == b"FDS\x1a" {
        r.pos = 4;
        let n = r.byte().ok_or_else(|| bad("cabecera incompleta"))? as usize;
        r.bytes(11);
        n
    } else if rom.len() >= 4 && &rom[..4] == b"\x01*NI" {
        rom.len() / SIDE
    } else {
        return Err(bad("cabecera desconocida"));
    };
    if rom.len() - r.pos != sides * SIDE {
        return Err(bad("tamaño incorrecto"));
    }
    let mut out = Vec::new();
    for _ in 0..sides {
        let end = r.pos + SIDE;
        if r.byte() != Some(1) || r.bytes(14) != b"*NINTENDO-HVC*" {
            return Err(bad("código de verificación incorrecto"));
        }
        let header = r.bytes(41).to_vec();
        if r.byte() != Some(2) {
            return Err(bad("bloque 2 incorrecto"));
        }
        let mut chunks = Vec::new();
        let count = r.byte().ok_or_else(|| bad("disco incompleto"))?;
        for _ in 0..count {
            chunks.push(Chunk::read(&mut r).ok_or_else(|| bad("bloque de archivo incorrecto"))?);
        }
        if r.pos > end {
            return Err(bad("lado del disco demasiado largo"));
        }
        let mut pos = r.pos;
        while let Some(mut c) = Chunk::read(&mut r) {
            if r.pos > end {
                break;
            }
            c.hidden = true;
            chunks.push(c);
            pos = r.pos;
        }
        r.pos = pos;
        let extra = r.bytes(end - pos).to_vec();
        // Escritura (FDSDisk.Write).
        out.push(1);
        out.extend_from_slice(b"*NINTENDO-HVC*");
        out.extend_from_slice(&header);
        out.extend_from_slice(b"??");
        let visible = chunks.iter().filter(|c| !c.hidden).count() as u8;
        out.push(2);
        out.push(visible);
        out.extend_from_slice(&fds_crc(&[2, visible]).to_le_bytes());
        for c in &chunks {
            out.extend_from_slice(&c.raw());
        }
        out.extend_from_slice(&extra);
        r.pos = end;
    }
    Ok(out)
}
