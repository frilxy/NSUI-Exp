//! Una base CIA abierta en memoria: lo que NSUI sacaba con ctrtool + 3dstool
//! (`HeaderNCCH0.bin`, `DecryptedExHeader.bin`, `ExtractedExeFS/`,
//! `ExtractedRomFS/`, ...) y que después volvía a armar con 3dstool + makerom.
use crate::{Error, Result};
use nsui_formats::{
    cia::Cia,
    cia_build::{deterministic_ticket_fields, CiaBuildOptions},
    exefs::ExeFs,
    exefs_build::build_exefs,
    ncch::Ncch,
    ncch_build::{build_ncch, NcchParts},
    romfs,
    romfs_build::{build_romfs, RomFsInput},
};

#[derive(Clone)]
pub struct BaseCia {
    pub cert_chain: Vec<u8>,
    pub header: Vec<u8>,
    pub exheader: Vec<u8>,
    pub logo: Option<Vec<u8>>,
    pub plain: Option<Vec<u8>>,
    pub exefs_header: Vec<u8>,
    /// Secciones del ExeFS en el orden de la base (`.code`, `icon`, `banner`, `logo`...).
    pub exefs: Vec<(String, Vec<u8>)>,
    /// `None` si la base no trae RomFS.
    pub romfs: Option<Vec<(String, Vec<u8>)>>,
}

impl BaseCia {
    pub fn open(data: &[u8]) -> Result<Self> {
        let cia = Cia::parse(data)?;
        let ncch = Ncch::parse(cia.content(0)?)?;
        if !ncch.header.no_crypto() {
            return Err(Error::Invalid("la base está cifrada; NSUI-Exp solo usa bases descifradas".into()));
        }
        let exefs_raw = ncch.exefs()?.ok_or_else(|| Error::Invalid("la base no tiene ExeFS".into()))?;
        let exefs = ExeFs::parse(exefs_raw)?;
        let romfs = match ncch.romfs()? {
            Some(r) => Some(romfs::list_files(r)?.into_iter().map(|f| (f.path, f.data.to_vec())).collect()),
            None => None,
        };
        Ok(Self {
            cert_chain: data[cia.cert_range.clone()].to_vec(),
            header: ncch.header_bytes().to_vec(),
            exheader: ncch.exheader_bytes()?.ok_or_else(|| Error::Invalid("la base no tiene ExHeader".into()))?.to_vec(),
            logo: ncch.logo()?.map(|x| x.to_vec()),
            plain: ncch.plain()?.map(|x| x.to_vec()),
            exefs_header: exefs.header.to_vec(),
            exefs: exefs.entries.iter().map(|e| (e.name.clone(), e.data.to_vec())).collect(),
            romfs,
        })
    }

    pub fn exefs_section(&self, name: &str) -> Option<&[u8]> {
        self.exefs.iter().find(|(n, _)| n == name).map(|(_, d)| d.as_slice())
    }

    /// Reemplaza una sección del ExeFS (como sobrescribir `code.bin`, `icon.icn`...).
    pub fn set_exefs(&mut self, name: &str, data: Vec<u8>) -> Result<()> {
        match self.exefs.iter_mut().find(|(n, _)| n == name) {
            Some(s) => {
                s.1 = data;
                Ok(())
            }
            None => Err(Error::Invalid(format!("la base no tiene la sección «{name}» en el ExeFS"))),
        }
    }

    /// Contenido de un archivo del RomFS (ruta con "/").
    pub fn romfs_file(&self, path: &str) -> Option<&[u8]> {
        let path = path.trim_start_matches('/');
        self.romfs.as_ref()?.iter().find(|(p, _)| p.trim_start_matches('/') == path).map(|(_, d)| d.as_slice())
    }

    /// Como [`romfs_file`], pero con error en español si falta.
    pub fn need_romfs_file(&self, path: &str) -> Result<Vec<u8>> {
        self.romfs_file(path).map(|d| d.to_vec()).ok_or_else(|| Error::Invalid(format!("la base no tiene «{path}» en el RomFS")))
    }

    /// Agrega o reemplaza un archivo del RomFS (ruta con "/").
    pub fn set_romfs_file(&mut self, path: &str, data: Vec<u8>) {
        let files = self.romfs.get_or_insert_with(Vec::new);
        let bare = path.trim_start_matches('/');
        match files.iter_mut().find(|(p, _)| p.trim_start_matches('/') == bare) {
            Some(f) => f.1 = data,
            None => files.push((path.to_string(), data)),
        }
    }

