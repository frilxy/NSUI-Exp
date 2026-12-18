//! Compara el ícono y el banner generados por NSUI-Exp con los del oráculo.
//!   NSUI_ASSETS_DIR=... NSUI_ORACLE_DIR=.../salida-1 cargo run --release -p nsui-core --example oracle_art -- /tmp/salida
use nsui_core::banner::gba::{self, GbaBanner, OFF_FOOTER_LA8};
use nsui_core::footer::FooterText;
use nsui_core::icon::{build_smdh, compose_icon, IconFlags, IconFrame};
use nsui_core::Assets;
use nsui_formats::{cia::Cia, exefs::ExeFs, lz11::decompress_lz11, ncch::Ncch, sha256_hex, texture};
use std::{collections::HashMap, env, fs, path::PathBuf};

fn props(p: &PathBuf) -> HashMap<String, String> {
    let t = fs::read_to_string(p).unwrap();
    let t = t.trim_start_matches('\u{feff}');
    let mut m: HashMap<String, String> = HashMap::new();
    let mut last = String::new();
    for line in t.split('\n') {
        let line = line.trim_end_matches('\r');
        match line.split_once(" = ") {
            Some((k, v)) if k.chars().all(|c| c.is_ascii_alphanumeric()) && !k.is_empty() => {
                m.insert(k.to_string(), v.to_string());
                last = k.to_string();
            }
            _ => {
                if let Some(v) = m.get_mut(&last) {
                    v.push_str("\r\n");
                    v.push_str(line);
                }
            }
        }
    }
    m
}

fn save_png(path: PathBuf, rgba: &[u8], w: u32, h: u32) {
    image::save_buffer(path, rgba, w, h, image::ExtendedColorType::Rgba8).unwrap();
}

fn main() -> Result<(), Box<dyn std::error::Error>> {
    let assets = Assets::from_dir(env::var("NSUI_ASSETS_DIR")?)?;
    let oracle = PathBuf::from(env::var("NSUI_ORACLE_DIR")?);
    let out_dir = PathBuf::from(env::args().nth(1).unwrap_or("/tmp/nsui-art".into()));
    fs::create_dir_all(&out_dir)?;
    let expected = fs::read_to_string(concat!(env!("CARGO_MANIFEST_DIR"), "/../../oracle/expected/gba.txt"))?;
    for name in ["hp_vc", "hm_vc", "kirby_vc", "nfs_vc", "pmd_vc", "pmd_mgba", "kirby_gpsp"] {
        let p = props(&oracle.join(name).join("properties.txt"));
        let cia_bytes = fs::read(oracle.join(name).join(format!("{name}.cia")))?;
        let cia = Cia::parse(&cia_bytes)?;
        let ncch = Ncch::parse(cia.content(0)?)?;
        let ex = ExeFs::parse(ncch.exefs()?.unwrap())?;
        let forwarder = !p["InjectionMethod"].contains("VIRTUAL_CONSOLE");
        // Ícono
        let i24 = compose_icon(&assets, None, IconFrame::Nintendo, false, 24, true)?;
        let i48 = compose_icon(&assets, None, IconFrame::Nintendo, false, 48, true)?;
        let flags = IconFlags { auto_save_on_exit: forwarder, show_on_activity_log: p["HideFromActivityLog"] == "False", disable_save_backups: true, new3ds_exclusive: false };
        let smdh = build_smdh(&assets, &p["CIAShortName"], &p["CIALongName"], &p["CIAPublisher"], &i24, &i48, flags)?;
        let icon_ok = smdh == ex.get("icon").unwrap().data;
        // Banner
        let b = GbaBanner {
            footer: FooterText { line1: p["FooterBannerText1"].clone(), line2: p["FooterBannerText2"].clone(), size1_pt: 18.0, size2_pt: 18.0, brightness: p["FooterBannerTextBrightness"].parse()? },
            ..Default::default()
        };
        let mine = gba::build_cgfx(&assets, &b, None)?;
        let ob = ex.get("banner").unwrap().data;
        let cg0 = u32::from_le_bytes(ob[8..12].try_into()?) as usize;
        let cw = u32::from_le_bytes(ob[0x84..0x88].try_into()?) as usize;
        let orig = decompress_lz11(&ob[cg0..cw])?;
        let same = |a: usize, b: usize| mine[a..b] == orig[a..b];
        let mut nofoot = mine.clone();
        nofoot[OFF_FOOTER_LA8..OFF_FOOTER_LA8 + 32768].fill(0);
        let mut nofoot_mips = nofoot.clone();
        let mut orig_nofoot_mips = orig.clone();
        orig_nofoot_mips[OFF_FOOTER_LA8..OFF_FOOTER_LA8 + 32768].fill(0);
        for r in [88192..109952usize] {
            nofoot_mips[r.clone()].fill(0);
            orig_nofoot_mips[r].fill(0);
        }
        let h = sha256_hex(&nofoot);
        println!(
            "{name:<11} ícono {}  | banner: cara 128 {}  marco ETC1 {}  resto {}  sin pie ni mipmaps {}  | sin pie (oráculo) {}",
            if icon_ok { "IDÉNTICO" } else { "DIFERENTE" },
            same(22656, 88192),
            same(142720, 150912),
            same(0, 22656) && same(150912, orig.len()),
            nofoot_mips == orig_nofoot_mips,
            if expected.contains(&h) { "igual" } else { "distinto (mipmaps/GDI+)" }
        );
        if name == "hp_vc" || name == "pmd_mgba" {
            let o = texture::decode_la8(&orig[OFF_FOOTER_LA8..OFF_FOOTER_LA8 + 32768], 256, 64);
            let m = texture::decode_la8(&mine[OFF_FOOTER_LA8..OFF_FOOTER_LA8 + 32768], 256, 64);
            save_png(out_dir.join(format!("{name}_pie_nsui.png")), &o, 256, 64);
            save_png(out_dir.join(format!("{name}_pie_rust.png")), &m, 256, 64);
            for (off, s) in [(88192usize, 64u32), (104576, 32)] {
                let n = (s * s * 4) as usize;
                save_png(out_dir.join(format!("{name}_mip{s}_nsui.png")), &texture::decode_rgba8(&orig[off..off + n], s as usize, s as usize), s, s);
                save_png(out_dir.join(format!("{name}_mip{s}_rust.png")), &texture::decode_rgba8(&mine[off..off + n], s as usize, s as usize), s, s);
            }
        }
    }
    Ok(())
}
