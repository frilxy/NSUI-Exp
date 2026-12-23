//! Descifrado de cartuchos de Neo Geo. Port de `Protection.cs`/`protection.js` de neo3ds (GPL-2.0),
//! que a su vez sigue a MAME (S. Smith, David Haywood, Fabio Priuli, Razoola, Mr.K; BSD-3-Clause).
//! Los programas de 68000 están aquí en palabras little-endian.
use crate::tablas::{self as t, Sma};
use crate::Regiones;

/// Reordena bits: `bits[0]` es el origen del bit más alto del resultado.
fn bits(v: u32, bits: &[u32]) -> u32 {
    bits.iter().fold(0, |r, b| (r << 1) | ((v >> b) & 1))
}
fn palabra(p: &[u8], i: usize) -> u32 {
    p[2 * i] as u32 | (p[2 * i + 1] as u32) << 8
}
fn pon(p: &mut [u8], i: usize, w: u32) {
    p[2 * i] = w as u8;
    p[2 * i + 1] = (w >> 8) as u8;
}

// ---------- CMC42 / CMC50 (gráficos, texto y sonido)

#[allow(clippy::too_many_arguments)]
fn cmc_par(c0: u8, c1: u8, hi: &[u8; 256], lo: &[u8; 256], t1: &[u8; 256], a07: &[u8; 256], b: usize, invertir: bool) -> (u8, u8) {
    let (l, h) = (b & 0xFF, (b >> 8) & 0xFF);
    let tmp = t1[l ^ a07[h] as usize];
    let x0 = (hi[h] & 0xFE) | (tmp & 1);
    let x1 = (tmp & 0xFE) | (lo[h] & 1);
    if invertir { (c1 ^ x0, c0 ^ x1) } else { (c0 ^ x0, c1 ^ x1) }
}

fn graficos(rom: &mut [u8], extra: usize, cmc50: bool) {
    let (t03, t12, u03, u12) = if cmc50 {
        (&t::KOF2000_TYPE0_T03, &t::KOF2000_TYPE0_T12, &t::KOF2000_TYPE1_T03, &t::KOF2000_TYPE1_T12)
    } else {
        (&t::KOF99_TYPE0_T03, &t::KOF99_TYPE0_T12, &t::KOF99_TYPE1_T03, &t::KOF99_TYPE1_T12)
    };
    let (a1, a2, b1, b2, a07) = if cmc50 {
        (&t::KOF2000_ADDRESS815_XOR1, &t::KOF2000_ADDRESS815_XOR2, &t::KOF2000_ADDRESS1623_XOR1, &t::KOF2000_ADDRESS1623_XOR2, &t::KOF2000_ADDRESS07_XOR)
    } else {
        (&t::KOF99_ADDRESS815_XOR1, &t::KOF99_ADDRESS815_XOR2, &t::KOF99_ADDRESS1623_XOR1, &t::KOF99_ADDRESS1623_XOR2, &t::KOF99_ADDRESS07_XOR)
    };
    let palabras = rom.len() / 4;
    let mut buf = vec![0u8; rom.len()];
    for r in 0..palabras {
        let s = &rom[4 * r..4 * r + 4];
        let (o0, o3) = cmc_par(s[0], s[3], t03, t12, u03, a07, r, (r >> 8) & 1 != 0);
        let (o1, o2) = cmc_par(s[1], s[2], t12, t03, u12, a07, r, ((r >> 16) ^ b2[(r >> 8) & 0xFF] as usize) & 1 != 0);
        buf[4 * r..4 * r + 4].copy_from_slice(&[o0, o1, o2, o3]);
    }
    for r in 0..palabras {
        let mut b = r ^ extra;
        b ^= (a1[(b >> 16) & 0xFF] as usize) << 8;
        b ^= (a2[b & 0xFF] as usize) << 8;
        b ^= (b1[b & 0xFF] as usize) << 16;
        b ^= (b2[(b >> 8) & 0xFF] as usize) << 16;
        b ^= a07[(b >> 8) & 0xFF] as usize;
        b = match rom.len() {
            0x300_0000 if r < 0x80_0000 => b & 0x7F_FFFF,
            0x300_0000 => 0x80_0000 + (b & 0x3F_FFFF),
            0x600_0000 if r < 0x100_0000 => b & 0xFF_FFFF,
            0x600_0000 => 0x100_0000 + (b & 0x3F_FFFF),
            _ => b & (palabras - 1),
        };
        rom[4 * r..4 * r + 4].copy_from_slice(&buf[4 * b..4 * b + 4]);
    }
}

