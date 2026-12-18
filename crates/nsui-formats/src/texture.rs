//! Codificadores de texturas de la 3DS (en mosaicos de 8×8 con orden Morton),
//! iguales a `Textures.FromBitmap` de NSUI. Entrada: RGBA8 sin premultiplicar,
//! fila por fila, ancho y alto múltiplos de 8.
const TILE_ORDER: [usize; 16] = [0, 1, 4, 5, 2, 3, 6, 7, 8, 9, 12, 13, 10, 11, 14, 15];

#[inline]
fn tile_index(x: usize, y: usize) -> usize {
    TILE_ORDER[x % 4 + y % 4 * 4] + 16 * (x / 4) + 32 * (y / 4)
}

fn for_each_tile(w: usize, h: usize, mut f: impl FnMut(usize, usize, usize, usize)) {
    // f(tile_number, idx_in_tile, x, y)
    let mut t = 0;
    for ty in (0..h).step_by(8) {
        for tx in (0..w).step_by(8) {
            for k in 0..64 {
                let (x, y) = (k % 8, k / 8);
                f(t, tile_index(x, y), tx + x, ty + y);
            }
            t += 1;
        }
    }
}

#[inline]
fn px(rgba: &[u8], w: usize, x: usize, y: usize) -> [u8; 4] {
    let i = (y * w + x) * 4;
    [rgba[i], rgba[i + 1], rgba[i + 2], rgba[i + 3]]
}

#[inline]
fn scale(c: u8, bits: u32) -> u16 {
    let max = (1u32 << bits) - 1;
    ((c as u32 * max + 127) / 255) as u16
}

pub fn encode_rgb565(rgba: &[u8], w: usize, h: usize) -> Vec<u8> {
    let mut out = vec![0u8; w * h * 2];
    for_each_tile(w, h, |t, i, x, y| {
        let [r, g, b, _] = px(rgba, w, x, y);
        let v = scale(r, 5) << 11 | scale(g, 6) << 5 | scale(b, 5);
        out[t * 128 + i * 2..t * 128 + i * 2 + 2].copy_from_slice(&v.to_le_bytes());
    });
    out
}

pub fn encode_rgba8(rgba: &[u8], w: usize, h: usize) -> Vec<u8> {
    let mut out = vec![0u8; w * h * 4];
    for_each_tile(w, h, |t, i, x, y| {
        let [r, g, b, a] = px(rgba, w, x, y);
        out[t * 256 + i * 4..t * 256 + i * 4 + 4].copy_from_slice(&[a, b, g, r]);
    });
    out
}

/// RGB8 de NSUI (bytes B, G, R).
pub fn encode_rgb8(rgba: &[u8], w: usize, h: usize) -> Vec<u8> {
    let mut out = vec![0u8; w * h * 3];
    for_each_tile(w, h, |t, i, x, y| {
        let [r, g, b, _] = px(rgba, w, x, y);
        out[t * 192 + i * 3..t * 192 + i * 3 + 3].copy_from_slice(&[b, g, r]);
    });
    out
}

/// LA8 de NSUI: alfa y luminancia = (R+G+B)/3 (división entera).
pub fn encode_la8(rgba: &[u8], w: usize, h: usize) -> Vec<u8> {
    let mut out = vec![0u8; w * h * 2];
    for_each_tile(w, h, |t, i, x, y| {
        let [r, g, b, a] = px(rgba, w, x, y);
        out[t * 128 + i * 2] = a;
        out[t * 128 + i * 2 + 1] = ((r as u32 + g as u32 + b as u32) / 3) as u8;
    });
    out
}

pub fn decode_rgba8(d: &[u8], w: usize, h: usize) -> Vec<u8> {
    let mut out = vec![0u8; w * h * 4];
    for_each_tile(w, h, |t, i, x, y| {
        let s = &d[t * 256 + i * 4..t * 256 + i * 4 + 4];
        out[(y * w + x) * 4..(y * w + x) * 4 + 4].copy_from_slice(&[s[3], s[2], s[1], s[0]]);
    });
    out
}

pub fn decode_la8(d: &[u8], w: usize, h: usize) -> Vec<u8> {
    let mut out = vec![0u8; w * h * 4];
    for_each_tile(w, h, |t, i, x, y| {
        let (a, l) = (d[t * 128 + i * 2], d[t * 128 + i * 2 + 1]);
        out[(y * w + x) * 4..(y * w + x) * 4 + 4].copy_from_slice(&[l, l, l, a]);
    });
    out
}

