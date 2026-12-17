//! NCCH (contenedor de aplicación: ExHeader, ExeFS, RomFS).
use crate::bytes::{cstr, slice, u16le, u32le, u64le};
use crate::{Error, Result};
use core::ops::Range;

pub const MEDIA_UNIT: usize = 0x200;

#[derive(Debug, Clone)]
pub struct NcchHeader {
    pub content_size: u32,
    pub partition_id: u64,
    pub maker_code: String,
    pub version: u16,
    pub program_id: u64,
    pub product_code: String,
    pub exheader_size: u32,
    pub flags: [u8; 8],
    pub plain_region: (u32, u32),
    pub logo_region: (u32, u32),
    pub exefs_region: (u32, u32),
    pub romfs_region: (u32, u32),
}

impl NcchHeader {
    pub fn parse(d: &[u8]) -> Result<Self> {
        let magic: [u8; 4] = slice(d, 0x100, 4, "NCCH")?.try_into().unwrap();
        if &magic != b"NCCH" {
            return Err(Error::BadMagic { what: "NCCH", found: magic });
        }
        Ok(Self {
            content_size: u32le(d, 0x104)?,
            partition_id: u64le(d, 0x108)?,
            maker_code: cstr(slice(d, 0x110, 2, "NCCH")?),
            version: u16le(d, 0x112)?,
            program_id: u64le(d, 0x118)?,
            product_code: cstr(slice(d, 0x150, 16, "NCCH")?),
            exheader_size: u32le(d, 0x180)?,
            flags: slice(d, 0x188, 8, "NCCH")?.try_into().unwrap(),
            plain_region: (u32le(d, 0x190)?, u32le(d, 0x194)?),
            logo_region: (u32le(d, 0x198)?, u32le(d, 0x19C)?),
            exefs_region: (u32le(d, 0x1A0)?, u32le(d, 0x1A4)?),
            romfs_region: (u32le(d, 0x1B0)?, u32le(d, 0x1B4)?),
        })
    }

    /// flags[7] bit 2: sin cifrado (NoCrypto).
    pub fn no_crypto(&self) -> bool {
        self.flags[7] & 0x04 != 0
    }
}

/// Opciones del ExHeader que nos importan.
#[derive(Debug, Clone)]
pub struct ExHeaderInfo {
    pub app_title: String,
    /// Bit 0 del byte de banderas: el `.code` del ExeFS va comprimido (BLZ).
    pub compressed_code: bool,
    pub sd_app: bool,
}

#[derive(Debug, Clone)]
pub struct Ncch<'a> {
    pub data: &'a [u8],
    pub header: NcchHeader,
    pub exheader: Option<ExHeaderInfo>,
}

fn region(r: (u32, u32)) -> Option<Range<usize>> {
    (r.1 > 0).then(|| {
        let start = r.0 as usize * MEDIA_UNIT;
        start..start + r.1 as usize * MEDIA_UNIT
    })
}

impl<'a> Ncch<'a> {
    pub fn parse(data: &'a [u8]) -> Result<Self> {
        let header = NcchHeader::parse(data)?;
        if !header.no_crypto() {
            return Err(Error::Invalid(
                "el NCCH está cifrado; NSUI-Exp solo trabaja con contenidos descifrados (NoCrypto)".into(),
            ));
        }
        let exheader = if header.exheader_size > 0 {
            let x = slice(data, 0x200, 0x400, "ExHeader")?;
            Some(ExHeaderInfo {
                app_title: cstr(&x[0..8]),
                compressed_code: x[0xD] & 1 != 0,
                sd_app: x[0xD] & 2 != 0,
            })
        } else {
            None
        };
        Ok(Self { data, header, exheader })
    }

    fn get(&self, r: Option<Range<usize>>, what: &'static str) -> Result<Option<&'a [u8]>> {
        match r {
            None => Ok(None),
            Some(r) => Ok(Some(slice(self.data, r.start, r.end - r.start, what)?)),
        }
    }

    pub fn header_bytes(&self) -> &'a [u8] {
        &self.data[..0x200]
    }
    pub fn exefs(&self) -> Result<Option<&'a [u8]>> {
        self.get(region(self.header.exefs_region), "ExeFS")
    }
    pub fn romfs(&self) -> Result<Option<&'a [u8]>> {
        self.get(region(self.header.romfs_region), "RomFS")
    }
    pub fn logo(&self) -> Result<Option<&'a [u8]>> {
        self.get(region(self.header.logo_region), "logo")
    }
    pub fn plain(&self) -> Result<Option<&'a [u8]>> {
        self.get(region(self.header.plain_region), "plain region")
    }
    pub fn exheader_bytes(&self) -> Result<Option<&'a [u8]>> {
        if self.header.exheader_size == 0 {
            return Ok(None);
        }
        Ok(Some(slice(self.data, 0x200, 0x800, "ExHeader")?))
    }
}
