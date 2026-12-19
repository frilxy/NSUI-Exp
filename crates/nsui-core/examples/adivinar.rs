//! Prueba: adivinar_nombre <lista> <archivo>...
fn main() {
    let a: Vec<String> = std::env::args().collect();
    let l = std::fs::read_to_string(&a[1]).unwrap();
    for f in &a[2..] {
        println!("{f} → {:?}", nsui_core::db::adivinar_nombre(&l, f));
    }
}
