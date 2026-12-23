//! Juego inventado y .zip sin comprimir: comprueba el camino completo sin usar ninguna ROM.
use nsui_neo3ds::*;

fn crc(d: &[u8]) -> u32 {
    !d.iter().fold(!0u32, |mut c, &b| {
        c ^= b as u32;
        for _ in 0..8 {
            c = (c >> 1) ^ (0xEDB88320 & (c & 1).wrapping_neg());
        }
        c
    })
}

fn zip(archivos: &[(&str, &[u8], u32)]) -> Vec<u8> {
    let (mut out, mut ind) = (Vec::new(), Vec::new());
    for (n, d, c) in archivos {
        let local = out.len() as u32;
        let comun = |v: &mut Vec<u8>| {
            v.extend([20, 0, 0, 0, 0, 0, 0, 0, 0, 0]);
            v.extend(c.to_le_bytes());
            v.extend((d.len() as u32).to_le_bytes());
            v.extend((d.len() as u32).to_le_bytes());
            v.extend((n.len() as u16).to_le_bytes());
            v.extend([0, 0]);
        };
        out.extend(b"PK\x03\x04");
        comun(&mut out);
        out.extend(n.as_bytes());
        out.extend(*d);
        ind.extend(b"PK\x01\x02\x14\x00");
        comun(&mut ind);
        ind.extend([0u8; 10]);
        ind.extend(local.to_le_bytes());
        ind.extend(n.as_bytes());
    }
    let (en, largo, k) = (out.len() as u32, ind.len() as u32, archivos.len() as u16);
    out.extend(ind);
    out.extend(b"PK\x05\x06\0\0\0\0");
    out.extend(k.to_le_bytes());
    out.extend(k.to_le_bytes());
    out.extend(largo.to_le_bytes());
    out.extend(en.to_le_bytes());
    out.extend([0, 0]);
    out
}

fn datos(n: usize, s: u32) -> Vec<u8> {
    (0..n as u32).map(|i| (i.wrapping_mul(31).wrapping_add(s) >> 3) as u8).collect()
}

#[test]
fn juego_inventado() {
    let (p, s, m, v, c1, c2) = (datos(0x1000, 1), datos(0x800, 2), datos(0x800, 3), datos(0x400, 4), datos(0x4000, 5), datos(0x4000, 6));
    let op = |modo: &str, f: &str, d: &[u8], en: usize| format!(r#"["load","{modo}","{f}","{:08x}",{en},{}]"#, crc(d), d.len());
    let db = format!(
        r#"[{{"name":"prueba","parent":null,"year":"2026","maker":"X","desc":"Prueba - Uno (P)","machine":"neobase","cart":"rom","regions":{{
        "maincpu":{{"size":4096,"ops":[{}]}},"fixed":{{"size":2048,"ops":[{}]}},"audiocpu":{{"size":2048,"ops":[{}]}},
        "ymsnd:adpcma":{{"size":1024,"ops":[{}]}},"sprites":{{"size":32768,"ops":[{},{}]}}}}}}]"#,
        op("16ws", "p1", &p, 0), op("", "s1", &s, 0), op("", "m1", &m, 0), op("", "v1", &v, 0), op("16b", "c1", &c1, 0), op("16b", "c2", &c2, 1),
    );
    let db = Db::leer(db.as_bytes()).unwrap();
    let rom = zip(&[("p1", &p, crc(&p)), ("s1", &s, crc(&s)), ("m1", &m, crc(&m)), ("v1", &v, crc(&v)), ("c1", &c1, crc(&c1)), ("c2", &c2, crc(&c2))]);
    // Contenido falso con los CRC de las BIOS en el índice: aquí solo importa cuál se elige.
    let b = vec![7u8; 0x20000];
    let bios = zip(&[("sp-s2.sp1", &b, 0x9036d879), ("sfix.sfix", &b, 0xc2ea0cfd), ("000-lo.lo", &b, 0x5a86cff2)]);
    let (z, bz) = (Zip::abrir(&rom).unwrap(), Zip::abrir(&bios).unwrap());
    let g = elegir(&db, &z, "Prueba.ZIP").unwrap();
    assert_eq!(g.titulo(), "Prueba - Uno");
    assert_eq!(elegir(&db, &z, "renombrado.zip").unwrap().nombre, "prueba");
    let out = convertir(g, &z, &[bz], Sistema::Aes, Zona::Europa).unwrap();
    let f = |n: &str| &out.archivos.iter().find(|(x, _)| x == n).unwrap().1;
    assert!(out.arcade && out.avisos.len() == 1, "sin BIOS AES arranca como arcade y avisa");
    assert_eq!(f("p.bin"), &p);
    assert_eq!(f("m1.bin"), &m);
    let idx = f("c.idx");
    assert_eq!(&idx[..4], b"NEOC");
    assert_eq!(u32::from_le_bytes(idx[16..20].try_into().unwrap()), 2);
    let fin = u32::from_le_bytes(idx[28..32].try_into().unwrap()) as usize;
    assert_eq!(fin, f("c.pak").len());

    let falta = zip(&[("p1", &p, crc(&p))]);
    let e = elegir(&db, &Zip::abrir(&falta).unwrap(), "prueba.zip").err().unwrap().to_string();
    assert!(e.contains("incompleto"), "{e}");
}
