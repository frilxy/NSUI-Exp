//! Lista los contenidos de un CIA: índice, id, tipo y tamaño.
use nsui_formats::cia::Cia;
fn main() {
    for p in std::env::args().skip(1) {
        let d = std::fs::read(&p).unwrap();
        let c = Cia::parse(&d).unwrap();
        println!("{p}");
        for (n, ch) in c.tmd.contents.iter().enumerate() {
            println!("  pos {n}: índice {} id {:#x} tipo {:#06x} tamaño {}", ch.index, ch.id, ch.kind, ch.size);
        }
    }
}
