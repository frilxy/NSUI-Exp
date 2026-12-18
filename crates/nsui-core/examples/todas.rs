//! Arma un CIA por cada consola y método de RetroArch, y un banner por cada
//! estilo, con una ROM de prueba. Verifica la estructura y guarda vistas previas.
//!   NSUI_ASSETS_DIR=... cargo run --release -p nsui-core --example todas -- /tmp/salida
use nsui_core::banner::styles::{self, BannerSpec};
use nsui_core::console::{export, Project};
use nsui_core::platform::{MethodKind, ALL};
use nsui_core::Assets;
use nsui_formats::{cia::Cia, exefs::ExeFs, lz11::decompress_lz11, ncch::Ncch, romfs};
use std::{env, fs, path::PathBuf, time::Instant};

fn main() -> Result<(), Box<dyn std::error::Error>> {
    let assets = Assets::from_dir(env::var("NSUI_ASSETS_DIR")?)?;
    let out = PathBuf::from(env::args().nth(1).unwrap_or("/tmp/nsui-todas".into()));
    fs::create_dir_all(&out)?;
    let (mut ok, mut fallos) = (0, 0);
    for plat in ALL {
        let rom: Vec<u8> = (0..512 * 1024u32).map(|i| (i * 31 % 251) as u8).collect();
        for m in plat.methods() {
            let mut p = Project::new(plat, rom.clone());
            p.method = m.id.into();
            p.title_id = "3C001".into();
            p.product_code = "TEST".into();
            p.short_name = format!("Prueba {}", plat.id());
            p.publisher = "NSUI-Exp".into();
            let t = Instant::now();
            match export(&p, &assets, None) {
                Ok(e) => {
                    let cia = Cia::parse(&e.cia)?;
                    cia.verify_contents()?;
                    let ncch = Ncch::parse(cia.content(0)?)?;
                    let ex = ExeFs::parse(ncch.exefs()?.unwrap())?;
                    let files: Vec<String> = match ncch.romfs()? {
                        Some(r) => romfs::list_files(r)?.into_iter().map(|f| f.path).collect(),
                        None => vec![],
                    };
                    let pc = String::from_utf8_lossy(&ncch.header_bytes()[0x150..0x160]).trim_end_matches('\0').to_string();
                    println!("OK   {:<5} {:<16} {:>6.1} MB {:>7.0?}  {}  ExeFS:{}  RomFS: {}", plat.id(), m.id, e.cia.len() as f64 / 1048576.0, t.elapsed(), pc,
                        ex.entries.len(), files.join(", "));
                    ok += 1;
                }
                Err(err) if m.kind != MethodKind::RetroArch && plat != nsui_core::platform::Platform::Gba => {
                    println!("--   {:<5} {:<16} pendiente: {}", plat.id(), m.id, err.to_string().chars().take(60).collect::<String>());
                }
                Err(err) => {
                    println!("FALLA {:<5} {:<16} {err}", plat.id(), m.id);
                    fallos += 1;
                }
            }
        }
        // Banners de esta consola
        for &st in plat.banner_styles() {
            let mut b = BannerSpec::for_platform(plat);
            b.style = st;
            b.footer.line1 = format!("Prueba {}\nbanner {}", plat.id(), st.id());
            b.footer.line2 = "Año: 2026".into();
            match styles::build(&assets, plat, &b, None) {
                Ok(bnr) => {
                    let cg0 = u32::from_le_bytes(bnr[8..12].try_into()?) as usize;
                    let regions = (1..31).filter(|i| u32::from_le_bytes(bnr[8 + i * 4..12 + i * 4].try_into().unwrap()) != 0).count();
                    let cw = u32::from_le_bytes(bnr[0x84..0x88].try_into()?) as usize;
                    let next = (1..31).map(|i| u32::from_le_bytes(bnr[8 + i * 4..12 + i * 4].try_into().unwrap()) as usize).find(|&o| o != 0).unwrap_or(cw);
                    let cgfx = decompress_lz11(&bnr[cg0..next])?;
                    let front = styles::front(&assets, &b)?;
                    front.save(out.join(format!("{}_{}.png", plat.id(), st.id())))?;
                    println!("     banner {:<14} {:>7} B  CGFX {:>6} B  regiones {:>2}", st.id(), bnr.len(), cgfx.len(), regions);
                }
                Err(e) => {
                    println!("FALLA banner {} {}: {e}", plat.id(), st.id());
                    fallos += 1;
                }
            }
        }
    }
    println!("\n{ok} CIAs correctos, {fallos} fallas");
    Ok(())
}
