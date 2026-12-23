//! Convierte un romset y guarda los archivos sueltos (para comparar con el convertidor original).
//!   volcar DB.json JUEGO.zip NEOGEO.zip SALIDA [auto|aes|mvs] [eu|jp|us]
use nsui_neo3ds::*;
fn main() -> std::result::Result<(), Box<dyn std::error::Error>> {
    let a: Vec<String> = std::env::args().skip(1).collect();
    let (db, rom, bios) = (Db::leer(&std::fs::read(&a[0])?)?, std::fs::read(&a[1])?, std::fs::read(&a[2])?);
    let z = Zip::abrir(&rom)?;
    let g = elegir(&db, &z, &a[1])?;
    let s = match a.get(4).map(String::as_str) { Some("aes") => Sistema::Aes, Some("mvs") => Sistema::Mvs, _ => Sistema::Auto };
    let r = match a.get(5).map(String::as_str) { Some("jp") => Zona::Japon, Some("us") => Zona::Usa, _ => Zona::Europa };
    let out = convertir(g, &z, &[Zip::abrir(&bios)?], s, r)?;
    std::fs::create_dir_all(&a[3])?;
    for (n, d) in &out.archivos {
        std::fs::write(std::path::Path::new(&a[3]).join(n), d)?;
    }
    println!("{} arcade={} {:?}", out.romset, out.arcade, out.avisos);
    Ok(())
}
