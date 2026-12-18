//! Parches de suspensión (sleep) y reinicio (hard reset) para juegos de GBA.
//! Port a Rust de `gba-sleephack` de Asdolo (2022, github.com/asdolo/gba-sleephack),
//! basado en el sleephack de Dwedit. Misma lógica, paso por paso.
use crate::{Error, Result};

/// Botones de GBA (máscara de `REG_KEYINPUT`).
pub mod buttons {
    pub const A: u32 = 1 << 0;
    pub const B: u32 = 1 << 1;
    pub const SELECT: u32 = 1 << 2;
    pub const START: u32 = 1 << 3;
    pub const RIGHT: u32 = 1 << 4;
    pub const LEFT: u32 = 1 << 5;
    pub const UP: u32 = 1 << 6;
    pub const DOWN: u32 = 1 << 7;
    pub const R: u32 = 1 << 8;
    pub const L: u32 = 1 << 9;
}

/// Combinaciones por defecto del parcheador de Asdolo.
pub const DEFAULT_SLEEP: u32 = buttons::L | buttons::R | buttons::SELECT;
pub const DEFAULT_WAKE_UP: u32 = buttons::SELECT | buttons::START;
pub const DEFAULT_HARD_RESET: u32 = buttons::L | buttons::R | buttons::SELECT | buttons::START;

const PATCH: [u8; 432] = include!("sleephack_patch.in");

const ROM_BASE: u32 = 0x0800_0000;
const ROM_MAX: usize = 0x0200_0000;
const NOP: u32 = 0xE1A0_0000;
const DUMMY: u32 = 0xDEAD_BEEF;
const IRQ_HANDLER_ADDR: u32 = 0x0300_7FFC;
const SLEEP_BRANCH: usize = 0x60;
const HARD_RESET_BRANCH: usize = 0x7C;
const SLEEP_COMBO: usize = 0x19C;
const WAKE_UP_COMBO: usize = 0x1AC;
const HARD_RESET_COMBO: usize = 0x1A4;

struct Activation {
    address: u32,
    patch: Vec<u8>,
    base_reg: u32,
    str_addr: u32,
    ldr_data_addr: u32,
    thumb: bool,
}

fn rd32(d: &[u8], a: usize) -> u32 {
    u32::from_le_bytes(d[a..a + 4].try_into().unwrap())
}

fn activation_binary(activation: u32, routine: u32, ret: u32, ra: u32, rb: u32) -> Vec<u8> {
    let words = [
        0xE92D_543F,
        0xE1A0_C000 + ra,
        0xE1A0_1000 + rb,
        0xE1A0_000C,
        0xEB00_0000 + (0x00FF_FFFF & (routine.wrapping_sub(activation.wrapping_add(8 + 16)) >> 2)),
        0xE8BD_543F,
        0xE59F_0000 + (rb << 12),
        0xE12F_FF10 + rb,
        ret,
    ];
    words.iter().flat_map(|w| w.to_le_bytes()).collect()
}

/// Busca las instrucciones que instalan el manejador de interrupciones (ARM o Thumb).
fn activations(rom: &[u8], patch_addr: u32, last: &mut u64, thumb: bool) -> Vec<Activation> {
    let mut out = Vec::new();
    let len = if thumb { 2 } else { 4 };
    let mut data = [0u32; 16];
    let mut data_addr = [0u32; 16];
    let mut ldr_at = [0u32; 16];
    let valid = |a: u32| (a as i64) <= rom.len() as i64 - 4;
    for idx in 0..rom.len() / len {
        let addr = (idx * len) as u32;
        let a = addr as usize;
        let ins = if thumb { u16::from_le_bytes([rom[a], rom[a + 1]]) as u32 } else { rd32(rom, a) };
        let is_ldr = if thumb { ins & 0xF800 == 0x4800 } else { ins & 0xFE7F_0000 == 0xE41F_0000 };
        let is_str = if thumb { ins & 0xFFC0 == 0x6000 } else { ins & 0xFE70_0FFF == 0xE400_0000 };
        if is_ldr {
            let rd = if thumb { (ins >> 8) & 7 } else { (ins >> 12) & 0xF } as usize;
            let mut va = if thumb {
                addr.wrapping_add(4).wrapping_add((ins & 0xFF) * 4)
            } else if ins & 0x80_0000 != 0 {
                addr.wrapping_add(8).wrapping_add(ins & 0xFFF)
            } else {
                addr.wrapping_add(8).wrapping_sub(ins & 0xFFF)
            };
            if thumb {
                va &= !3;
            }
            let mut value = DUMMY;
            if valid(va) && va & 3 == 0 {
                value = rd32(rom, va as usize);
            }
            data[rd] = value;
            data_addr[rd] = va;
            ldr_at[rd] = addr;
        } else if is_str {
            let (base, src) = if thumb { ((ins >> 3) & 7, ins & 7) } else { ((ins >> 16) & 0xF, (ins >> 12) & 0xF) };
            let (b, s) = (base as usize, src as usize);
            let mut ok = data[b] == IRQ_HANDLER_ADDR
                && addr.wrapping_sub(ldr_at[s]) < 64
                && addr.wrapping_sub(ldr_at[b]) < 64
                && ldr_at[s] != 0
                && ldr_at[b] != 0
                && data[s] & 0xFF00_0000 == 0x0300_0000;
            if !thumb {
                if !ok && data[b] == IRQ_HANDLER_ADDR && addr == 0xE0 {
                    ok = true;
                }
                if addr < ldr_at[s] || addr < ldr_at[b] {
                    ok = false;
                }
            }
            if !ok {
                continue;
            }
            let patch = activation_binary(
                ROM_BASE.wrapping_add(*last as u32),
                ROM_BASE.wrapping_add(patch_addr),
                ROM_BASE + addr + if thumb { 3 } else { 4 },
                src,
                base,
            );
            let n = patch.len() as u64;
            out.push(Activation { address: *last as u32, patch, base_reg: base, str_addr: addr, ldr_data_addr: data_addr[b], thumb });
            *last += n;
        }
    }
    out
}