/// La capa de texto de los cartuchos CMC va al final de los gráficos.
fn texto(rom: &[u8], fix: &mut [u8]) {
    let base = rom.len() - fix.len();
    for (i, f) in fix.iter_mut().enumerate() {
        *f = rom[base + (i & !0x1F) + ((i & 7) << 2) + ((!i & 8) >> 2) + ((i & 0x10) >> 4)];
    }
}

fn m1_direccion(dir: usize, clave: u32) -> usize {
    let bloque = (dir >> 16) & 7;
    let mut a = (dir & 0xFFFF) as u32;
    a ^= bits(clave, &[12, 0, 2, 4, 8, 15, 7, 13, 10, 1, 3, 6, 11, 9, 14, 5]);
    let mut p = M1_PERM[bloque];
    p.reverse();
    a = bits(a, &p);
    a ^= t::M1_ADDRESS07_XOR[(a >> 8) as usize & 0xFF] as u32;
    a ^= (t::M1_ADDRESS815_XOR[a as usize & 0xFF] as u32) << 8;
    a = bits(a, &[7, 15, 14, 6, 5, 13, 12, 4, 11, 3, 10, 2, 9, 1, 8, 0]);
    (bloque << 16) | a as usize
}

fn m1(cifrado: &[u8]) -> Vec<u8> {
    let clave = cifrado[..0x10000].iter().map(|&b| b as u32).sum::<u32>() & 0xFFFF;
    (0..0x80000).map(|i| cifrado[m1_direccion(i, clave)]).collect()
}

// ---------- SMA (KOF99, Garou, Metal Slug 3, KOF2000)

fn sma_datos(p: &mut [u8], b: &[u32]) {
    for a in 0x80000..0x80000 + 0x400000 {
        let w = bits(palabra(p, a), b);
        pon(p, a, w);
    }
}
fn sma_bancos(p: &mut [u8], largo: usize, bloque: usize, b: &[u32]) {
    for i in (0..largo).step_by(bloque) {
        let en = 0x100000 + i;
        let copia = p[en..en + bloque].to_vec();
        for j in 0..bloque / 2 {
            let s = bits(j as u32, b) as usize;
            p[en + 2 * j..en + 2 * j + 2].copy_from_slice(&copia[2 * s..2 * s + 2]);
        }
    }
}
fn sma_fijo(p: &mut [u8], desde: usize, b: &[u32]) {
    for i in 0..0x60000 {
        let w = palabra(p, desde / 2 + bits(i as u32, b) as usize);
        pon(p, i, w);
    }
}

// ---------- PCM2 (sonido)

fn pcm2_mitades(ym: &mut [u8], valor: usize) {
    let (n, mitad) = (valor / 2, valor / 4);
    let largo = ym.len() / valor * valor;
    for b in ym[..largo].chunks_exact_mut(valor) {
        let mut copia = [0u8; 16];
        copia[..valor].copy_from_slice(b);
        for j in 0..n {
            b[2 * j] = copia[2 * (j ^ mitad)];
            b[2 * j + 1] = copia[2 * (j ^ mitad) + 1];
        }
    }
}
fn pcm2_mezcla(ym: &mut [u8], v: usize) {
    let buf = ym[..0x1000000].to_vec();
    for i in 0..0x1000000usize {
        // Intercambia los bits 0 y 16 (bitswap de MAME).
        let j = ((i & 0xFE_FFFE) | ((i & 1) << 16) | ((i >> 16) & 1)) ^ PCM2_ADDRS[v][1];
        let d = (i + PCM2_ADDRS[v][0]) & 0xFF_FFFF;
        ym[j] = buf[d] ^ PCM2_XOR[v][j & 7];
    }
}

// ---------- KOF2002 y parecidos (bloques del programa)

fn bloques(p: &mut [u8], ini: usize, largo: usize, orden: &[usize]) {
    let copia = p[ini..ini + largo].to_vec();
    for (i, &s) in orden.iter().enumerate() {
        p[ini + i * 0x80000..ini + (i + 1) * 0x80000].copy_from_slice(&copia[s..s + 0x80000]);
    }
}

