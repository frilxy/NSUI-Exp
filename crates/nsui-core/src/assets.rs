//! Recursos privados (bases CIA, bases de datos, plantillas).
//!
//! Nunca van en Git: se cargan desde una carpeta local (escritorio) o los sube
//! el usuario al navegador. Los nombres son los mismos que usaba NSUI.
use crate::{Error, Result};
use std::collections::HashMap;

#[derive(Default)]
pub struct Assets {
    map: HashMap<String, Vec<u8>>,
}

impl Assets {
    pub fn new() -> Self {
        Self::default()
    }

    pub fn insert(&mut self, name: impl Into<String>, data: Vec<u8>) {
        self.map.insert(name.into(), data);
    }

    pub fn contains(&self, name: &str) -> bool {
        self.map.contains_key(name)
    }

    pub fn get(&self, name: &str) -> Result<&[u8]> {
        self.map.get(name).map(|v| v.as_slice()).ok_or_else(|| Error::MissingAsset(name.into()))
    }

    pub fn text(&self, name: &str) -> Result<&str> {
        std::str::from_utf8(self.get(name)?).map_err(|_| Error::Invalid(format!("«{name}» no es texto UTF-8")))
    }

    pub fn names(&self) -> impl Iterator<Item = &str> {
        self.map.keys().map(|s| s.as_str())
    }

    /// Carga todos los archivos de una carpeta (sin subcarpetas). Un nombre con
    /// extensión `.xml`/`.txt`/`.bin` también queda disponible sin ella.
    #[cfg(not(target_arch = "wasm32"))]
    pub fn from_dir(dir: impl AsRef<std::path::Path>) -> std::io::Result<Self> {
        let mut a = Self::new();
        for e in std::fs::read_dir(dir)? {
            let p = e?.path();
            if !p.is_file() {
                continue;
            }
            let name = p.file_name().unwrap().to_string_lossy().to_string();
            let data = std::fs::read(&p)?;
            if let Some(stem) = name.strip_suffix(".xml").or(name.strip_suffix(".txt")).or(name.strip_suffix(".bin")) {
                a.insert(stem.to_string(), data.clone());
            }
            a.insert(name, data);
        }
        Ok(a)
    }
}
