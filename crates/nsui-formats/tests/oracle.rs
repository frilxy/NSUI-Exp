//! Pruebas contra el oráculo. Necesitan los CIAs generados en la PC (no están en Git):
//!   NSUI_ORACLE_DIR=/ruta/a/salida-1 cargo test -p nsui-formats --release
//! Sin la variable, las pruebas se saltan.
use nsui_formats::{cia::Cia, cia_build::*, sha256_hex};

fn oracle_dir() -> Option<std::path::PathBuf> {
    std::env::var_os("NSUI_ORACLE_DIR").map(Into::into)
}

fn expected() -> Vec<(String, String)> {
    let txt = include_str!("../../../oracle/expected/gba.txt");
    txt.lines()
        .filter(|l| !l.starts_with('#') && l.contains('|'))
        .map(|l| {
            let p: Vec<&str> = l.split('|').map(str::trim).collect();
            (p[0].to_string(), p[1].to_string())
        })
        .collect()
}

#[test]
fn rebuilt_cia_matches_makerom() {
    let Some(dir) = oracle_dir() else { return };
    for (case, norm) in expected() {
        let path = dir.join(&case).join(format!("{case}.cia"));
        let Ok(data) = std::fs::read(&path) else { continue };
        let cia = Cia::parse(&data).unwrap();
        cia.verify_contents().unwrap();
        let opt = CiaBuildOptions {
            cert_chain: data[cia.cert_range.clone()].to_vec(),
            minor: 0,
            micro: 0,
            title_key: cia.ticket.title_key,
            ticket_id: cia.ticket.ticket_id,
        };
        let out = build_cia(cia.content(0).unwrap(), &opt).unwrap();
        assert_eq!(out, data, "{case}: el CIA reconstruido no es idéntico");
        assert_eq!(sha256_hex(&normalize_cia(&out)), norm, "{case}: hash normalizado distinto");
    }
}

/// Desarma y vuelve a armar ExeFS, RomFS, NCCH y CIA de cada base:
///   NSUI_BASES_DIR=/ruta/con/base_cia_* cargo test -p nsui-formats --release
#[test]
fn bases_roundtrip_identical() {
    use nsui_formats::{exefs::ExeFs, exefs_build::build_exefs, ncch::Ncch, ncch_build::*, romfs, romfs_build::*};
    let Some(dir) = std::env::var_os("NSUI_BASES_DIR") else { return };
    let mut n = 0;
    for entry in std::fs::read_dir(dir).unwrap() {
        let path = entry.unwrap().path();
        if !path.file_name().unwrap().to_string_lossy().starts_with("base_cia_") {
            continue;
        }
        let data = std::fs::read(&path).unwrap();
        let cia = Cia::parse(&data).unwrap();
        let c0 = cia.content(0).unwrap();
        let ncch = Ncch::parse(c0).unwrap();
        let exefs_b = ncch.exefs().unwrap().unwrap();
        let exefs = ExeFs::parse(exefs_b).unwrap();
        let secs: Vec<(&str, &[u8])> = exefs.entries.iter().map(|e| (e.name.as_str(), e.data)).collect();
        let ex2 = build_exefs(exefs.header, &secs).unwrap();
        assert_eq!(ex2, exefs_b, "{path:?}: ExeFS");
        let romfs_b = ncch.romfs().unwrap();
        let rf2 = romfs_b.map(|r| {
            let files = romfs::list_files(r).unwrap();
            let input: Vec<RomFsInput> = files.iter().map(|f| RomFsInput { path: f.path.clone(), data: f.data }).collect();
            let out = build_romfs(&input).unwrap();
            assert_eq!(&r[..out.len()], out.as_slice(), "{path:?}: RomFS");
            out
        });
        let n2 = build_ncch(&NcchParts {
            header: ncch.header_bytes(),
            exheader: ncch.exheader_bytes().unwrap(),
            logo: ncch.logo().unwrap(),
            plain: ncch.plain().unwrap(),
            exefs: Some(&ex2),
            romfs: rf2.as_deref(),
        })
        .unwrap();
        assert_eq!(&c0[..n2.len()], n2.as_slice(), "{path:?}: NCCH");
        n += 1;
    }
    eprintln!("{n} bases verificadas");
}