// ---------- PVC (Metal Slug 5, SVC Chaos, KOF2003)

fn pvc_xor(rom: &mut [u8], x1: &[u8; 32], x2: &[u8; 32]) {
    for (i, b) in rom[..0x100000].iter_mut().enumerate() {
        *b ^= x1[i % 32];
    }
    for (i, b) in rom[0x100000..0x800000].iter_mut().enumerate() {
        *b ^= x2[i % 32];
    }
}
fn pvc_bits(rom: &mut [u8], b: &[u32]) {
    for c in rom[0x100000..0x800000].chunks_exact_mut(4) {
        let w = bits(c[1] as u32 | (c[2] as u32) << 8, b);
        c[1] = w as u8;
        c[2] = (w >> 8) as u8;
    }
}
fn pvc_mezcla(rom: &mut [u8], megas: usize, bajos: &[u32], xor: usize, medios: &[u32]) {
    let fin = megas * 0x100000;
    let orig = rom[..fin].to_vec();
    let mut buf = vec![0u8; fin];
    for i in 0..0x10 {
        let o = bits(i as u32, bajos) as usize * 0x10000;
        buf[i * 0x10000..(i + 1) * 0x10000].copy_from_slice(&orig[o..o + 0x10000]);
    }
    for i in (0x100000..fin).step_by(0x100) {
        let o = (i & 0xF000FF) + ((i & 0xF00) ^ xor) + ((bits(((i & 0xFF000) >> 12) as u32, medios) as usize) << 12);
        buf[i..i + 0x100].copy_from_slice(&orig[o..o + 0x100]);
    }
    // El último mega pasa a ser el segundo.
    rom[..0x100000].copy_from_slice(&buf[..0x100000]);
    rom[0x100000..0x200000].copy_from_slice(&buf[fin - 0x100000..]);
    rom[0x200000..fin].copy_from_slice(&buf[0x100000..fin - 0x100000]);
}
fn pvc_xor_cola(rom: &mut [u8]) {
    for i in 0..0x100000 {
        rom[0x800000 + i] ^= rom[0x100002 | i];
    }
}

// ---------- SVC Chaos Plus (el único bootleg que admite neo3ds)

fn svcplus_programa(rom: &mut [u8]) {
    let copia = rom.to_vec();
    for i in 0..rom.len() / 2 {
        let mut o = bits((i & 0xFFFFF) as u32, &[0x17, 0x16, 0x15, 0x14, 0x13, 0, 1, 2, 0xF, 0xE, 0xD, 0xC, 0xB, 0xA, 9, 8, 7, 6, 5, 4, 3, 0x10, 0x11, 0x12]) as usize;
        o ^= 0x0F0007;
        o += i & 0xFF00000;
        rom[2 * i..2 * i + 2].copy_from_slice(&copia[2 * o..2 * o + 2]);
    }
    let copia = rom.to_vec();
    for (i, s) in [0usize, 3, 2, 5, 4, 1].into_iter().enumerate() {
        rom[i << 20..(i + 1) << 20].copy_from_slice(&copia[s << 20..(s + 1) << 20]);
    }
}
fn svcplus_graficos(spr: &mut [u8]) {
    const IDX: [usize; 16] = [0, 1, 0, 1, 2, 3, 2, 3, 3, 4, 3, 4, 4, 5, 4, 5];
    const S4: [[u32; 4]; 6] = [[3, 0, 1, 2], [2, 3, 0, 1], [1, 2, 3, 0], [0, 1, 2, 3], [3, 2, 1, 0], [3, 0, 2, 1]];
    let copia = spr.to_vec();
    for i in 0..spr.len() / 0x80 {
        let s = S4[IDX[(i & 0xF00) >> 8]];
        let o = bits((i & 0xFF) as u32, &[7, 6, 5, 4, s[3], s[2], s[1], s[0]]) as usize + (i & 0xFFFFF00);
        spr[i * 0x80..(i + 1) * 0x80].copy_from_slice(&copia[o * 0x80..(o + 1) * 0x80]);
    }
}
fn mitades_texto(fix: &mut [u8]) {
    for c in fix.chunks_exact_mut(16) {
        let (a, b) = c.split_at_mut(8);
        a.swap_with_slice(b);
    }
}

// ---------- Metal Slug X: quita las comprobaciones de protección

