use core::fmt;

#[derive(Debug, Clone, PartialEq, Eq)]
pub enum Error {
    /// Se pidió leer fuera del archivo.
    OutOfBounds { what: &'static str, offset: usize, len: usize, total: usize },
    /// Firma mágica incorrecta (p. ej. "NCCH", "IVFC").
    BadMagic { what: &'static str, found: [u8; 4] },
    /// Valor no soportado o inválido.
    Invalid(String),
    /// Un hash no coincide.
    HashMismatch(&'static str),
}

pub type Result<T> = core::result::Result<T, Error>;

impl fmt::Display for Error {
    fn fmt(&self, f: &mut fmt::Formatter<'_>) -> fmt::Result {
        match self {
            Error::OutOfBounds { what, offset, len, total } => write!(
                f,
                "{what}: lectura fuera de rango (offset 0x{offset:X}, largo 0x{len:X}, total 0x{total:X})"
            ),
            Error::BadMagic { what, found } => {
                write!(f, "{what}: firma inválida {:?}", String::from_utf8_lossy(found))
            }
            Error::Invalid(s) => write!(f, "{s}"),
            Error::HashMismatch(w) => write!(f, "hash incorrecto en {w}"),
        }
    }
}

impl std::error::Error for Error {}
