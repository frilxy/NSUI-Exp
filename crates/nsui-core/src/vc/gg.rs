//! Virtual Console de Game Gear (Ultimate GG VC Injector de Asdolo, 2016).
//! La base es la VC de *Sonic 2*; la ROM va en `system/roms/GGSonic2_JUE_2012_09_12.GG.m`,
//! comprimida con zlib y cifrada con una clave sacada de MT19937 (`mdfCompressor`).
use md5::{Digest, Md5};

pub const ROM_PATH: &str = "system/roms/GGSonic2_JUE_2012_09_12.GG.m";
const SEED: &str = "25G/xpvTbsb+6";
const KEY_LEN: usize = 64;

/// MT19937 (el `RNG` de mdfCompressor).
struct Mt {
    mt: [u32; 624],
    mti: usize,
}

impl Mt {
    fn new(seed: u32) -> Self {
        let mut mt = [0u32; 624];
        mt[0] = seed;
        for i in 1..624 {
            mt[i] = 1812433253u32.wrapping_mul(mt[i - 1] ^ (mt[i - 1] >> 30)).wrapping_add(i as u32);
        }
        Mt { mt, mti: 624 }
    }

    fn by_array(key: &[u32]) -> Self {
        let mut s = Mt::new(19650218);
        let (mut i, mut j) = (1usize, 0usize);
        let n = 624usize;
        let mut k = n.max(key.len());
        while k > 0 {
            s.mt[i] = (s.mt[i] ^ (s.mt[i - 1] ^ (s.mt[i - 1] >> 30)).wrapping_mul(1664525)).wrapping_add(key[j]).wrapping_add(j as u32);
            i += 1;
            j += 1;
            if i >= n {
                s.mt[0] = s.mt[n - 1];
                i = 1;
            }
            if j >= key.len() {
                j = 0;
            }
            k -= 1;
        }
        k = n - 1;
        while k > 0 {
            s.mt[i] = (s.mt[i] ^ (s.mt[i - 1] ^ (s.mt[i - 1] >> 30)).wrapping_mul(1566083941)).wrapping_sub(i as u32);
            i += 1;
            if i >= n {
                s.mt[0] = s.mt[n - 1];
                i = 1;
            }
            k -= 1;
        }
        s.mt[0] = 0x8000_0000;
        s
    }

    fn next(&mut self) -> u32 {
        const MAG: [u32; 2] = [0, 0x9908_B0DF];
        if self.mti >= 624 {
            for kk in 0..624 {
                let y = (self.mt[kk] & 0x8000_0000) | (self.mt[(kk + 1) % 624] & 0x7FFF_FFFF);
                self.mt[kk] = self.mt[(kk + 397) % 624] ^ (y >> 1) ^ MAG[(y & 1) as usize];
            }
            self.mti = 0;
        }
        let mut y = self.mt[self.mti];
        self.mti += 1;
        y ^= y >> 11;
        y ^= (y << 7) & 0x9D2C_5680;
        y ^= (y << 15) & 0xEFC6_0000;
        y ^= y >> 18;
        y
    }
}

/// XOR con la clave de 64 bytes que sale de MD5(semilla + nombre de archivo).
fn obfuscate(buf: &mut [u8], file_name: &str) {
    let h = Md5::digest(format!("{SEED}{}", file_name.to_lowercase()).as_bytes());
    let key: Vec<u32> = h.chunks(4).map(|c| u32::from_le_bytes(c.try_into().unwrap())).collect();
    let mut rng = Mt::by_array(&key);
    let mut k = [0u8; KEY_LEN];
    for i in (0..KEY_LEN).step_by(4) {
        k[i..i + 4].copy_from_slice(&rng.next().to_le_bytes());
    }
    for (j, b) in buf.iter_mut().enumerate() {
        *b ^= k[j % KEY_LEN];
    }
}

/// Archivo `.GG.m` listo para el RomFS.
pub fn mdf(rom: &[u8]) -> Vec<u8> {
    let mut z = miniz_oxide::deflate::compress_to_vec_zlib(rom, 10);
    let name = ROM_PATH.rsplit('/').next().unwrap();
    obfuscate(&mut z, name);
    let mut out = b"mdf\0".to_vec();
    out.extend_from_slice(&(rom.len() as u32).to_le_bytes());
    out.extend_from_slice(&z);
    out
}

/// Inverso de [`mdf`] (para comprobar).
pub fn unmdf(data: &[u8]) -> Option<Vec<u8>> {
    if data.len() < 8 || &data[..4] != b"mdf\0" {
        return None;
    }
    let mut z = data[8..].to_vec();
    obfuscate(&mut z, ROM_PATH.rsplit('/').next().unwrap());
    miniz_oxide::inflate::decompress_to_vec_zlib(&z).ok()
}

#[cfg(test)]
mod tests {
    #[test]
    fn ida_y_vuelta() {
        let rom: Vec<u8> = (0..300_000u32).map(|i| (i * 7 % 253) as u8).collect();
        assert_eq!(super::unmdf(&super::mdf(&rom)).unwrap(), rom);
    }
}
