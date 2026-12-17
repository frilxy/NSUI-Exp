//! Uso: cargo run --example inspect -- archivo.cia [--manifest]
//! Muestra la información del CIA y, con --manifest, el SHA-256 de cada pieza
//! en el mismo formato que el oráculo (ref-manifest.txt).
use nsui_formats::{cia::Cia, exefs::ExeFs, lz, ncch::Ncch, romfs, sha256_hex, smdh::Smdh};

fn main() -> Result<(), Box<dyn std::error::Error>> {
    let args: Vec<String> = std::env::args().collect();
    let data = std::fs::read(&args[1])?;
    let manifest = args.iter().any(|a| a == "--manifest");
    let cia = Cia::parse(&data)?;
    cia.verify_contents()?;
    let content0 = cia.content(0)?;
    let ncch = Ncch::parse(content0)?;
    let exefs_bytes = ncch.exefs()?.ok_or("sin ExeFS")?;
    let exefs = ExeFs::parse(exefs_bytes)?;
    exefs.verify()?;
    let compressed = ncch.exheader.as_ref().map(|x| x.compressed_code).unwrap_or(false);
    let mut lines: Vec<(String, String)> = Vec::new();
    for e in &exefs.entries {
        let name = match e.name.as_str() {
            ".code" => "code.bin".to_string(),
            "icon" => "icon.icn".to_string(),
            "banner" => "banner.bnr".to_string(),
            "logo" => "logo.darc.lz".to_string(),
            other => other.to_string(),
        };
        let hash = if e.name == ".code" && compressed { sha256_hex(&lz::blz_decompress(e.data)?) } else { sha256_hex(e.data) };
        lines.push((format!("exefs/{name}"), hash));
    }
    let romfs_bytes = ncch.romfs()?;
    if let Some(r) = romfs_bytes {
        for f in romfs::list_files(r)? {
            lines.push((format!("romfs/{}", f.path), sha256_hex(f.data)));
        }
        lines.push(("raw/CustomRomFS.bin".into(), sha256_hex(r)));
    }
    lines.push(("raw/HeaderNCCH0.bin".into(), sha256_hex(ncch.header_bytes())));
    lines.push(("raw/HeaderExeFS.bin".into(), sha256_hex(exefs.header)));
    lines.push(("raw/CustomExeFS.bin".into(), sha256_hex(exefs_bytes)));
    lines.push(("raw/CustomPartition0.bin".into(), sha256_hex(content0)));
    lines.sort();
    if manifest {
        for (p, h) in &lines {
            println!("{h}  {p}");
        }
        return Ok(());
    }
    println!("Title ID (TMD):   {:016X}", cia.tmd.title_id);
    println!("Title ID (ticket): {:016X}", cia.ticket.title_id);
    println!("Producto:         {}", ncch.header.product_code);
    println!("Contenidos:       {}", cia.tmd.contents.len());
    println!("Código comprimido: {compressed}");
    println!("ExeFS:            {}", exefs.entries.iter().map(|e| format!("{} ({} B)", e.name, e.data.len())).collect::<Vec<_>>().join(", "));
    if let Some(icon) = exefs.get("icon") {
        match Smdh::parse(icon.data) {
            Ok(s) => {
                let t = s.best_title();
                println!("Título:           {} / {} / {}", t.short, t.long.replace('\n', " "), t.publisher);
            }
            Err(_) => println!("Título:           (ícono vacío en esta base)"),
        }
    }
    if let Some(r) = romfs_bytes {
        let files = romfs::list_files(r)?;
        println!("RomFS:            {} archivos", files.len());
        for f in files.iter().take(20) {
            println!("   {} ({} B)", f.path, f.data.len());
        }
    }
    Ok(())
}