    /// Quita un archivo del RomFS (si existe).
    pub fn remove_romfs_file(&mut self, path: &str) {
        let bare = path.trim_start_matches('/');
        if let Some(files) = self.romfs.as_mut() {
            files.retain(|(p, _)| p.trim_start_matches('/') != bare);
        }
    }

    /// Escribe el Title ID corto (5 dígitos hex, p. ej. `1A001`) en el ExHeader y
    /// en la cabecera NCCH, igual que NSUI (deja intacto el nibble bajo original).
    pub fn set_title_id(&mut self, tid5: &str) -> Result<()> {
        let tid = parse_tid5(tid5)?;
        for &o in &[0x1C9usize, 0x201, 0x601] {
            patch_tid(&mut self.exheader, o, &tid);
        }
        for &o in &[0x109usize, 0x119] {
            patch_tid(&mut self.header, o, &tid);
        }
        Ok(())
    }

    /// Escribe el código de producto en la cabecera NCCH (0x150, 16 bytes).
    ///
    /// `legacy = true` imita a NSUI: copia el texto encima sin borrar lo que
    /// había (por eso salían cosas como `AGB-P-NSA63DS`). Con `false` el resto
    /// del campo queda en ceros.
    pub fn set_product_code(&mut self, code: &str, legacy: bool) -> Result<()> {
        let b = code.as_bytes();
        if b.len() > 16 || !b.iter().all(|c| c.is_ascii_graphic()) {
            return Err(Error::Invalid(format!("código de producto no válido: {code}")));
        }
        let field = &mut self.header[0x150..0x160];
        if !legacy {
            field.fill(0);
        }
        field[..b.len()].copy_from_slice(b);
        Ok(())
    }

    /// Arma el CIA final (3dstool -ctf romfs/exefs/cxi + makerom -f cia).
    pub fn build(&self, minor: u8, micro: u8) -> Result<Vec<u8>> {
        self.build_with(minor, micro, &[])
    }

    /// Arma el CIA con contenidos extra (índice, CFA), como el de Descarga Simple.
    pub fn build_with(&self, minor: u8, micro: u8, extra: &[(u16, &[u8])]) -> Result<Vec<u8>> {
        let romfs = match &self.romfs {
            Some(files) => {
                let input: Vec<RomFsInput> = files.iter().map(|(p, d)| RomFsInput { path: p.clone(), data: d }).collect();
                Some(build_romfs(&input)?)
            }
            None => None,
        };
        let sections: Vec<(&str, &[u8])> = self.exefs.iter().map(|(n, d)| (n.as_str(), d.as_slice())).collect();
        let exefs = build_exefs(&self.exefs_header, &sections)?;
        let ncch = build_ncch(&NcchParts {
            header: &self.header,
            exheader: Some(&self.exheader),
            logo: self.logo.as_deref(),
            plain: self.plain.as_deref(),
            exefs: Some(&exefs),
            romfs: romfs.as_deref(),
        })?;
        let title_id = u64::from_le_bytes(self.header[0x108..0x110].try_into().unwrap());
        let (title_key, ticket_id) = deterministic_ticket_fields(title_id);
        let opt = CiaBuildOptions { cert_chain: self.cert_chain.clone(), minor, micro, title_key, ticket_id };
        Ok(nsui_formats::cia_build::build_cia_multi(&ncch, extra, &opt)?)
    }
}

pub(crate) fn parse_tid5(t: &str) -> Result<[u8; 3]> {
    let t = t.trim();
    if t.len() != 5 || !t.chars().all(|c| c.is_ascii_hexdigit()) {
        return Err(Error::Invalid(format!("Title ID no válido: «{t}» (deben ser 5 dígitos hexadecimales)")));
    }
    let v = u32::from_str_radix(t, 16).unwrap();
    // "0" + tid → 3 bytes big endian, invertidos (little endian).
    Ok([(v & 0xFF) as u8, ((v >> 8) & 0xFF) as u8, ((v >> 16) & 0xFF) as u8])
}

pub(crate) fn patch_tid(buf: &mut [u8], off: usize, tid: &[u8; 3]) {
    // NSUI: escribe los 3 bytes y luego hace `&= 0x0F` sobre el tercero.
    buf[off..off + 3].copy_from_slice(tid);
    buf[off + 2] &= 0x0F;
}
