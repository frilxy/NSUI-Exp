//! nsui-exp: crea CIAs de 3DS desde la terminal con el motor de NSUI-Exp.
use nsui_core::banner::styles::BannerStyle;
use nsui_core::console::{export, Project};
use nsui_core::footer::FooterText;
use nsui_core::gfx::load_image;
use nsui_core::platform::Platform;
use nsui_core::icon::IconFrame;
use nsui_core::text::strip_brackets;
use nsui_core::Assets;
use std::collections::HashMap;
use std::path::{Path, PathBuf};
use std::time::Instant;

const AYUDA: &str = "\
nsui-exp — crea CIAs de 3DS (motor NSUI-Exp)

USO
  nsui-exp crear --rom JUEGO --recursos CARPETA [opciones]   (la consola sale de la extensión)
  nsui-exp gba   --rom JUEGO.gba --recursos CARPETA [opciones]
  nsui-exp info ARCHIVO.cia
  nsui-exp vista ARCHIVO.cia CARPETA   (guarda el ícono y el banner como PNG)

OPCIONES DE gba
  --salida ARCHIVO.cia       (por defecto: junto a la ROM)
  --consola gb|gbc|gba|nes|fds|snes|gen   (por defecto: según la extensión)
  --metodo ID                vc, mgba, gpsp, gambatte, tgbdual, fceumm, quicknes, nestopia,
                             pocketsnes, catsfc, catsfc_plus, picodrive, genesis_plus_gx, neogeo, neo3ds…
  --estilo-banner ID         gba3d, colored_frame, gb3d, gbc3d, nes3d, famicom3d, fds3d,
                             snes3d, sfc3d, md3d, flat2d
  --color-cartucho RRGGBB    color del cartucho (GB 3D y Famicom 3D)
  --titleid 1A001            5 dígitos hex (por defecto: sale de la ROM)
  --codigo NSA1              código de producto (por defecto: el de la ROM)
  --nombre \"Texto\"           nombre corto (por defecto: el del archivo)
  --nombre-largo \"Texto\"
  --editor \"Texto\"
  --icono IMAGEN             imagen para el ícono (PNG/JPG)
  --icono-alto               ajustar el ícono por alto en vez de por ancho
  --sin-marco                ícono sin marco
  --banner IMAGEN            imagen para el banner 3D
  --banner-alto              ajustar el banner por alto
  --pie1 \"Texto\"             texto del pie del banner (por defecto: el nombre)
  --pie2 \"Texto\"             segunda línea del pie (p. ej. \"Año: 2001\")
  --color-marco RRGGBB       color del cartucho (por defecto 8050BA)
  --guardado N               tipo de guardado de la VC (0 = automático)
  --bios ARCHIVO             BIOS de GBA para los forwarders, o neogeo.zip para neo3ds
  --ips PARCHE.ips           (se puede repetir)
  --version 0.0              versión menor.micro
  --nucleo clave=valor       opción del núcleo de RetroArch (p. ej. gpsp_drc=disabled)
";

fn main() {
    let args: Vec<String> = std::env::args().skip(1).collect();
    let r = match args.first().map(|s| s.as_str()) {
        Some("gba") | Some("crear") => cmd_crear(&args[1..]),
        Some("info") if args.len() > 1 => cmd_info(&args[1]),
        Some("vista") if args.len() > 2 => cmd_vista(&args[1], &args[2]),
        _ => {
            print!("{AYUDA}");
            return;
        }
    };
    if let Err(e) = r {
        eprintln!("error: {e}");
        std::process::exit(1);
    }
}

type R<T> = Result<T, Box<dyn std::error::Error>>;

fn parse(args: &[String]) -> R<(HashMap<String, String>, Vec<String>)> {
    const FLAGS: [&str; 4] = ["--icono-alto", "--sin-marco", "--banner-alto", "--ayuda"];
    let mut m = HashMap::new();
    let mut ips = Vec::new();
    let mut i = 0;
    while i < args.len() {
        let k = &args[i];
        if !k.starts_with("--") {
            return Err(format!("no entiendo «{k}»").into());
        }
        if FLAGS.contains(&k.as_str()) {
            m.insert(k.clone(), String::new());
            i += 1;
            continue;
        }
        let v = args.get(i + 1).ok_or_else(|| format!("falta el valor de {k}"))?.clone();
        if k == "--ips" {
            ips.push(v);
        } else if k == "--nucleo" {
            ips.push(format!("\u{1}{v}"));
        } else {
            m.insert(k.clone(), v);
        }
        i += 2;
    }
    Ok((m, ips))
}

