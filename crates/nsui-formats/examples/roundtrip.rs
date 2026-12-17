//! Desarma un CIA y vuelve a armar ExeFS y NCCH; compara con el original.
use nsui_formats::{cia::Cia, exefs::ExeFs, exefs_build::build_exefs, ncch::Ncch, ncch_build::*};
fn main() -> Result<(), Box<dyn std::error::Error>> {
    for path in std::env::args().skip(1) {
        let data = std::fs::read(&path)?;
        let cia = Cia::parse(&data)?;
        let c0 = cia.content(0)?;
        let ncch = Ncch::parse(c0)?;
        let exefs_b = ncch.exefs()?.unwrap();
        let exefs = ExeFs::parse(exefs_b)?;
        let secs: Vec<(&str, &[u8])> = exefs.entries.iter().map(|e| (e.name.as_str(), e.data)).collect();
        let ex2 = build_exefs(exefs.header, &secs)?;
        let ex_ok = ex2 == exefs_b;
        let parts = NcchParts {
            header: ncch.header_bytes(),
            exheader: ncch.exheader_bytes()?,
            logo: ncch.logo()?,
            plain: ncch.plain()?,
            exefs: Some(&ex2),
            romfs: ncch.romfs()?,
        };
        let n2 = build_ncch(&parts)?;
        let ok = n2.as_slice() == c0 || (n2.len() <= c0.len() && &c0[..n2.len()] == n2.as_slice() && c0[n2.len()..].iter().all(|&b| b == 0));
        let diffs: Vec<usize> = (0..n2.len().min(c0.len())).filter(|&i| n2[i] != c0[i]).take(8).collect();
        println!("{:<34} ExeFS idéntico: {ex_ok:<5} NCCH idéntico: {ok:<5} ({} vs {} bytes) {}", path.rsplit('/').next().unwrap(), n2.len(), c0.len(),
            if diffs.is_empty() { String::new() } else { format!("difs en {diffs:X?}") });
    }
    Ok(())
}
