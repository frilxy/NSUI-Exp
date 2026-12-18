//! LZ77 "tipo 0x11" (el que usa el CBMD del banner), idéntico a `CLz77` de 3dstool.
use crate::{Error, Result};

const WINDOW: usize = 4096;

struct Info {
    window_pos: u16,
    window_len: u16,
    offset: Vec<i16>,
    byte: [i16; 256],
    end: [i16; 256],
}

impl Info {
    fn new() -> Self {
        Self { window_pos: 0, window_len: 0, offset: vec![0; WINDOW], byte: [-1; 256], end: [-1; 256] }
    }

    fn search(&self, data: &[u8], src: usize, max: usize) -> (usize, usize) {
        if max < 3 {
            return (0, 0);
        }
        let mut size = 2usize;
        let mut best_off = 0usize;
        let (wp, wl) = (self.window_pos as usize, self.window_len as usize);
        let mut o = self.byte[data[src] as usize];
        while o != -1 {
            let ou = o as usize;
            let search = if ou < wp { src - wp + ou } else { src - wl - wp + ou };
            let next = self.offset[ou];
            if data[search + 1] != data[src + 1] || data[search + 2] != data[src + 2] {
                o = next;
                continue;
            }
            if src - search < 2 {
                break;
            }
            let mut cur = 3;
            while cur < max && data[search + cur] == data[src + cur] {
                cur += 1;
            }
            if cur > size {
                size = cur;
                best_off = src - search;
                if size == max {
                    break;
                }
            }
            o = next;
        }
        if size < 3 {
            (0, 0)
        } else {
            (size, best_off)
        }
    }

    fn slide_byte(&mut self, data: &[u8], src: usize) {
        let input = data[src] as usize;
        let insert: u16;
        if self.window_len as usize == WINDOW {
            let out = data[src - WINDOW] as usize;
            self.byte[out] = self.offset[self.byte[out] as usize];
            if self.byte[out] == -1 {
                self.end[out] = -1;
            }
            insert = self.window_pos;
        } else {
            insert = self.window_len;
        }
        let o = self.end[input];
        if o == -1 {
            self.byte[input] = insert as i16;
        } else {
            self.offset[o as usize] = insert as i16;
        }
        self.end[input] = insert as i16;
        self.offset[insert as usize] = -1;
        if self.window_len as usize == WINDOW {
            self.window_pos = ((self.window_pos as usize + 1) % WINDOW) as u16;
        } else {
            self.window_len += 1;
        }
    }
}

/// Comprime con el formato extendido (0x11), como `CLz77::CompressLzEx(.., 1)`.
pub fn compress_lz11(input: &[u8]) -> Vec<u8> {
    let n = input.len();
    let mut out = Vec::with_capacity(n / 2 + 16);
    if n != 0 && n <= 0xFF_FFFF {
        out.extend_from_slice(&((n as u32) << 8 | 0x11).to_le_bytes());
    } else {
        out.extend_from_slice(&0x11u32.to_le_bytes());
        out.extend_from_slice(&(n as u32).to_le_bytes());
    }
    let max_size = 0xFFFF + 0xFF + 0xF + 3;
    let mut info = Info::new();
    let mut src = 0usize;
    while src < n {
        let flag_pos = out.len();
        out.push(0);
        for i in 0..8 {
            let (size, off) = info.search(input, src, max_size.min(n - src));
            if size < 3 {
                info.slide_byte(input, src);
                out.push(input[src]);
                src += 1;
            } else {
                out[flag_pos] |= 0x80 >> i;
                for k in 0..size {
                    info.slide_byte(input, src + k);
                }
                src += size;
                let mut s = size;
                if s >= 0xFF + 0xF + 3 {
                    s -= 0xFF + 0xF + 3;
                    out.push(0x10 | ((s >> 12) & 0x0F) as u8);
                    out.push(((s >> 4) & 0xFF) as u8);
                } else if s >= 0xF + 2 {
                    s -= 0xF + 2;
                    out.push(((s >> 4) & 0x0F) as u8);
                } else {
                    s -= 1;
                }
                out.push((((s << 4) & 0xF0) | (((off - 1) >> 8) & 0x0F)) as u8);
                out.push(((off - 1) & 0xFF) as u8);
            }
            if src >= n {
                break;
            }
        }
    }
    out
}

/// Descomprime LZ10/LZ11.
pub fn decompress_lz11(c: &[u8]) -> Result<Vec<u8>> {
    let bad = || Error::Invalid("datos LZ11 inválidos".into());
    if c.len() < 4 || c[0] & 0xF0 != 0x10 || c[0] & 0x0F > 1 {
        return Err(bad());
    }
    let ex = c[0] & 0x0F == 1;
    let mut size = (u32::from_le_bytes(c[0..4].try_into().unwrap()) >> 8) as usize;
    let mut p = 4;
    if size == 0 {
        size = u32::from_le_bytes(c.get(4..8).ok_or_else(bad)?.try_into().unwrap()) as usize;
        p = 8;
    }
    let mut out = Vec::with_capacity(size);
    while out.len() < size {
        let flag = *c.get(p).ok_or_else(bad)?;
        p += 1;
        for i in 0..8 {
            if out.len() >= size {
                break;
            }
            if flag << i & 0x80 == 0 {
                out.push(*c.get(p).ok_or_else(bad)?);
                p += 1;
                continue;
            }
            let b0 = *c.get(p).ok_or_else(bad)? as usize;
            let mut len = b0 >> 4;
            if !ex {
                len += 3;
            } else if len == 1 {
                let b1 = *c.get(p + 1).ok_or_else(bad)? as usize;
                let b2 = *c.get(p + 2).ok_or_else(bad)? as usize;
                len = ((b0 & 0x0F) << 12 | b1 << 4 | b2 >> 4) + 0xFF + 0xF + 3;
                p += 2;
            } else if len == 0 {
                let b1 = *c.get(p + 1).ok_or_else(bad)? as usize;
                len = ((b0 & 0x0F) << 4 | b1 >> 4) + 0xF + 2;
                p += 1;
            } else {
                len += 1;
            }
            let lo = *c.get(p + 1).ok_or_else(bad)? as usize;
            let off = ((c[p] as usize & 0x0F) << 8 | lo) + 1;
            p += 2;
            if off > out.len() {
                return Err(bad());
            }
            for _ in 0..len {
                let b = out[out.len() - off];
                out.push(b);
            }
        }
    }
    out.truncate(size);
    Ok(out)
}