fn color(c: &str) -> R<[u8; 3]> {
    let v = u32::from_str_radix(c.trim_start_matches('#'), 16).map_err(|_| "color no válido (usa RRGGBB)")?;
    Ok([(v >> 16) as u8, (v >> 8) as u8, v as u8])
}

fn cmd_crear(args: &[String]) -> R<()> {
    let (o, ips) = parse(args)?;
    if o.contains_key("--ayuda") {
        print!("{AYUDA}");
        return Ok(());
    }
    let rom_path = PathBuf::from(o.get("--rom").ok_or("falta --rom")?);
    let assets_dir = o.get("--recursos").ok_or("falta --recursos (carpeta con las bases y bases de datos)")?;
    let t = Instant::now();
    let assets = Assets::from_dir(assets_dir)?;
    let rom = std::fs::read(&rom_path)?;
    let ext = rom_path.extension().map(|e| e.to_string_lossy().to_lowercase()).unwrap_or_default();
    let plat = match o.get("--consola") {
        Some(c) => Platform::from_id(c).ok_or_else(|| format!("consola desconocida: {c}"))?,
        None => Platform::from_extension(&ext).ok_or_else(|| format!("no reconozco la extensión .{ext}; usa --consola"))?,
    };
    let stem = rom_path.file_stem().unwrap().to_string_lossy().to_string();
    let mut p = Project::new(plat, rom.clone());
    if let Some(m) = o.get("--metodo") {
        p.method = m.clone();
    }
    if !ext.is_empty() {
        p.rom_ext = ext;
    }
    p.rom_name = rom_path.file_name().unwrap().to_string_lossy().to_string();
    let crc = crc32fast::hash(&rom);
    p.title_id = o.get("--titleid").cloned().unwrap_or_else(|| format!("{:05X}", (crc & 0xFFFFF).max(0x10000)));
    let serial: String = if plat == Platform::Gba {
        rom.get(0xAC..0xB0).unwrap_or(b"NSUI").iter().map(|&b| if b.is_ascii_alphanumeric() { b as char } else { 'X' }).collect()
    } else {
        "NSUI".into()
    };
    p.product_code = o.get("--codigo").cloned().unwrap_or(serial.to_uppercase());
    p.short_name = o.get("--nombre").cloned().unwrap_or_else(|| strip_brackets(&stem));
    p.long_name = o.get("--nombre-largo").cloned().unwrap_or_default();
    p.publisher = o.get("--editor").cloned().unwrap_or_default();
    if let Some(i) = o.get("--icono") {
        p.icon_image = Some(load_image(&std::fs::read(i)?)?);
    }
    p.icon_fit_by_height = o.contains_key("--icono-alto");
    if o.contains_key("--sin-marco") {
        p.icon_frame = IconFrame::None;
    }
    if let Some(s) = o.get("--estilo-banner") {
        p.banner.style = BannerStyle::from_id(s).filter(|x| plat.banner_styles().contains(x)).ok_or_else(|| format!("estilo de banner no válido para {}: {s}", plat.name()))?;
    }
    if let Some(b) = o.get("--banner") {
        p.banner.inner = Some(load_image(&std::fs::read(b)?)?);
    }
    p.banner.fit_by_height = o.contains_key("--banner-alto");
    if let Some(c) = o.get("--color-marco") {
        p.banner.frame_color = color(c)?;
    }
    if let Some(c) = o.get("--color-cartucho") {
        p.banner.cart_color = color(c)?;
    }
    p.banner.footer = FooterText {
        line1: o.get("--pie1").cloned().unwrap_or_else(|| p.short_name.clone()),
        line2: o.get("--pie2").cloned().unwrap_or_default(),
        ..FooterText::default()
    };
    if let Some(g) = o.get("--guardado") {
        p.gba_save_index = g.parse()?;
    }
    if let Some(b) = o.get("--bios") {
        let d = std::fs::read(b)?;
        if plat == Platform::Arcade { p.neogeo_bios = Some(d) } else { p.gba_bios = Some(d) }
    }
    for f in &ips {
        if let Some(kv) = f.strip_prefix('\u{1}') {
            let (k, v) = kv.split_once('=').ok_or("--nucleo necesita clave=valor")?;
            match p.core_options.iter_mut().find(|(ck, _)| ck == k) {
                Some(x) => x.1 = v.to_string(),
                None => p.core_options.push((k.to_string(), v.to_string())),
            }
        } else {
            p.ips_patches.push(std::fs::read(f)?);
        }
    }
    if let Some(v) = o.get("--version") {
        let (a, b) = v.split_once('.').unwrap_or((v, "0"));
        p.minor = a.parse()?;
        p.micro = b.parse()?;
    }
    let out = export(&p, &assets, None)?;
    let salida = o.get("--salida").map(PathBuf::from).unwrap_or_else(|| rom_path.with_extension("cia"));
    std::fs::write(&salida, &out.cia)?;
    println!("CIA creado: {}", salida.display());
    println!("  {} · método: {} · Title ID: 000400000{}00 · código: {}{}", plat.name(), p.method, p.title_id, plat.product_prefix(), p.product_code);
    if let Some(st) = out.save_type {
        println!("  guardado detectado: {st}");
    }
    println!("  tamaño: {:.1} MB  |  tiempo: {:.2?}", out.cia.len() as f64 / 1048576.0, t.elapsed());
    for w in out.warnings {
        println!("  aviso: {w}");
    }
    Ok(())
}

