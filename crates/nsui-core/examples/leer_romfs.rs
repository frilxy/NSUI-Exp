//! Escribe un archivo del RomFS de una base CIA a la salida estándar.
fn main() {
    let a: Vec<String> = std::env::args().collect();
    let b = nsui_core::base::BaseCia::open(&std::fs::read(&a[1]).unwrap()).unwrap();
    std::io::Write::write_all(&mut std::io::stdout(), b.romfs_file(&a[2]).expect("no está")).unwrap();
}
