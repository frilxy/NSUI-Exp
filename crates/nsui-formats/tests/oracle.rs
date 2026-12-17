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