pub fn decode_rgb565(d: &[u8], w: usize, h: usize) -> Vec<u8> {
    let mut out = vec![0u8; w * h * 4];
    let ex = |v: u16, bits: u32| ((v as u32 * 255 + ((1 << bits) - 1) / 2) / ((1 << bits) - 1)) as u8;
    for_each_tile(w, h, |t, i, x, y| {
        let v = u16::from_le_bytes([d[t * 128 + i * 2], d[t * 128 + i * 2 + 1]]);
        let o = (y * w + x) * 4;
        out[o..o + 4].copy_from_slice(&[ex(v >> 11, 5), ex((v >> 5) & 0x3F, 6), ex(v & 0x1F, 5), 255]);
    });
    out
}

// ---------------------------------------------------------------- ETC1 (NSUI)

const ETC1_MOD: [[i32; 2]; 8] = [[2, 8], [5, 17], [9, 29], [13, 42], [18, 60], [24, 80], [33, 106], [47, 183]];

#[derive(Clone, Copy, Default)]
struct C {
    a: i32,
    r: i32,
    g: i32,
    b: i32,
}

const TRANSPARENT: C = C { a: 0, r: 255, g: 255, b: 255 };

fn gen_modifier(p: &[C; 8]) -> (C, usize) {
    let mut hi = C { a: 255, r: 255, g: 255, b: 255 };
    let mut lo = C { a: 255, r: 0, g: 0, b: 0 };
    let (mut min, mut max) = (i32::MAX, i32::MIN);
    for c in p {
        if c.a != 0 {
            let l = (c.r + c.g + c.b) / 3;
            if l > max {
                max = l;
                hi = *c;
            }
            if l < min {
                min = l;
                lo = *c;
            }
        }
    }
    let diff = (hi.r - lo.r + (hi.g - lo.g) + (hi.b - lo.b)) / 3;
    let (mut best, mut table, mut kind) = (i32::MAX, usize::MAX, -1);
    for (j, m) in ETC1_MOD.iter().enumerate() {
        let c = [(m[0] * 2).min(255), (m[0] + m[1]).min(255), (m[1] * 2).min(255)];
        for (k, v) in c.iter().enumerate() {
            if (diff - v).abs() < best {
                best = (diff - v).abs();
                table = j;
                kind = k as i32;
            }
        }
    }
    let base = if kind == 1 {
        let f1 = ETC1_MOD[table][0] as f32 / ETC1_MOD[table][1] as f32;
        let f2 = 1f32 - f1;
        let mix = |a: i32, b: i32| (a as f32 * f1 + b as f32 * f2) as i32;
        C { a: 255, r: mix(lo.r, hi.r), g: mix(lo.g, hi.g), b: mix(lo.b, hi.b) }
    } else {
        C { a: 255, r: (lo.r + hi.r) / 2, g: (lo.g + hi.g) / 2, b: (lo.b + hi.b) / 2 }
    };
    (base, table)
}

fn gen_pix_diff(data: &mut u64, p: &[C; 8], base: C, m: usize, xs: usize, xe: usize, ys: usize, ye: usize) {
    let bl = (base.r + base.g + base.b) / 3;
    let mut n = 0;
    for i in ys..ye {
        for j in xs..xe {
            let d = (p[n].r + p[n].g + p[n].b) / 3 - bl;
            if d < 0 {
                *data |= 1u64 << (j * 4 + i + 16);
            }
            let v = d.abs() - ETC1_MOD[m][0];
            if (d.abs() - ETC1_MOD[m][1]).abs() < v.abs() {
                *data |= 1u64 << (j * 4 + i);
            }
            n += 1;
        }
    }
}

fn set_base_colors(data: &mut u64, c1: C, c2: C) {
    let (dr, dg, db) = ((c2.r - c1.r) / 8, (c2.g - c1.g) / 8, (c2.b - c1.b) / 8);
    if dr > -4 && dr < 3 && dg > -4 && dg < 3 && db > -4 && db < 3 {
        *data |= 1u64 << 33;
        *data |= ((c1.r / 8) as u64) << 59 | ((c1.g / 8) as u64) << 51 | ((c1.b / 8) as u64) << 43;
        *data |= ((dr & 7) as u64) << 56 | ((dg & 7) as u64) << 48 | ((db & 7) as u64) << 40;
    } else {
        *data |= ((c1.r / 17) as u64) << 60 | ((c1.g / 17) as u64) << 52 | ((c1.b / 17) as u64) << 44;
        *data |= ((c2.r / 17) as u64) << 56 | ((c2.g / 17) as u64) << 48 | ((c2.b / 17) as u64) << 40;
    }
}