fn mslugx(p: &mut [u8]) {
    const NOP: u32 = 0x4E71;
    for i in 0..(p.len() / 2).saturating_sub(3) {
        if palabra(p, i) == 0x0243 && palabra(p, i + 1) == 1 && palabra(p, i + 2) == 0x6600 {
            pon(p, i + 2, NOP);
            pon(p, i + 3, NOP);
        }
    }
    for a in [0x3BDC, 0x3BDE, 0x3BE0, 0x3C0C, 0x3C0E, 0x3C10, 0x3C36, 0x3C38] {
        pon(p, a / 2, NOP);
    }
}

// ---------- Tablas y programas por juego (generados desde protection.js)

const M1_PERM: [[u32; 16]; 8] = [
  [15, 14, 10, 7, 1, 2, 3, 8, 0, 12, 11, 13, 6, 9, 5, 4],
  [7, 1, 8, 11, 15, 9, 2, 3, 5, 13, 4, 14, 10, 0, 6, 12],
  [8, 6, 14, 3, 10, 7, 15, 1, 4, 0, 2, 5, 13, 11, 12, 9],
  [2, 8, 15, 9, 3, 4, 11, 7, 13, 6, 0, 10, 1, 12, 14, 5],
  [1, 13, 6, 15, 14, 3, 8, 10, 9, 4, 7, 12, 5, 2, 0, 11],
  [11, 15, 3, 4, 7, 0, 9, 2, 6, 14, 12, 1, 8, 5, 10, 13],
  [10, 5, 13, 8, 6, 15, 1, 14, 11, 9, 3, 0, 12, 7, 4, 2],
  [9, 3, 7, 0, 2, 12, 4, 11, 14, 10, 5, 8, 15, 13, 1, 6],
];

fn sma_programa(cart: &str, p: &mut [u8]) {
    match cart {
        "sma_kof99" => {
            sma_datos(p, &[13, 7, 3, 0, 9, 4, 5, 6, 1, 12, 8, 14, 10, 11, 2, 15]);
            sma_bancos(p, 0x600000, 0x800, &[6, 2, 4, 9, 8, 3, 1, 7, 0, 5]);
            sma_fijo(p, 0x700000, &[18, 11, 6, 14, 17, 16, 5, 8, 10, 12, 0, 4, 3, 2, 7, 9, 15, 13, 1]);
        }
        "sma_garou" => {
            sma_datos(p, &[13, 12, 14, 10, 8, 2, 3, 1, 5, 9, 11, 4, 15, 0, 6, 7]);
            sma_fijo(p, 0x710000, &[18, 4, 5, 16, 14, 7, 9, 6, 13, 17, 15, 3, 1, 2, 12, 11, 8, 10, 0]);
            sma_bancos(p, 0x800000, 0x8000, &[9, 4, 8, 3, 13, 6, 2, 7, 0, 12, 1, 11, 10, 5]);
        }
        "sma_garouh" => {
            sma_datos(p, &[14, 5, 1, 11, 7, 4, 10, 15, 3, 12, 8, 13, 0, 2, 9, 6]);
            sma_fijo(p, 0x7F8000, &[18, 5, 16, 11, 2, 6, 7, 17, 3, 12, 8, 14, 4, 0, 9, 1, 10, 15, 13]);
            sma_bancos(p, 0x800000, 0x8000, &[12, 8, 1, 7, 11, 3, 13, 10, 6, 9, 5, 4, 0, 2]);
        }
        "sma_mslug3" => {
            sma_datos(p, &[4, 11, 14, 3, 1, 13, 0, 7, 2, 8, 12, 15, 10, 9, 5, 6]);
            sma_fijo(p, 0x5D0000, &[18, 15, 2, 1, 13, 3, 0, 9, 6, 16, 4, 11, 5, 7, 12, 17, 14, 10, 8]);
            sma_bancos(p, 0x800000, 0x10000, &[2, 11, 0, 14, 6, 4, 13, 8, 9, 3, 10, 7, 5, 12, 1]);
        }
        "sma_mslug3a" => {
            sma_datos(p, &[2, 11, 12, 14, 9, 3, 1, 4, 13, 7, 6, 8, 10, 15, 0, 5]);
            sma_fijo(p, 0x5D0000, &[18, 1, 16, 14, 7, 17, 5, 8, 4, 15, 6, 3, 2, 0, 13, 10, 12, 9, 11]);
            sma_bancos(p, 0x800000, 0x10000, &[12, 0, 11, 3, 4, 13, 6, 8, 14, 7, 5, 2, 10, 9, 1]);
        }
        "sma_kof2k" => {
            sma_datos(p, &[12, 8, 11, 3, 15, 14, 7, 0, 10, 13, 6, 5, 9, 2, 1, 4]);
            sma_bancos(p, 0x63A000, 0x800, &[4, 1, 3, 8, 6, 2, 7, 0, 9, 5]);
            sma_fijo(p, 0x73A000, &[18, 8, 4, 15, 13, 3, 14, 16, 2, 6, 17, 7, 12, 10, 0, 5, 11, 1, 9]);
        }
        _ => {}
    }
}

