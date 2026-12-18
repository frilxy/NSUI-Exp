//! Guarda la vista previa 3D de cada estilo de banner (PNG) en la carpeta indicada.
use nsui_core::{assets::Assets, banner::{preview::preview, styles::{BannerSpec, BannerStyle}}, platform::ALL};
fn main() {
    let assets = Assets::from_dir(std::env::var("NSUI_ASSETS_DIR").unwrap()).unwrap();
    let out = std::path::PathBuf::from(std::env::args().nth(1).unwrap());
    std::fs::create_dir_all(&out).unwrap();
    let inner = image::open(std::env::args().nth(2).unwrap()).unwrap().to_rgba8();
    for p in ALL {
        for st in p.banner_styles() {
            let mut b = BannerSpec::for_platform(p);
            b.style = *st;
            b.inner = Some(inner.clone());
            let img = preview(&assets, &b).unwrap();
            img.save(out.join(format!("{}_{}.png", p.id(), st.id()))).unwrap();
            let _ = BannerStyle::Flat2d;
        }
    }
}