fn half(px: &[C; 16], vertical: bool, second: bool) -> [C; 8] {
    let mut o = [C::default(); 8];
    for k in 0..8 {
        o[k] = if vertical {
            px[(k / 4 + if second { 2 } else { 0 }) * 4 + k % 4]
        } else {
            px[(k / 2) * 4 + k % 2 + if second { 2 } else { 0 }]
        };
    }
    o
}

fn gen(px: &[C; 16], vertical: bool) -> u64 {
    let mut d = 0u64;
    if vertical {
        d |= 1u64 << 32;
    }
    let a = half(px, vertical, false);
    let (b1, t1) = gen_modifier(&a);
    d |= ((t1 & 7) as u64) << 37;
    if vertical {
        gen_pix_diff(&mut d, &a, b1, t1, 0, 4, 0, 2);
    } else {
        gen_pix_diff(&mut d, &a, b1, t1, 0, 2, 0, 4);
    }
    let b = half(px, vertical, true);
    let (b2, t2) = gen_modifier(&b);
    d |= ((t2 & 7) as u64) << 34;
    if vertical {
        gen_pix_diff(&mut d, &b, b2, t2, 0, 4, 2, 4);
    } else {
        gen_pix_diff(&mut d, &b, b2, t2, 2, 4, 0, 4);
    }
    set_base_colors(&mut d, b1, b2);
    d
}

fn decode_block(d: u64) -> [C; 16] {
    let diff = (d >> 33) & 1 == 1;
    let flip = (d >> 32) & 1 == 1;
    let (c1, c2);
    if diff {
        let (r, g, b) = (((d >> 59) & 0x1F) as i32, ((d >> 51) & 0x1F) as i32, ((d >> 43) & 0x1F) as i32);
        let ex = |v: i32| (v << 3) | ((v & 0x1C) >> 2);
        c1 = (ex(r), ex(g), ex(b));
        let sx = |v: u64| (((v & 7) as i32) << 29) >> 29;
        let (r2, g2, b2) = (r + sx(d >> 56), g + sx(d >> 48), b + sx(d >> 40));
        c2 = (ex(r2), ex(g2), ex(b2));
    } else {
        c1 = (((d >> 60) & 0xF) as i32 * 17, ((d >> 52) & 0xF) as i32 * 17, ((d >> 44) & 0xF) as i32 * 17);
        c2 = (((d >> 56) & 0xF) as i32 * 17, ((d >> 48) & 0xF) as i32 * 17, ((d >> 40) & 0xF) as i32 * 17);
    }
    let (t1, t2) = (((d >> 37) & 7) as usize, ((d >> 34) & 7) as usize);
    let mut out = [C::default(); 16];
    for i in 0..4 {
        for j in 0..4 {
            let idx = ((d >> (j * 4 + i)) & 1) as usize;
            let neg = (d >> (j * 4 + i + 16)) & 1 == 1;
            let first = (flip && i < 2) || (!flip && j < 2);
            let (base, t) = if first { (c1, t1) } else { (c2, t2) };
            let m = ETC1_MOD[t][idx] * if neg { -1 } else { 1 };
            // El cast a byte de NSUI se hace después de limitar a 0..255.
            let cl = |v: i32| v.clamp(0, 255);
            out[i * 4 + j] = C { a: 255, r: cl(base.0 + m), g: cl(base.1 + m), b: cl(base.2 + m) };
        }
    }
    out
}

fn score(o: &[C; 16], e: &[C; 16]) -> i32 {
    (0..16).map(|i| (e[i].r - o[i].r).abs() + (e[i].g - o[i].g).abs() + (e[i].b - o[i].b).abs()).sum()
}

fn etc1_block(px: &[C; 16]) -> u64 {
    let h = gen(px, false);
    let v = gen(px, true);
    if score(px, &decode_block(h)) >= score(px, &decode_block(v)) {
        v
    } else {
        h
    }
}

/// ETC1 con el codificador de NSUI (rápido y determinista).
pub fn encode_etc1(rgba: &[u8], w: usize, h: usize) -> Vec<u8> {
    let mut out = Vec::with_capacity(w * h / 2);
    for ty in (0..h).step_by(8) {
        for tx in (0..w).step_by(8) {
            for by in (0..8).step_by(4) {
                for bx in (0..8).step_by(4) {
                    let mut p = [TRANSPARENT; 16];
                    for y in 0..4 {
                        for x in 0..4 {
                            let (xx, yy) = (tx + bx + x, ty + by + y);
                            if xx < w && yy < h {
                                let [r, g, b, a] = px(rgba, w, xx, yy);
                                p[y * 4 + x] = C { a: a as i32, r: r as i32, g: g as i32, b: b as i32 };
                            }
                        }
                    }
                    out.extend_from_slice(&etc1_block(&p).to_le_bytes());
                }
            }
        }
    }
    out
}
