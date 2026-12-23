//! Arma un CIA por cada consola y método de RetroArch, y un banner por cada
//! estilo, con una ROM de prueba. Verifica la estructura y guarda vistas previas.
//!   NSUI_ASSETS_DIR=... cargo run --release -p nsui-core --example todas -- /tmp/salida
use nsui_core::banner::styles::{self, BannerSpec};
use nsui_core::console::{export, Project};
use nsui_core::platform::{Platform, ALL};
use nsui_core::Assets;
use nsui_formats::{cia::Cia, exefs::ExeFs, lz11::decompress_lz11, ncch::Ncch, romfs};
use std::{env, fs, path::PathBuf, time::Instant};

/// ROM mínima válida para cada consola (la VC revisa cabeceras).
fn rom_de_prueba(p: Platform) -> Vec<u8> {
    let ruido = |n: usize| -> Vec<u8> { (0..n as u32).map(|i| (i * 31 % 251) as u8).collect() };
    match p {
        Platform::Nes => {
            let mut r = b"NES\x1a\x02\x01\x00\x00\x00\x00\x00\x00\x00\x00\x00\x00".to_vec();
            r.extend(ruido(32 * 1024 + 8 * 1024));
            r
        }
        Platform::Fds => {
            let mut lado = vec![1u8];
            lado.extend_from_slice(b"*NINTENDO-HVC*");
            lado.extend(vec![0u8; 41]);
            lado.extend([2, 1]);
            lado.extend([3, 0, 0]);
            lado.extend_from_slice(b"KYODAKU-");
            lado.extend([0x00, 0x28, 0xE0, 0x00, 2, 4]);
            lado.extend(ruido(224));
            lado.resize(65500, 0);
            let mut r = b"FDS\x1a\x01".to_vec();
            r.extend(vec![0u8; 11]);
            r.extend(lado);
            r
        }
        Platform::Arcade => ruido(512 * 1024),
        Platform::Web => b"[InternetShortcut]\r\nURL=https://gbatemp.net/\r\n".to_vec(),
        Platform::Ps1 => {
            let mut r = ruido(3 * 1024 * 1024);
            r[..8].copy_from_slice(b"MComprHD");
            r
        }
        Platform::Gg => {
            let mut r = ruido(256 * 1024);
            r[0x7FF0..0x7FF8].copy_from_slice(b"TMR SEGA");
            r
        }
        Platform::Snes => {
            let mut r = ruido(512 * 1024);
            let h = 0x7FC0;
            r[h..h + 21].copy_from_slice(b"PRUEBA NSUI-EXP      ");
            r[h + 21] = 0x20; // LoROM
            r[h + 22] = 0x02;
            r[h + 23] = 0x09;
            r[h + 24] = 0x03;
            r[h + 25] = 0x01;
            r[h + 26] = 0x33;
            r[h + 28..h + 32].copy_from_slice(&[0xFF, 0xFF, 0x00, 0x00]);
            r[h + 60] = 0x00;
            r[h + 61] = 0x80;
            r[0] = 0x78;
            r
        }
        _ => ruido(512 * 1024),
    }
}

fn main() -> Result<(), Box<dyn std::error::Error>> {
    let assets = Assets::from_dir(env::var("NSUI_ASSETS_DIR")?)?;
    let out = PathBuf::from(env::args().nth(1).unwrap_or("/tmp/nsui-todas".into()));
    fs::create_dir_all(&out)?;
    let (mut ok, mut fallos) = (0, 0);
    for plat in ALL {
        let rom = rom_de_prueba(plat);
        let pares: Vec<_> = plat
            .methods()
            .iter()
            .flat_map(|m| if m.id == "vc" && matches!(plat, Platform::Nes | Platform::Fds) { vec![(m, false), (m, true)] } else { vec![(m, false)] })
            .collect();
        for (m, dlp) in pares {
            if m.id == "neo3ds" {
                // Necesita un romset real; se prueba en crates/nsui-neo3ds/tests.
                println!("--   {:<5} {:<16} (ver crates/nsui-neo3ds/tests)", plat.id(), m.id);
                continue;
            }
            let mut p = Project::new(plat, rom.clone());
            p.method = m.id.into();
            p.vc.download_play = dlp;
            p.title_id = "3C001".into();
            p.product_code = "TEST".into();
            p.short_name = format!("Prueba {}", plat.id());
            p.publisher = "NSUI-Exp".into();
            let t = Instant::now();
            match export(&p, &assets, None) {
                Ok(e) => {
                    if env::var("NSUI_GUARDAR").is_ok() {
                        fs::write(out.join(format!("{}_{}{}.cia", plat.id(), m.id, if dlp { "_dlp" } else { "" })), &e.cia)?;
                    }
                    for w in &e.warnings {
                        println!("     aviso: {w}");
                    }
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
