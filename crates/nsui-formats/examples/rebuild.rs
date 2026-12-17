//! Reempaqueta el NCCH de un CIA con el armador de NSUI-Exp y compara con el original.
//! Uso: cargo run --release --example rebuild -- original.cia
use nsui_formats::{cia::Cia, cia_build::*, sha256_hex};
fn main() -> Result<(), Box<dyn std::error::Error>> {
    let path = std::env::args().nth(1).unwrap();
    let data = std::fs::read(&path)?;
    let cia = Cia::parse(&data)?;
    let ncch = cia.content(0)?;
    let opt = CiaBuildOptions {
        cert_chain: data[cia.cert_range.clone()].to_vec(),
        minor: 0,
        micro: 0,
        title_key: cia.ticket.title_key,
        ticket_id: cia.ticket.ticket_id,
    };
    let t = std::time::Instant::now();
    let out = build_cia(ncch, &opt)?;
    println!("armado en {:?}, {} bytes (original {})", t.elapsed(), out.len(), data.len());
    println!("idéntico byte por byte:     {}", out == data);
    println!("normalizado original: {}", sha256_hex(&normalize_cia(&data)));
    println!("normalizado Rust:     {}", sha256_hex(&normalize_cia(&out)));
    let n = out.len().min(data.len());
    let diffs: Vec<usize> = (0..n).filter(|&i| out[i] != data[i]).collect();
    if !diffs.is_empty() {
        println!("{} bytes distintos; primeros: {:X?}", diffs.len(), &diffs[..diffs.len().min(16)]);
    }
    Ok(())
}