const PVC_XOR_A: [u8; 32] = [0xC2, 0x4B, 0x74, 0xFD, 0x0B, 0x34, 0xEB, 0xD7, 0x10, 0x6D, 0xF9, 0xCE, 0x5D, 0xD5, 0x61, 0x29, 0xF5, 0xBE, 0x0D, 0x82, 0x72, 0x45, 0x0F, 0x24, 0xB3, 0x34, 0x1B, 0x99, 0xEA, 0x09, 0xF3, 0x03];
const PVC_XOR_B: [u8; 32] = [0x3B, 0x6A, 0xF7, 0xB7, 0xE8, 0xA9, 0x20, 0x99, 0x9F, 0x39, 0x34, 0x0C, 0xC3, 0x9A, 0xA5, 0xC8, 0xB8, 0x18, 0xCE, 0x56, 0x94, 0x44, 0xE3, 0x7A, 0xF7, 0xDD, 0x42, 0xF0, 0x18, 0x60, 0x92, 0x9F];
const PCM2_ADDRS: [[usize; 2]; 7] = [
  [0x000000, 0x0A5000], [0xFFCE20, 0x001000], [0xFE2CF6, 0x04E001], [0xFFAC28, 0x0C2000],
  [0xFEB2C0, 0x000A000], [0xFF14EA, 0x0A7001], [0xFFB440, 0x002000],
];
const PCM2_XOR: [[u8; 8]; 7] = [
  [0xF9, 0xE0, 0x5D, 0xF3, 0xEA, 0x92, 0xBE, 0xEF], [0xC4, 0x83, 0xA8, 0x5F, 0x21, 0x27, 0x64, 0xAF],
  [0xC3, 0xFD, 0x81, 0xAC, 0x6D, 0xE7, 0xBF, 0x9E], [0xC3, 0xFD, 0x81, 0xAC, 0x6D, 0xE7, 0xBF, 0x9E],
  [0xCB, 0x29, 0x7D, 0x43, 0xD2, 0x3A, 0xC2, 0xB4], [0x4B, 0xA4, 0x63, 0x46, 0xF0, 0x91, 0xEA, 0x62],
  [0x4B, 0xA4, 0x63, 0x46, 0xF0, 0x91, 0xEA, 0x62],
];

