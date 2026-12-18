//! Revisa un CIA con Descarga Simple: hashes del padre, la CFA y el CIA hijo de adentro.
use nsui_formats::{cia::Cia, ncch::Ncch, romfs::list_files};
fn main() {
    let d = std::fs::read(std::env::args().nth(1).unwrap()).unwrap();
    let c = Cia::parse(&d).unwrap();
    c.verify_contents().unwrap();
    println!("padre: hashes correctos, Title ID {:016x}", Ncch::parse(c.content(0).unwrap()).unwrap().header.partition_id);
    let cfa = Ncch::parse(c.content(1).unwrap()).unwrap();
    println!("CFA: Title ID {:016x}, código {:?}", cfa.header.partition_id, String::from_utf8_lossy(&cfa.header_bytes()[0x150..0x160]));
    for f in list_files(cfa.romfs().unwrap().unwrap()).unwrap() {
        println!("  {} ({} bytes)", f.path, f.data.len());
        let h = Cia::parse(f.data).unwrap();
        h.verify_contents().unwrap();
        let n = Ncch::parse(h.content(0).unwrap()).unwrap();
        println!("  hijo: hashes correctos, Title ID {:016x}, código {:?}", n.header.partition_id, String::from_utf8_lossy(&n.header_bytes()[0x150..0x160]));
    }
}
