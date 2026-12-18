//! Virtual Console de TurboGrafx-16 / PC Engine (Ultimate T16-PCE VC Injector de Asdolo, 2016).
//! La base es la VC de *Bomberman '94*; la ROM va dentro de `pce.pkg`.

pub const PKG_PATH: &str = "pce.pkg";

/// Cabecera de `pce.pkg` tal como la escribía el inyector (205 bytes).
const HEAD: [u8; 205] = {
    let mut h = [0u8; 205];
    let a: [u8; 4] = [224, 0, 32, 0];
    let mut i = 0;
    while i < 4 {
        h[i] = a[i];
        i += 1;
    }
    let cfg = *b"pceconfig.bin";
    i = 0;
    while i < cfg.len() {
        h[8 + i] = cfg[i];
        i += 1;
    }
    let name = *b"BOMBERMAN94_JP.PCE";
    i = 0;
    while i < name.len() {
        h[54 + i] = name[i];
        h[118 + i] = name[i];
        h[186 + i] = name[i];
        i += 1;
    }
    h[4] = 160;
    h[184] = 16;
    h
};

const MID: [u8; 23] = [0, 0, 16, 0, 66, 79, 77, 66, 69, 82, 77, 65, 78, 57, 52, 95, 74, 80, 46, 80, 67, 69, 0];

/// `pce.pkg` con la ROM (dos copias, como el inyector), y el tamaño total al inicio.
pub fn pkg(rom: &[u8]) -> Vec<u8> {
    let mut out = Vec::with_capacity(HEAD.len() + MID.len() + rom.len() * 2);
    out.extend_from_slice(&HEAD);
    out.extend_from_slice(rom);
    out.extend_from_slice(&MID);
    out.extend_from_slice(rom);
    let n = (out.len() - 4) as u32;
    out[..4].copy_from_slice(&n.to_le_bytes());
    out
}

#[cfg(test)]
mod tests {
    #[test]
    fn cabecera_igual_a_asdolo() {
        let asdolo: [u8; 205] = [224,0,32,0,160,0,0,0,112,99,101,99,111,110,102,105,103,46,98,105,110,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,66,79,77,66,69,82,77,65,78,57,52,95,74,80,46,80,67,69,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,66,79,77,66,69,82,77,65,78,57,52,95,74,80,46,80,67,69,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,16,0,66,79,77,66,69,82,77,65,78,57,52,95,74,80,46,80,67,69,0];
        assert_eq!(super::HEAD, asdolo);
    }
}