/// `EmptyDataAddressFinder`: el bloque más alto, alineado a 16, con todos sus bytes iguales.
fn find_empty(rom: &[u8], size: usize) -> Option<usize> {
    if size > rom.len() {
        return None;
    }
    let mut i = ((rom.len() - size) >> 4) << 4;
    loop {
        let block = &rom[i..i + size];
        if block.iter().all(|&b| b == block[0]) {
            return Some(i);
        }
        if i < 0x10 {
            return None;
        }
        i -= 0x10;
    }
}

/// Aplica los parches. Si los dos están apagados devuelve la ROM igual.
pub fn patch_rom(rom: &[u8], sleep: bool, hard_reset: bool, sleep_combo: u32, wake_combo: u32, reset_combo: u32) -> Result<Vec<u8>> {
    if !sleep && !hard_reset {
        return Ok(rom.to_vec());
    }
    let mut dummy = DUMMY as u64;
    let mut act_size: usize = activations(rom, DUMMY, &mut dummy, false).iter().map(|a| a.patch.len()).sum();
    act_size += activations(rom, DUMMY, &mut dummy, true).iter().map(|a| a.patch.len()).sum::<usize>();
    let total = (PATCH.len() + act_size).div_ceil(16) * 16;
    let patch_addr = match find_empty(rom, total) {
        Some(a) => a,
        None if total <= ROM_MAX.saturating_sub(rom.len()) => rom.len(),
        None => return Err(Error::Invalid("No hay espacio en la ROM para el parche de suspensión/reinicio.".into())),
    } as u32;
    let mut last = patch_addr as u64 + PATCH.len() as u64;
    let mut acts = activations(rom, patch_addr, &mut last, false);
    acts.extend(activations(rom, patch_addr, &mut last, true));
    let mut size = rom.len().max(patch_addr as usize + PATCH.len());
    for a in &acts {
        size = size.max(a.address as usize + a.patch.len());
    }
    let mut out = vec![0u8; size];
    out[..rom.len()].copy_from_slice(rom);
    let mut p = PATCH;
    if !sleep {
        p[SLEEP_BRANCH..SLEEP_BRANCH + 4].copy_from_slice(&NOP.to_le_bytes());
    }
    if !hard_reset {
        p[HARD_RESET_BRANCH..HARD_RESET_BRANCH + 4].copy_from_slice(&NOP.to_le_bytes());
    }
    p[SLEEP_COMBO..SLEEP_COMBO + 4].copy_from_slice(&sleep_combo.to_le_bytes());
    p[WAKE_UP_COMBO..WAKE_UP_COMBO + 4].copy_from_slice(&wake_combo.to_le_bytes());
    p[HARD_RESET_COMBO..HARD_RESET_COMBO + 4].copy_from_slice(&reset_combo.to_le_bytes());
    let pa = patch_addr as usize;
    out[pa..pa + p.len()].copy_from_slice(&p);
    for a in &acts {
        let s = a.str_addr as usize;
        if a.thumb {
            out[s..s + 2].copy_from_slice(&((0x4700 + (a.base_reg << 3)) as u16).to_le_bytes());
        } else {
            out[s..s + 4].copy_from_slice(&(0xE12F_FF10 + a.base_reg).to_le_bytes());
        }
        if (a.ldr_data_addr as i64) <= out.len() as i64 - 4 {
            let d = a.ldr_data_addr as usize;
            out[d..d + 4].copy_from_slice(&(ROM_BASE + a.address).to_le_bytes());
        }
        let at = a.address as usize;
        out[at..at + a.patch.len()].copy_from_slice(&a.patch);
    }
    Ok(out)
}

/// Cuántos instaladores de interrupciones encontró (0 = el parche no tendrá efecto).
pub fn count_installers(rom: &[u8]) -> usize {
    let mut d = DUMMY as u64;
    activations(rom, DUMMY, &mut d, false).len() + activations(rom, DUMMY, &mut d, true).len()
}