fn pvc_programa(cual: &str, rom: &mut [u8]) {
    match cual {
        "mslug5" => {
            pvc_xor(rom, &PVC_XOR_A, &[0x36, 0x09, 0xB0, 0x64, 0x95, 0x0F, 0x90, 0x42, 0x6E, 0x0F, 0x30, 0xF6, 0xE5, 0x08, 0x30, 0x64, 0x08, 0x04, 0x00, 0x2F, 0x72, 0x09, 0xA0, 0x13, 0xC9, 0x0B, 0xA0, 0x3E, 0xC2, 0x00, 0x40, 0x2B]);
            pvc_bits(rom, &[15, 14, 13, 12, 10, 11, 8, 9, 6, 7, 4, 5, 3, 2, 1, 0]);
            pvc_mezcla(rom, 8, &[7, 6, 5, 4, 1, 0, 3, 2], 0x0700, &[5, 4, 7, 6, 1, 0, 3, 2]);
        }
        "svc" => {
            pvc_xor(rom, &PVC_XOR_B, &[0x69, 0x0B, 0x60, 0xD6, 0x4F, 0x01, 0x40, 0x1A, 0x9F, 0x0B, 0xF0, 0x75, 0x58, 0x0E, 0x60, 0xB4, 0x14, 0x04, 0x20, 0xE4, 0xB9, 0x0D, 0x10, 0x89, 0xEB, 0x07, 0x30, 0x90, 0x50, 0x0E, 0x20, 0x26]);
            pvc_bits(rom, &[15, 14, 13, 12, 10, 11, 8, 9, 6, 7, 4, 5, 3, 2, 1, 0]);
            pvc_mezcla(rom, 8, &[7, 6, 5, 4, 2, 3, 0, 1], 0x0A00, &[4, 5, 6, 7, 1, 0, 3, 2]);
        }
        "kof2003" => {
            pvc_xor_cola(rom);
            pvc_xor(rom, &PVC_XOR_B, &[0x2F, 0x02, 0x60, 0xBB, 0x77, 0x01, 0x30, 0x08, 0xD8, 0x01, 0xA0, 0xDF, 0x37, 0x0A, 0xF0, 0x65, 0x28, 0x03, 0xD0, 0x23, 0xD3, 0x03, 0x70, 0x42, 0xBB, 0x06, 0xF0, 0x28, 0xBA, 0x0F, 0xF0, 0x7A]);
            pvc_bits(rom, &[15, 14, 13, 12, 5, 4, 7, 6, 9, 8, 11, 10, 3, 2, 1, 0]);
            pvc_mezcla(rom, 9, &[7, 6, 5, 4, 0, 1, 2, 3], 0x0800, &[4, 5, 6, 7, 1, 0, 3, 2]);
        }
        "kof2003h" => {
            pvc_xor_cola(rom);
            pvc_xor(rom, &PVC_XOR_A, &[0x2B, 0x09, 0xD0, 0x7F, 0x51, 0x0B, 0x10, 0x4C, 0x5B, 0x07, 0x70, 0x9D, 0x3E, 0x0B, 0xB0, 0xB6, 0x54, 0x09, 0xE0, 0xCC, 0x3D, 0x0D, 0x80, 0x99, 0x87, 0x03, 0x90, 0x82, 0xFE, 0x04, 0x20, 0x18]);
            pvc_bits(rom, &[15, 14, 13, 12, 10, 11, 8, 9, 6, 7, 4, 5, 3, 2, 1, 0]);
            pvc_mezcla(rom, 9, &[7, 6, 5, 4, 1, 0, 3, 2], 0x0400, &[6, 7, 4, 5, 0, 1, 2, 3]);
        }
        _ => {}
    }
}

pub fn admitido(c: &str) -> bool {
    matches!(c, "rom" | "rom_mslugx" | "cmc50_kof2001" | "cmc50_kof2000n" | "pvc_mslug5" | "pvc_svc" | "pvc_kf2k3" | "pvc_kf2k3h" | "boot_svcplus")
        || ["cmc42_", "sma_", "pcm2_", "k2k2_"].iter().any(|x| c.starts_with(x))
}

/// Cómo cambia de banco la capa de texto (0 = no, 1 = Garou, 2 = KOF2000).
pub fn banco_texto(c: &str) -> u8 {
    match c {
        "cmc50_kof2000n" | "sma_kof2k" | "k2k2_matrim" | "pvc_svc" | "pvc_kf2k3" | "pvc_kf2k3h" => 2,
        "pcm2_ms4p" | "k2k2_kof2k2" | "k2k2_kf2k2p" => 0,
        _ if ["cmc42_", "cmc50_", "sma_", "pcm2_", "k2k2_", "pvc_"].iter().any(|x| c.starts_with(x)) => 1,
        _ => 0,
    }
}

