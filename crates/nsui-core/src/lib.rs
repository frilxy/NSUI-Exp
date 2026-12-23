//! Motor de NSUI-Exp.
//!
//! Reemplaza la cadena ctrtool → 3dstool → makerom de NSUI por código propio:
//! abre la base, cambia lo necesario y vuelve a armar el CIA en memoria.
//! No escribe nada en el CIA que identifique a quien lo creó.
pub mod assets;
pub mod banner;
pub mod base;
pub mod console;
pub mod core_options;
pub mod db;
pub mod footer;
pub mod gba;
pub mod gfx;
pub mod icon;
pub mod platform;
pub mod retroarch;
pub mod text;
pub mod vc;

pub use assets::Assets;
pub use base::BaseCia;
pub use nsui_neo3ds as neo3ds;

#[derive(Debug)]
pub enum Error {
    Formats(nsui_formats::Error),
    MissingAsset(String),
    Invalid(String),
}

impl std::fmt::Display for Error {
    fn fmt(&self, f: &mut std::fmt::Formatter<'_>) -> std::fmt::Result {
        match self {
            Error::Formats(e) => write!(f, "{e}"),
            Error::MissingAsset(n) => write!(f, "falta el recurso «{n}» (carpeta recursos)"),
            Error::Invalid(m) => write!(f, "{m}"),
        }
    }
}

impl std::error::Error for Error {}

impl From<nsui_neo3ds::Error> for Error {
    fn from(e: nsui_neo3ds::Error) -> Self {
        Error::Invalid(e.to_string())
    }
}

impl From<nsui_formats::Error> for Error {
    fn from(e: nsui_formats::Error) -> Self {
        Error::Formats(e)
    }
}

pub type Result<T> = std::result::Result<T, Error>;
