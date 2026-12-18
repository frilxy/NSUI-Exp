//! Extrae las partes de un CIA a una carpeta (como hacía NSUI con ctrtool + 3dstool).
//! Uso: cargo run --release --example extract -- juego.cia carpeta
use nsui_formats::{cia::Cia, exefs::ExeFs, ncch::Ncch, romfs};
use std::{fs, path::Path};
fn main() -> Result<(), Box<dyn std::error::Error>> {
    let a: Vec<String> = std::env::args().collect();
    let data = fs::read(&a[1])?;
    let out = Path::new(&a[2]);
    fs::create_dir_all(out.join("exefs"))?;
    fs::create_dir_all(out.join("romfs"))?;
    let cia = Cia::parse(&data)?;
    let ncch = Ncch::parse(cia.content(0)?)?;
    fs::write(out.join("HeaderNCCH0.bin"), ncch.header_bytes())?;
    if let Some(x) = ncch.exheader_bytes()? { fs::write(out.join("DecryptedExHeader.bin"), x)?; }
    if let Some(x) = ncch.logo()? { fs::write(out.join("LogoLZ.bin"), x)?; }
    if let Some(x) = ncch.plain()? { fs::write(out.join("PlainRGN.bin"), x)?; }
    if let Some(x) = ncch.exefs()? {
        let e = ExeFs::parse(x)?;
        fs::write(out.join("HeaderExeFS.bin"), e.header)?;
        for s in &e.entries { fs::write(out.join("exefs").join(&s.name), s.data)?; }
    }
    if let Some(r) = ncch.romfs()? {
        for f in romfs::list_files(r)? {
            let p = out.join("romfs").join(&f.path);
            fs::create_dir_all(p.parent().unwrap())?;
            fs::write(p, f.data)?;
        }
    }
    Ok(())
}
