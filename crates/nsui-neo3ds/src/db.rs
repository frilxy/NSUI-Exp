//! Lista de romsets de Neo Geo (neogeo_games.json de neo3ds, generado desde MAME).
use crate::{proteccion, Error, Result};
use serde_json::Value;

#[derive(Clone, Debug)]
pub enum Op {
    Load { modo: String, archivo: String, crc: Option<u32>, en: usize, tam: usize },
    Cont { en: usize, tam: usize },
    Reload { en: usize, tam: usize },
    Ignore { tam: usize },
    Fill { en: usize, tam: usize, valor: u8 },
    Copy { de: String, desde: usize, en: usize, tam: usize },
}

#[derive(Clone, Debug)]
pub struct Region {
    pub nombre: String,
    pub tam: usize,
    pub ops: Vec<Op>,
}

#[derive(Clone, Debug)]
pub struct Juego {
    pub nombre: String,
    pub padre: Option<String>,
    pub anio: String,
    pub editor: String,
    pub desc: String,
    pub maquina: String,
    pub cart: String,
    pub regiones: Vec<Region>,
}

pub struct Db(pub Vec<Juego>);

fn op(v: &Value) -> Option<Op> {
    let n = |i: usize| v.get(i).and_then(Value::as_u64).map(|x| x as usize);
    let s = |i: usize| v.get(i).and_then(Value::as_str).map(str::to_string);
    Some(match v.get(0)?.as_str()? {
        "load" => Op::Load { modo: s(1)?, archivo: s(2)?, crc: s(3).and_then(|x| u32::from_str_radix(&x, 16).ok()), en: n(4)?, tam: n(5)? },
        "cont" => Op::Cont { en: n(1)?, tam: n(2)? },
        "reload" => Op::Reload { en: n(1)?, tam: n(2)? },
        "ignore" => Op::Ignore { tam: n(1)? },
        "fill" => Op::Fill { en: n(1)?, tam: n(2)?, valor: n(3)? as u8 },
        "copy" => Op::Copy { de: s(1)?, desde: n(2)?, en: n(3)?, tam: n(4)? },
        _ => return None,
    })
}

impl Db {
    pub fn leer(json: &[u8]) -> Result<Self> {
        let malo = || Error::Db("la lista de juegos (db_neo3ds) está dañada".into());
        let v: Value = serde_json::from_slice(json).map_err(|_| malo())?;
        let mut out = Vec::new();
        for g in v.as_array().ok_or_else(malo)? {
            let t = |k: &str| g.get(k).and_then(Value::as_str).unwrap_or("").to_string();
            let mut regiones = Vec::new();
            for (nombre, r) in g.get("regions").and_then(Value::as_object).ok_or_else(malo)? {
                let ops = r.get("ops").and_then(Value::as_array).ok_or_else(malo)?;
                regiones.push(Region {
                    nombre: nombre.clone(),
                    tam: r.get("size").and_then(Value::as_u64).ok_or_else(malo)? as usize,
                    ops: ops.iter().map(op).collect::<Option<_>>().ok_or_else(malo)?,
                });
            }
            out.push(Juego {
                nombre: t("name"),
                padre: g.get("parent").and_then(Value::as_str).map(str::to_string),
                anio: t("year"),
                editor: t("maker"),
                desc: t("desc"),
                maquina: t("machine"),
                cart: t("cart"),
                regiones,
            });
        }
        Ok(Self(out))
    }

    pub fn buscar(&self, nombre: &str) -> Option<&Juego> {
        self.0.iter().find(|g| g.nombre.eq_ignore_ascii_case(nombre))
    }
}

impl Juego {
    /// «Metal Slug X - Super Vehicle-001 (NGM-2500 ~ NGH-2500)» → sin el paréntesis final.
    pub fn titulo(&self) -> String {
        let t = self.desc.split(" / ").next().unwrap_or("").trim();
        match t.rfind('(') {
            Some(i) if t.ends_with(')') => t[..i].trim().to_string(),
            _ => t.to_string(),
        }
    }

    /// Por qué neo3ds no puede con este cartucho (`None` = sí puede).
    pub fn no_admitido(&self) -> Option<&'static str> {
        if self.maquina == "irrmaze" {
            return Some("necesita una bola de control (trackball)");
        }
        if proteccion::admitido(&self.cart) {
            return None;
        }
        Some(match self.cart.as_str() {
            "rom_kof98" => "es la versión MVS con chip de protección; usa la doméstica (kof98h.zip) o un kof98.zip que la incluya",
            "rom_vliner" | "cmc50_jockeygp" => "es un juego de apuestas",
            c if c.starts_with("boot_") => "es un bootleg",
            _ => "su chip de protección no está emulado",
        })
    }
}
