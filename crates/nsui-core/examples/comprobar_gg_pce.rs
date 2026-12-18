//! Comprueba que el formato de Game Gear y PC Engine coincide con las bases.
use nsui_core::{base::BaseCia, vc::{gg, pce}};
fn main() {
    let gb = BaseCia::open(&std::fs::read("recursos/base_cia_gg_vc").unwrap()).unwrap();
    let m = gb.romfs_file(gg::ROM_PATH).unwrap();
    let rom = gg::unmdf(m).expect("no se pudo descifrar la ROM de la base");
    println!("GG: ROM de la base {} bytes, tamaño declarado {}", rom.len(), u32::from_le_bytes(m[4..8].try_into().unwrap()));
    let again = gg::mdf(&rom);
    println!("GG: recomprimida igual al original: {}", again == m);
    let pb = BaseCia::open(&std::fs::read("recursos/base_cia_pce_vc").unwrap()).unwrap();
    let p = pb.romfs_file(pce::PKG_PATH).unwrap();
    let n = (p.len() - 228) / 2;
    let rom = &p[205..205 + n];
    println!("PCE: paquete reconstruido igual: {}", pce::pkg(rom) == p);
}