/// Descifra las regiones en su lugar. `None` si falta una región; `Some(Some(_))` en los cartuchos SMA.
pub fn aplicar(cart: &str, r: &mut Regiones) -> Option<Option<&'static Sma>> {
    // (clave de gráficos, ¿CMC50?, ¿descifrar la capa de texto?)
    let cmc = match cart {
        "cmc42_kof99k" | "sma_kof99" => (0x00, false, true),
        "cmc42_mslug3h" | "sma_mslug3" | "sma_mslug3a" => (0xAD, false, true),
        "cmc42_zupapa" => (0xBD, false, true),
        "cmc42_ganryu" => (0x07, false, true),
        "cmc42_s1945p" => (0x05, false, true),
        "cmc42_preisle2" => (0x9F, false, true),
        "cmc42_bangbead" => (0xF8, false, true),
        "cmc42_nitd" => (0xFF, false, true),
        "cmc42_sengoku3" => (0xFE, false, true),
        "sma_garou" | "sma_garouh" => (0x06, false, true),
        "cmc50_kof2001" => (0x1E, true, true),
        "cmc50_kof2000n" | "sma_kof2k" => (0x00, true, true),
        "pcm2_mslug4" => (0x31, true, true),
        "pcm2_ms4p" => (0x31, true, false),
        "pcm2_rotd" => (0x3F, true, true),
        "pcm2_pnyaa" => (0x2E, true, true),
        "k2k2_kof2k2" => (0xEC, true, true),
        "k2k2_kf2k2p" => (0xEC, true, false),
        "k2k2_matrim" => (0x6A, true, true),
        "k2k2_samsh5" => (0x0F, true, true),
        "k2k2_sams5s" => (0x0D, true, true),
        "pvc_mslug5" => (0x19, true, true),
        "pvc_svc" => (0x57, true, true),
        "pvc_kf2k3" | "pvc_kf2k3h" => (0x9D, true, true),
        "rom" => return Some(None),
        "rom_mslugx" => {
            mslugx(r.get_mut("maincpu")?);
            return Some(None);
        }
        "boot_svcplus" => {
            let p = r.get_mut("maincpu")?;
            svcplus_programa(p);
            pon(p, 0x0F8016 / 2, 0x33C1);
            svcplus_graficos(r.get_mut("sprites")?);
            mitades_texto(r.get_mut("fixed")?);
            return Some(None);
        }
        _ => return None,
    };

    let p = r.get_mut("maincpu")?;
    match cart {
        c if c.starts_with("sma_") => sma_programa(c, p),
        "k2k2_kof2k2" | "k2k2_kf2k2p" | "k2k2_matrim" => bloques(p, 0x100000, 0x400000, &[0x100000, 0x280000, 0x300000, 0x180000, 0x000000, 0x380000, 0x200000, 0x080000]),
        "k2k2_samsh5" => bloques(p, 0, 0x800000, &[
            0x000000, 0x080000, 0x700000, 0x680000, 0x500000, 0x180000, 0x200000, 0x480000, 0x300000, 0x780000, 0x600000, 0x280000, 0x100000, 0x580000, 0x400000, 0x380000,
        ]),
        "k2k2_sams5s" => bloques(p, 0, 0x800000, &[
            0x000000, 0x080000, 0x500000, 0x480000, 0x600000, 0x580000, 0x700000, 0x280000, 0x100000, 0x680000, 0x400000, 0x780000, 0x200000, 0x380000, 0x300000, 0x180000,
        ]),
        "pvc_mslug5" => pvc_programa("mslug5", p),
        "pvc_svc" => pvc_programa("svc", p),
        "pvc_kf2k3" => pvc_programa("kof2003", p),
        "pvc_kf2k3h" => pvc_programa("kof2003h", p),
        _ => {}
    }

    let (clave, cmc50, con_texto) = cmc;
    if cmc50 {
        let claro = m1(r.get("audiocrypt")?);
        r.insert("m1".into(), claro);
    }
    let mut spr = r.remove("sprites")?;
    graficos(&mut spr, clave, cmc50);
    if con_texto {
        texto(&spr, r.get_mut("fixed")?);
    }
    r.insert("sprites".into(), spr);

    let mezcla = match cart {
        "k2k2_kof2k2" | "k2k2_kf2k2p" => Some(0),
        "k2k2_matrim" => Some(1),
        "pvc_mslug5" => Some(2),
        "pvc_svc" => Some(3),
        "k2k2_samsh5" => Some(4),
        "pvc_kf2k3" | "pvc_kf2k3h" => Some(5),
        "k2k2_sams5s" => Some(6),
        _ => None,
    };
    if let Some(v) = mezcla {
        pcm2_mezcla(r.get_mut("ymsnd:adpcma")?, v);
    }
    match cart {
        "pcm2_mslug4" | "pcm2_ms4p" => pcm2_mitades(r.get_mut("ymsnd:adpcma")?, 8),
        "pcm2_rotd" => pcm2_mitades(r.get_mut("ymsnd:adpcma")?, 16),
        "pcm2_pnyaa" => pcm2_mitades(r.get_mut("ymsnd:adpcma")?, 4),
        _ => {}
    }
    Some(t::SMA.iter().find(|s| s.nombre == cart))
}
