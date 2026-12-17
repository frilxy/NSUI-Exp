use nsui_formats::{bytes::u32le, cia::Cia, exefs::ExeFs, lz, ncch::Ncch};
fn main() -> Result<(), Box<dyn std::error::Error>> {
    for p in std::env::args().skip(1) {
        let data = std::fs::read(&p)?;
        let cia = Cia::parse(&data)?;
        let ncch = Ncch::parse(cia.content(0)?)?;
        let x = ncch.exheader_bytes()?.unwrap();
        let (tp, rp, _dp) = (u32le(x, 0x14)?, u32le(x, 0x24)?, u32le(x, 0x34)?);
        let (ts, rs, ds) = (u32le(x, 0x18)?, u32le(x, 0x28)?, u32le(x, 0x38)?);
        let expected = (tp + rp) as usize * 0x1000 + ds as usize;
        let exefs = ExeFs::parse(ncch.exefs()?.unwrap())?;
        let code = exefs.get(".code").unwrap();
        let comp = ncch.exheader.as_ref().unwrap().compressed_code;
        let out = if comp { lz::blz_decompress(code.data)? } else { code.data.to_vec() };
        println!("{:<34} comprimido={comp:<5} code={:>8} esperado~{:>8} (text {ts} ro {rs} data {ds}) {}", p.rsplit('/').next().unwrap(), out.len(), expected,
            if out.len() >= expected && out.len() < expected + 0x1000 { "OK" } else { "REVISAR" });
    }
    Ok(())
}
