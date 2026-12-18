//! Rearma los 7 casos del oráculo de GBA con el motor de NSUI-Exp y compara el
//! hash normalizado con el de NSUI beta 27.
//!
//!   NSUI_ASSETS_DIR=... NSUI_ORACLE_DIR=.../salida-1 NSUI_ROMS_DIR=... \
//!   cargo run --release -p nsui-core --example oracle_gba
//!
//! Por ahora el ícono y el banner se toman del CIA del oráculo (R1.3 los genera).
use nsui_core::gba::{export_cia, GbaDbs, GbaProject, Method};
use nsui_core::Assets;
use nsui_formats::{cia::Cia, cia_build::normalize_cia, exefs::ExeFs, ncch::Ncch, sha256_hex};
use std::{env, fs, path::PathBuf, time::Instant};

const PUBLISHERS: [(&str, &str); 7] = [
    ("hp_vc", "Electronic Arts"),
    ("hm_vc", "Natsume"),
    ("kirby_vc", "Nintendo"),
    ("nfs_vc", "DSI Games"),
    ("pmd_vc", "Nintendo"),
    ("pmd_mgba", "Nintendo"),
    ("kirby_gpsp", "Nintendo"),
];

struct Case {
    name: &'static str,
    rom: &'static str,
    method: Method,
    tid: &'static str,
    code: &'static str,
    short: &'static str,
    save_index: i32,
}

fn main() -> Result<(), Box<dyn std::error::Error>> {
    let assets = Assets::from_dir(env::var("NSUI_ASSETS_DIR")?)?;
    let oracle = PathBuf::from(env::var("NSUI_ORACLE_DIR")?);
    let roms = PathBuf::from(env::var("NSUI_ROMS_DIR")?);
    let expected = fs::read_to_string(concat!(env!("CARGO_MANIFEST_DIR"), "/../../oracle/expected/gba.txt"))?;
    let t = Instant::now();
    let dbs = GbaDbs::load(&assets);
    println!("bases de datos cargadas en {:?}", t.elapsed());
    let cases = [
        Case { name: "hp_vc", rom: "Harry Potter", method: Method::VirtualConsole, tid: "1A001", code: "NSA1", short: "Harry Potter and the Philosophers Stone", save_index: 0 },
        Case { name: "hm_vc", rom: "Harvest Moon", method: Method::VirtualConsole, tid: "1A002", code: "NSA2", short: "Harvest Moon: More Friends of Mineral Town", save_index: 0 },
        Case { name: "kirby_vc", rom: "Kirby", method: Method::VirtualConsole, tid: "1A003", code: "NSA3", short: "Kirby & the Amazing Mirror", save_index: 0 },
        Case { name: "nfs_vc", rom: "Need for Speed", method: Method::VirtualConsole, tid: "1A004", code: "NSA4", short: "Need for Speed: Porsche Unleashed", save_index: 0 },
        Case { name: "pmd_vc", rom: "Pokemon Mystery", method: Method::VirtualConsole, tid: "1A005", code: "NSA5", short: "Pokémon Mystery Dungeon: Red Rescue Team", save_index: 1 },
        Case { name: "pmd_mgba", rom: "Pokemon Mystery", method: Method::MgbaForwarder, tid: "1A006", code: "NSA6", short: "Pokémon Mystery Dungeon: Red Rescue Team", save_index: 1 },
        Case { name: "kirby_gpsp", rom: "Kirby", method: Method::GpspForwarder, tid: "1A007", code: "NSA7", short: "Kirby & the Amazing Mirror", save_index: 0 },
    ];
    let mut ok = 0;
    for c in &cases {
        let rom_path = fs::read_dir(&roms)?.filter_map(|e| e.ok()).map(|e| e.path()).find(|p| p.file_name().unwrap().to_string_lossy().starts_with(c.rom)).ok_or("ROM no encontrada")?;
        let orig = fs::read(oracle.join(c.name).join(format!("{}.cia", c.name)))?;
        let ocia = Cia::parse(&orig)?;
        let oncch = Ncch::parse(ocia.content(0)?)?;
        let oexefs = ExeFs::parse(oncch.exefs()?.unwrap())?;
        let mut p = GbaProject::new(fs::read(&rom_path)?, c.method);
        p.title_id = c.tid.into();
        p.product_code = c.code.into();
        p.short_name = c.short.into();
        p.save_type_index = c.save_index;
        p.legacy_product_code = true;
        // El ícono ya sale idéntico (ver oracle_art); el banner se toma del oráculo
        // porque sus mipmaps y el texto del pie vienen de GDI+ (Windows).
        p.long_name = c.short.into();
        p.publisher = PUBLISHERS.iter().find(|(n, _)| *n == c.name).map(|(_, v)| v.to_string()).unwrap();
        p.imported_banner = Some(oexefs.get("banner").unwrap().data.to_vec());
        let _ = oexefs.get("icon");
        let t = Instant::now();
        let out = export_cia(&p, &assets, &dbs)?;
        let el = t.elapsed();
        let h = sha256_hex(&normalize_cia(&out.cia));
        let want = expected.lines().find(|l| l.starts_with(&format!("{} ", c.name)) || l.starts_with(&format!("{}\t", c.name)) || l.contains(&format!("{} ", c.name))).unwrap_or("");
        let same = want.contains(&h);
        ok += same as usize;
        println!("{:<11} {:<5} {:>9} bytes  {:>8.1?}  guardado {:?}{}  {}", c.name, if same { "OK" } else { "DIF" }, out.cia.len(), el, out.cart.save_type,
            if out.cart.found_in_db { " (BD)" } else { " (firma)" }, if same { String::new() } else { format!("\n   esperado: {want}\n   obtenido: {h}") });
        for w in &out.warnings {
            println!("   aviso: {w}");
        }
        if !same {
            fs::write(format!("/tmp/rust_{}.cia", c.name), &out.cia)?;
        }
    }
    println!("{ok}/{} idénticos (hash normalizado)", cases.len());
    Ok(())
}
