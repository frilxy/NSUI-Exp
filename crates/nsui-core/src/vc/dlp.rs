//! Descarga Simple (Download Play) de la VC de NES/FDS (`GetDLPChild` de NSUI).
//! El CIA padre lleva un contenido 2 (CFA) con el CIA hijo dentro de su RomFS.
use super::{nes::patch_ctrl_layout, replace_at};
use crate::{
    assets::Assets,
    base::{parse_tid5, patch_tid, BaseCia},
    Error, Result,
};
use nsui_formats::{
    cia::Cia,
    ncch::Ncch,
    ncch_build::{build_ncch, NcchParts},
    romfs::list_files,
    romfs_build::{build_romfs, RomFsInput},
};

/// Copia el código de producto como `ReplaceByOffset` (o limpio, si no es «legacy»).
fn put_product(header: &mut [u8], code: &str, legacy: bool) {
    if !legacy {
        header[0x150..0x160].fill(0);
    }
    let b = code.as_bytes();
    header[0x150..0x150 + b.len().min(16)].copy_from_slice(&b[..b.len().min(16)]);
}

/// CIA hijo: la misma ROM y `config.ini` que el padre, el mismo ícono y el Title ID.
#[allow(clippy::too_many_arguments)]
pub fn child_cia(
    rom_bin: &[u8],
    config_ini: &str,
    width: u32,
    icon: &[u8],
    tid5: &str,
    product_code: &str,
    legacy: bool,
    famicom_banner: bool,
    menu_zh: bool,
    assets: &Assets,
) -> Result<Vec<u8>> {
    let mut b = BaseCia::open(assets.get("base_cia_nes_vc_dlp_child")?)?;
    if menu_zh { super::menu_zh::apply(&mut b); }
    b.set_romfs_file("rom/rom.bin", rom_bin.to_vec());
    b.set_romfs_file("config.ini", config_ini.as_bytes().to_vec());
    patch_ctrl_layout(&mut b, width)?;
    if famicom_banner {
        let mut code = b.exefs_section(".code").ok_or_else(|| Error::Invalid("la base hija no tiene code.bin".into()))?.to_vec();
        let rep = [46u8, 98, 99, 108, 105, 109, 0, 0, 0, 0];
        for o in [84178usize, 84217, 84242, 84281] {
            replace_at(&mut code, &rep, o);
        }
        b.set_exefs(".code", code)?;
    }
    b.set_exefs("icon", icon.to_vec())?;
    // NSUI no toca la copia del ExHeader en el descriptor de acceso (0x601) del hijo.
    let tid = parse_tid5(tid5)?;
    for o in [0x1C9usize, 0x201] {
        patch_tid(&mut b.exheader, o, &tid);
    }
    for o in [0x109usize, 0x119] {
        patch_tid(&mut b.header, o, &tid);
    }
    put_product(&mut b.header, product_code, legacy);
    b.build(0, 0)
}

/// Contenido 2 del padre: la CFA de la base con el CIA hijo renombrado al nuevo Title ID.
pub fn parent_cfa(parent_base: &[u8], child: &[u8], tid5: &str, product_code: &str, legacy: bool) -> Result<Vec<u8>> {
    let cia = Cia::parse(parent_base)?;
    let pos = cia.tmd.contents.iter().position(|c| c.index == 2).ok_or_else(|| Error::Invalid("la base de Descarga Simple no tiene el contenido 2".into()))?;
    let ncch = Ncch::parse(cia.content(pos)?)?;
    let mut header = ncch.header_bytes().to_vec();
    patch_tid(&mut header, 0x119, &parse_tid5(tid5)?);
    put_product(&mut header, product_code, legacy);
    let romfs = ncch.romfs()?.ok_or_else(|| Error::Invalid("la CFA de la base no tiene RomFS".into()))?;
    let name = format!("000400010{}00.cia", tid5.to_lowercase());
    let mut files: Vec<(String, Vec<u8>)> = list_files(romfs)?
        .into_iter()
        .filter(|f| !f.path.trim_start_matches('/').eq_ignore_ascii_case("00040001000d3700.cia"))
        .map(|f| (f.path, f.data.to_vec()))
        .collect();
    files.push((name, child.to_vec()));
    let input: Vec<RomFsInput> = files.iter().map(|(p, d)| RomFsInput { path: p.clone(), data: d }).collect();
    let romfs = build_romfs(&input)?;
    Ok(build_ncch(&NcchParts { header: &header, exheader: None, logo: None, plain: None, exefs: None, romfs: Some(&romfs) })?)
}
