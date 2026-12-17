use nsui_formats::{cia::Cia, ncch::Ncch, romfs, romfs_build::*};
fn main() -> Result<(), Box<dyn std::error::Error>> {
    for path in std::env::args().skip(1) {
        let data = std::fs::read(&path)?;
        let cia = Cia::parse(&data)?;
        let ncch = Ncch::parse(cia.content(0)?)?;
        let Some(r) = ncch.romfs()? else { println!("{path}: sin RomFS"); continue };
        let files = romfs::list_files(r)?;
        let input: Vec<RomFsInput> = files.iter().map(|f| RomFsInput { path: f.path.clone(), data: f.data }).collect();
        let t = std::time::Instant::now();
        let out = build_romfs(&input)?;
        let el = t.elapsed();
        let r_trim = &r[..out.len().min(r.len())];
        let same = out.as_slice() == r || (out.len() <= r.len() && r_trim == out.as_slice() && r[out.len()..].iter().all(|&b| b == 0));
        let first = (0..out.len().min(r.len())).find(|&i| out[i] != r[i]);
        println!("{:<34} archivos {:>4}  RomFS idéntico: {same:<5} ({} vs {} bytes, {el:?}) {}", path.rsplit('/').next().unwrap(), files.len(), out.len(), r.len(),
            first.map(|i| format!("primera dif en 0x{i:X}")).unwrap_or_default());
    }
    Ok(())
}
