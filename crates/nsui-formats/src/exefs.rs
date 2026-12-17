//! ExeFS: hasta 10 archivos (.code, icon, banner, logo) con sus SHA-256.
use crate::bytes::{cstr, slice, u32le};
use crate::{Error, Result};

#[derive(Debug, Clone)]
pub struct ExeFsEntry<'a> {
    pub name: String,
    pub offset: u32,
    pub data: &'a [u8],
    pub hash: [u8; 32],
}

#[derive(Debug, Clone)]
pub struct ExeFs<'a> {
    pub header: &'a [u8],
    pub entries: Vec<ExeFsEntry<'a>>,
}

impl<'a> ExeFs<'a> {
    pub fn parse(d: &'a [u8]) -> Result<Self> {
        let header = slice(d, 0, 0x200, "cabecera ExeFS")?;
        let mut entries = Vec::new();
        for i in 0..10 {
            let o = i * 0x10;
            let name = cstr(&header[o..o + 8]);
            let offset = u32le(header, o + 8)?;
            let size = u32le(header, o + 12)? as usize;
            if name.is_empty() || size == 0 {
                continue;
            }
            let data = slice(d, 0x200 + offset as usize, size, "archivo ExeFS")?;
            let h = 0xC0 + (9 - i) * 0x20;
            entries.push(ExeFsEntry { name, offset, data, hash: header[h..h + 32].try_into().unwrap() });
        }
        Ok(Self { header, entries })
    }

    pub fn get(&self, name: &str) -> Option<&ExeFsEntry<'a>> {
        self.entries.iter().find(|e| e.name == name)
    }

    pub fn verify(&self) -> Result<()> {
        for e in &self.entries {
            if crate::sha256(e.data) != e.hash {
                return Err(Error::HashMismatch("archivo del ExeFS"));
            }
        }
        Ok(())
    }
}
