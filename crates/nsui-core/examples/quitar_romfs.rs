//! Quita archivos del RomFS de un CIA y lo guarda como base: quitar_romfs <cia> <salida> <archivo>...
fn main() {
    let a: Vec<String> = std::env::args().collect();
    let mut b = nsui_core::base::BaseCia::open(&std::fs::read(&a[1]).unwrap()).unwrap();
    for f in &a[3..] {
        b.remove_romfs_file(f);
    }
    std::fs::write(&a[2], b.build(0, 0).unwrap()).unwrap();
}
