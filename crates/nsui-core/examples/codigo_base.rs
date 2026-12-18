//! Escribe el .code (descomprimido si hace falta) de una base CIA.
fn main() {
    let a: Vec<String> = std::env::args().collect();
    let b = nsui_core::base::BaseCia::open(&std::fs::read(&a[1]).unwrap()).unwrap();
    let c = b.exefs_section(".code").unwrap();
    let comp = b.exheader[0x0D] & 1 != 0;
    let out = if comp { nsui_formats::lz::blz_decompress(c).unwrap_or_else(|_| c.to_vec()) } else { c.to_vec() };
    std::fs::write(&a[2], out).unwrap();
}
