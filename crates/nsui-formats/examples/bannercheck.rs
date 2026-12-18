//! Desarma un banner.bnr y lo vuelve a armar (LZ11 + CBMD) para comparar con 3dstool.
use nsui_formats::{banner_build::build_banner, lz11::*};
fn main() -> Result<(), Box<dyn std::error::Error>> {
    let b = std::fs::read(std::env::args().nth(1).unwrap())?;
    let cg0 = u32::from_le_bytes(b[8..12].try_into()?) as usize;
    let cw = u32::from_le_bytes(b[0x84..0x88].try_into()?) as usize;
    let cgfx = decompress_lz11(&b[cg0..cw])?;
    println!("CGFX {} bytes; CWAV en 0x{cw:X}", cgfx.len());
    let t = std::time::Instant::now();
    let comp = compress_lz11(&cgfx);
    println!("LZ11 en {:?}: {} bytes, idéntico al de 3dstool: {}", t.elapsed(), comp.len(), b[cg0..cg0 + comp.len()] == comp[..]);
    let rebuilt = build_banner(&b[..0x88], &[Some(&cgfx)], &b[cw..])?;
    println!("banner rearmado idéntico: {}", rebuilt == b);
    Ok(())
}
