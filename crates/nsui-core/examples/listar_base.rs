//! Lista el ExeFS y el RomFS de una base CIA.
fn main() {
    let d = std::fs::read(std::env::args().nth(1).unwrap()).unwrap();
    let b = nsui_core::base::BaseCia::open(&d).unwrap();
    for (n, x) in &b.exefs { println!("exefs {n} {}", x.len()); }
    for (p, x) in b.romfs.iter().flatten() { println!("romfs {p} {}", x.len()); }
    println!("producto {}", String::from_utf8_lossy(&b.header[0x150..0x160]));
}
