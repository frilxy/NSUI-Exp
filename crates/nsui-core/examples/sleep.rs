//! Aplica el parche de suspensión/reinicio: sleep <rom> <salida> <sin_dormir 0|1> <sin_reiniciar 0|1>
use nsui_core::gba::sleephack::*;
fn main() {
    let a: Vec<String> = std::env::args().collect();
    let rom = std::fs::read(&a[1]).unwrap();
    let out = patch_rom(&rom, a[3] != "1", a[4] != "1", DEFAULT_SLEEP, DEFAULT_WAKE_UP, DEFAULT_HARD_RESET).unwrap();
    std::fs::write(&a[2], out).unwrap();
    println!("instaladores: {}", count_installers(&rom));
}
