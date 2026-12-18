//! Convierte la partición 0 de un cartucho NCSD sin cifrar (el `BlankFile` de los
//! inyectores de Game Gear y PC Engine de Asdolo) en una base CIA para la SD.
//! Hace lo mismo que `ExInjector -sd`: activa el bit 0x02 en el byte 0x0D del ExHeader.
//! Uso: ncsd_a_base <BlankFile> <cia con certificados> <salida>
use nsui_formats::{cia::Cia, cia_build, ncch::Ncch, ncch_build};

fn main() {
    let a: Vec<String> = std::env::args().collect();
    let ncsd = std::fs::read(&a[1]).unwrap();
    assert_eq!(&ncsd[0x100..0x104], b"NCSD");
    let off = u32::from_le_bytes(ncsd[0x120..0x124].try_into().unwrap()) as usize * 0x200;
    let len = u32::from_le_bytes(ncsd[0x124..0x128].try_into().unwrap()) as usize * 0x200;
    let part = &ncsd[off..off + len];
    let n = Ncch::parse(part).unwrap();
    assert!(n.header.no_crypto(), "la partición está cifrada");
    let mut exh = n.exheader_bytes().unwrap().unwrap().to_vec();
    exh[0x0D] |= 0x02;
    let ncch = ncch_build::build_ncch(&ncch_build::NcchParts {
        header: n.header_bytes(),
        exheader: Some(&exh),
        logo: n.logo().unwrap(),
        plain: n.plain().unwrap(),
        exefs: n.exefs().unwrap(),
        romfs: n.romfs().unwrap(),
    })
    .unwrap();
    let certs = std::fs::read(&a[2]).unwrap();
    let c = Cia::parse(&certs).unwrap();
    let tid = u64::from_le_bytes(n.header_bytes()[0x108..0x110].try_into().unwrap());
    let (title_key, ticket_id) = cia_build::deterministic_ticket_fields(tid);
    let opt = cia_build::CiaBuildOptions { cert_chain: certs[c.cert_range.clone()].to_vec(), minor: 0, micro: 0, title_key, ticket_id };
    let cia = cia_build::build_cia(&ncch, &opt).unwrap();
    std::fs::write(&a[3], &cia).unwrap();
    println!("TID {tid:016X}, {} bytes", cia.len());
}