fn cmd_info(path: &str) -> R<()> {
    let data = std::fs::read(Path::new(path))?;
    let cia = nsui_formats::cia::Cia::parse(&data)?;
    let tid = cia.tmd.title_id;
    println!("Title ID: {tid:016X}");
    println!("Contenidos: {}", cia.tmd.contents.len());
    println!("Hashes de contenido: {}", if cia.verify_contents().is_ok() { "correctos" } else { "CON ERRORES" });
    if let Some(s) = cia.meta_icon().and_then(|m| nsui_formats::smdh::Smdh::parse(m).ok()) {
        println!("Nombre: {}", s.titles[1].short);
        println!("Editor: {}", s.titles[1].publisher);
    }
    Ok(())
}

fn cmd_vista(path: &str, dir: &str) -> R<()> {
    use nsui_formats::{exefs::ExeFs, lz11::decompress_lz11, ncch::Ncch, texture::*};
    let data = std::fs::read(path)?;
    let cia = nsui_formats::cia::Cia::parse(&data)?;
    let ncch = Ncch::parse(cia.content(0)?)?;
    let ex = ExeFs::parse(ncch.exefs()?.ok_or("sin ExeFS")?)?;
    let out = Path::new(dir);
    std::fs::create_dir_all(out)?;
    let save = |name: &str, rgba: Vec<u8>, w: u32, h: u32| -> R<()> {
        let img = nsui_core::gfx::RgbaImage::from_raw(w, h, rgba).ok_or("imagen")?;
        img.save(out.join(name))?;
        Ok(())
    };
    if let Some(icon) = ex.get("icon") {
        save("icono48.png", decode_rgb565(&icon.data[0x24C0..0x24C0 + 4608], 48, 48), 48, 48)?;
        save("icono24.png", decode_rgb565(&icon.data[0x2040..0x2040 + 1152], 24, 24), 24, 24)?;
    }
    if let Some(b) = ex.get("banner") {
        let b = b.data;
        let cg0 = u32::from_le_bytes(b[8..12].try_into()?) as usize;
        let cw = u32::from_le_bytes(b[0x84..0x88].try_into()?) as usize;
        let cgfx = decompress_lz11(&b[cg0..cw])?;
        if cgfx.len() == 172416 {
            save("banner_cara.png", decode_rgba8(&cgfx[22656..22656 + 65536], 128, 128), 128, 128)?;
            save("banner_pie.png", decode_la8(&cgfx[109952..109952 + 32768], 256, 64), 256, 64)?;
        } else {
            println!("banner que no es el 3D de GBA: no se extraen texturas");
        }
    }
    println!("listo: {}", out.display());
    Ok(())
}
