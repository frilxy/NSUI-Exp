//! Convierte un romset de Neo Geo (`.zip` de MAME) a los archivos que lee el motor de neo3ds
//! en `romfs:/game/`. Port del convertidor de <https://github.com/zzcx88/neo3ds> (GPL-2.0).
pub mod db;
mod proteccion;
mod tablas;
mod zip;

pub use db::{Db, Juego};
pub use zip::Zip;

use db::Op;
use std::collections::HashMap;

/// Versión de neo3ds de la que salen el motor y este port.
pub const VERSION: &str = "1.5.0";

/// Bloques de gráficos: 16 KB con zstd 12, igual que el convertidor original.
const BLOQUE: usize = 16384;
const NIVEL: i32 = 12;
const CODEC_ZSTD: u32 = 2;

/// Con más de esto, neo3ds avisa que una Old 3DS puede quedarse sin memoria.
pub const LIMITE_OLD_3DS: usize = 48 << 20;

pub(crate) type Regiones = HashMap<String, Vec<u8>>;

#[derive(Debug)]
pub enum Error {
    Zip(String),
    Db(String),
    /// El juego no se puede convertir (mensaje para el usuario).
    Juego(String),
    Bios(String),
}
impl std::fmt::Display for Error {
    fn fmt(&self, f: &mut std::fmt::Formatter<'_>) -> std::fmt::Result {
        let (Error::Zip(m) | Error::Db(m) | Error::Juego(m) | Error::Bios(m)) = self;
        f.write_str(m)
    }
}
impl std::error::Error for Error {}
pub type Result<T> = std::result::Result<T, Error>;

#[derive(Clone, Copy, Debug, PartialEq, Eq, Default)]
pub enum Sistema {
    /// Consola (AES) si hay BIOS; si no, arcade (MVS).
    #[default]
    Auto,
    Aes,
    Mvs,
}
#[derive(Clone, Copy, Debug, PartialEq, Eq, Default)]
pub enum Zona {
    #[default]
    Europa,
    Japon,
    Usa,
}

struct Bios(&'static str, u32);
const TAM_BIOS: usize = 0x20000;
const AES: [Bios; 2] = [Bios("neo-epo.bin", 0xd27a71f1), Bios("neo-po.bin", 0x16d0c132)];
const MVS_EU: [Bios; 4] = [Bios("sp-s2.sp1", 0x9036d879), Bios("sp-s.sp1", 0xc7f2fa45), Bios("asia-s3.rom", 0x91b64be3), Bios("sp-45.sp1", 0x03cc9f6a)];
const MVS_JP: [Bios; 3] = [Bios("vs-bios.rom", 0xf0e8f27d), Bios("sp-j2.sp1", 0xacede59c), Bios("sp1.jipan.1024", 0x9fb0abe4)];
const MVS_US: [Bios; 2] = [Bios("usa_2slt.bin", 0xe72943de), Bios("sp-e.sp1", 0x2723a5b5)];
const SFIX: Bios = Bios("sfix.sfix", 0xc2ea0cfd);
const LO: Bios = Bios("000-lo.lo", 0x5a86cff2);

pub struct Salida {
    /// (nombre dentro de `game/`, contenido)
    pub archivos: Vec<(String, Vec<u8>)>,
    /// Romset que se usó (puede ser un clon dentro del .zip, p. ej. kof98 → kof98h).
    pub romset: String,
    /// `true` si arranca con la BIOS de arcade (hay que meter moneda con SELECT).
    pub arcade: bool,
    pub avisos: Vec<String>,
}

fn pertenece(z: &Zip, g: &Juego) -> (Vec<String>, Vec<String>) {
    let (mut faltan, mut otra_version) = (Vec::new(), Vec::new());
    for r in &g.regiones {
        for o in &r.ops {
            if let Op::Load { archivo, crc: Some(c), .. } = o {
                if !z.tiene_crc(*c) {
                    let v = if z.tiene_nombre(archivo) { &mut otra_version } else { &mut faltan };
                    if !v.contains(archivo) {
                        v.push(archivo.clone());
                    }
                }
            }
        }
    }
    (faltan, otra_version)
}

/// Busca el juego por el nombre del .zip, después entre sus clones y, si lo renombraron, por el contenido.
pub fn elegir<'d>(db: &'d Db, z: &Zip, nombre_zip: &str) -> Result<&'d Juego> {
    let nombre = nombre_zip.rsplit(['/', '\\']).next().unwrap_or("").to_lowercase();
    let nombre = nombre.strip_suffix(".zip").unwrap_or(&nombre).trim();
    let mut motivo = None;
    if let Some(exacto) = db.buscar(nombre) {
        let clones = db.0.iter().filter(|g| g.padre.as_deref().is_some_and(|p| p.eq_ignore_ascii_case(&exacto.nombre)));
        for g in std::iter::once(exacto).chain(clones) {
            if let Some(por) = g.no_admitido() {
                motivo.get_or_insert_with(|| format!("neo3ds no puede con «{}»: {por}.", exacto.titulo()));
                continue;
            }
            let (faltan, otra) = pertenece(z, g);
            if faltan.is_empty() && otra.is_empty() {
                return Ok(g);
            }
            if g.nombre == exacto.nombre || motivo.is_none() {
                let lista: Vec<&str> = otra.iter().chain(&faltan).take(4).map(String::as_str).collect();
                let mas = if otra.len() + faltan.len() > 4 { "…" } else { "" };
                let que = if !otra.is_empty() {
                    "trae archivos de otra versión: neo3ds necesita el romset de MAME".to_string()
                } else {
                    match &g.padre {
                        Some(p) => format!("está incompleto; usa un romset non-merged (con los archivos de {p}.zip adentro)"),
                        None => "está incompleto".into(),
                    }
                };
                motivo = Some(format!("El romset «{}» {que} ({}{mas}).", g.nombre, lista.join(", ")));
            }
        }
    }
    db.0.iter()
        .find(|g| g.no_admitido().is_none() && { let (a, b) = pertenece(z, g); a.is_empty() && b.is_empty() })
        .ok_or_else(|| Error::Juego(motivo.unwrap_or_else(|| format!("«{nombre}.zip» no es un romset de Neo Geo de MAME."))))
}

fn colocar(buf: &mut [u8], modo: &str, datos: &[u8], pos: &mut usize, en: usize, tam: usize) -> Result<()> {
    let malo = || Error::Db("la lista de juegos (db_neo3ds) no coincide con el romset".into());
    let src = &datos[(*pos).min(datos.len())..];
    let src = &src[..tam.min(src.len())];
    match modo {
        "" => buf.get_mut(en..en + src.len()).ok_or_else(malo)?.copy_from_slice(src),
        _ => {
            for (i, &b) in src.iter().enumerate() {
                let o = match modo {
                    "16b" => en + 2 * i,
                    "32b" => en + 4 * i,
                    "16ws" => (en + i) ^ 1,
                    "32ws" => en + (i >> 1) * 4 + ((i & 1) ^ 1),
                    _ => return Err(malo()),
                };
                *buf.get_mut(o).ok_or_else(malo)? = b;
            }
        }
    }
    *pos += src.len();
    Ok(())
}

fn regiones(g: &Juego, z: &Zip) -> Result<Regiones> {
    let malo = || Error::Db(format!("{}: la lista de juegos (db_neo3ds) está dañada", g.nombre));
    let mut listas = Regiones::new();
    for r in &g.regiones {
        let mut buf = vec![0u8; r.tam];
        let (mut datos, mut modo, mut pos) = (Vec::new(), String::new(), 0usize);
        for o in &r.ops {
            match o {
                Op::Load { modo: m, archivo, crc, en, tam } => {
                    datos = match crc {
                        Some(c) => z.leer_crc(*c)?.ok_or_else(|| Error::Juego(format!("al romset le falta {archivo}")))?,
                        None => z.leer_nombre(archivo)?.unwrap_or_default(),
                    };
                    modo = m.clone();
                    pos = 0;
                    colocar(&mut buf, &modo, &datos, &mut pos, *en, *tam)?;
                }
                Op::Cont { en, tam } => colocar(&mut buf, &modo, &datos, &mut pos, *en, *tam)?,
                Op::Reload { en, tam } => {
                    pos = 0;
                    colocar(&mut buf, &modo, &datos, &mut pos, *en, *tam)?;
                }
                Op::Ignore { tam } => pos += tam,
                Op::Fill { en, tam, valor } => buf.get_mut(*en..en + tam).ok_or_else(malo)?.fill(*valor),
                Op::Copy { de, desde, en, tam } => {
                    let src = if *de == r.nombre { &buf } else { listas.get(de).ok_or_else(malo)? };
                    let src = src.get(*desde..desde + tam).ok_or_else(malo)?.to_vec();
                    buf.get_mut(*en..en + tam).ok_or_else(malo)?.copy_from_slice(&src);
                }
            }
        }
        listas.insert(r.nombre.clone(), buf);
    }
    Ok(listas)
}

/// Pasa un tile de 16×16 de los planos del cartucho a 4 bits por píxel. `true` si es transparente.
fn tile(t: &mut [u8]) -> bool {
    let mut src = [0u8; 128];
    src.copy_from_slice(t);
    let mut usados = 0u32;
    let mut o = 0;
    for y in 0..16 {
        for mitad in [64, 0] {
            let r = mitad + (y << 2);
            let mut dw = 0u32;
            for x in 0..8 {
                let b = |i: usize| ((src[r + i] >> x) & 1) as u32;
                let pluma = b(3) << 3 | b(1) << 2 | b(2) << 1 | b(0);
                dw |= pluma << ((7 - x) << 2);
                usados |= 1 << pluma;
            }
            t[o..o + 4].copy_from_slice(&dw.to_le_bytes());
            o += 4;
        }
    }
    usados & !1 == 0
}

/// `c.pak` (bloques comprimidos) y `c.idx` (cabecera, posiciones y mapa de transparencia).
fn graficos(mut gfx: Vec<u8>) -> Result<(Vec<u8>, Vec<u8>)> {
    let tiles = gfx.len() / 128;
    let mut uso = vec![0u32; tiles.div_ceil(16)];
    for (i, t) in gfx.chunks_exact_mut(128).enumerate() {
        if tile(t) {
            uso[i >> 4] |= 1 << ((i & 15) * 2);
        }
    }
    let n = gfx.len() / BLOQUE;
    let mut pak = Vec::with_capacity(gfx.len() / 2);
    let mut idx = Vec::with_capacity(20 + (n + 1) * 4 + uso.len() * 4);
    idx.extend_from_slice(b"NEOC");
    for v in [CODEC_ZSTD, tiles as u32, BLOQUE as u32, n as u32, 0] {
        idx.extend_from_slice(&v.to_le_bytes());
    }
    let mut ctx = zstd_safe::CCtx::create();
    let mut tmp = vec![0u8; zstd_safe::compress_bound(BLOQUE)];
    for b in gfx.chunks_exact(BLOQUE) {
        let k = ctx.compress(&mut tmp[..], b, NIVEL).map_err(|e| Error::Juego(format!("no se pudieron comprimir los gráficos ({})", zstd_safe::get_error_name(e))))?;
        pak.extend_from_slice(&tmp[..k]);
        idx.extend_from_slice(&(pak.len() as u32).to_le_bytes());
    }
    for u in uso {
        idx.extend_from_slice(&u.to_le_bytes());
    }
    Ok((pak, idx))
}

fn sma_bin(s: &tablas::Sma) -> Vec<u8> {
    let mut b = b"NSMA".to_vec();
    b.extend_from_slice(&s.banco.to_le_bytes());
    b.extend_from_slice(&s.bits);
    b.extend_from_slice(&[0, 0]);
    for v in s.rng.iter().chain(s.offsets) {
        b.extend_from_slice(&v.to_le_bytes());
    }
    b.resize(280, 0);
    b
}

/// Convierte el juego. `bios` son uno o más `neogeo.zip`, por orden de preferencia.
pub fn convertir(g: &Juego, z: &Zip, bios: &[Zip], sistema: Sistema, zona: Zona) -> Result<Salida> {
    let mut reg = regiones(g, z)?;
    let falta = |r: &str| Error::Db(format!("{}: falta la región {r}", g.nombre));
    for w in reg.get_mut("maincpu").ok_or_else(|| falta("maincpu"))?.chunks_exact_mut(2) {
        w.swap(0, 1);
    }
    let sma = proteccion::aplicar(&g.cart, &mut reg).ok_or_else(|| falta("del cartucho"))?;

    let mut archivos: Vec<(String, Vec<u8>)> = Vec::new();
    let mut pon = |n: &str, d: Vec<u8>| archivos.push((n.to_string(), d));

    // Programa del Z80: la copia recargada, sin el espacio de los bancos.
    let m1 = match reg.remove("m1") {
        Some(m) => m,
        None => {
            let audio = reg.get("audiocpu").ok_or_else(|| falta("audiocpu"))?;
            let ops = &g.regiones.iter().find(|r| r.nombre == "audiocpu").unwrap().ops;
            let recarga = ops.iter().find_map(|o| if let Op::Reload { en, tam } = o { Some((*en, *tam)) } else { None });
            let (ini, tam) = match recarga {
                Some(x) => x,
                None if ops.iter().any(|o| matches!(o, Op::Copy { en: 0x10000, .. })) => {
                    let fin = ops.iter().map(|o| match o {
                        Op::Load { en, tam, .. } | Op::Cont { en, tam } | Op::Copy { en, tam, .. } => en + tam,
                        _ => 0,
                    }).max().unwrap_or(0);
                    (0x10000, fin - 0x10000)
                }
                None => (0, ops.iter().find_map(|o| if let Op::Load { tam, .. } = o { Some(*tam) } else { None }).ok_or_else(|| Error::Juego(format!("{}: MAME no tiene el programa de sonido de este juego; neo3ds no puede convertirlo.", g.nombre)))?),
            };
            audio.get(ini..(ini + tam).min(audio.len())).ok_or_else(|| falta("audiocpu"))?.to_vec()
        }
    };

    pon("p.bin", reg.remove("maincpu").unwrap());
    pon("s.bin", reg.remove("fixed").ok_or_else(|| falta("fixed"))?);
    if let Some(s) = sma {
        pon("sma.bin", sma_bin(s));
    }
    let banco = proteccion::banco_texto(&g.cart);
    if banco != 0 {
        pon("fixbank.bin", vec![banco]);
    }
    if g.cart.starts_with("pvc_") {
        pon("pvc.bin", vec![1]);
    }
    pon("m1.bin", m1);
    pon("v.bin", reg.remove("ymsnd:adpcma").ok_or_else(|| falta("ymsnd:adpcma"))?);
    if let Some(b) = reg.remove("ymsnd:adpcmb") {
        pon("vb.bin", b);
    }

    // BIOS: la de la zona elegida o, si no está, otra que sirva.
    let leer = |b: &Bios| -> Result<Option<Vec<u8>>> {
        match bios.iter().find(|z| z.tiene(b.1, TAM_BIOS)) {
            Some(z) => z.leer_crc(b.1),
            None => Ok(None),
        }
    };
    let primera = |v: &[&Bios]| -> Result<Option<Vec<u8>>> {
        for b in v {
            if let Some(d) = leer(b)? {
                return Ok(Some(d));
            }
        }
        Ok(None)
    };
    let (orden_aes, orden_mvs): (Vec<&Bios>, Vec<&Bios>) = match zona {
        Zona::Europa => (AES.iter().collect(), MVS_EU.iter().chain(&MVS_JP).chain(&MVS_US).collect()),
        Zona::Usa => (AES.iter().collect(), MVS_US.iter().chain(&MVS_EU).chain(&MVS_JP).collect()),
        Zona::Japon => (AES.iter().rev().collect(), MVS_JP.iter().chain(&MVS_EU).chain(&MVS_US).collect()),
    };
    let (aes, mvs) = (primera(&orden_aes)?, primera(&orden_mvs)?);
    if aes.is_none() && mvs.is_none() {
        return Err(Error::Bios("no hay ninguna BIOS de Neo Geo: agrega tu neogeo.zip en Avanzado.".into()));
    }
    let mut avisos = Vec::new();
    let quiere_mvs = match sistema {
        Sistema::Auto => g.cart == "boot_svcplus",
        Sistema::Aes => false,
        Sistema::Mvs => true,
    };
    let arcade = mvs.is_some() && (aes.is_none() || quiere_mvs);
    if sistema == Sistema::Aes && arcade {
        avisos.push("Pediste la BIOS de consola (AES), pero neogeo.zip no la trae (neo-epo.bin o neo-po.bin): el juego arrancará como arcade.".into());
    } else if sistema == Sistema::Mvs && !arcade {
        avisos.push("Pediste la BIOS de arcade (MVS), pero neogeo.zip no la trae: el juego arrancará como consola.".into());
    }
    let obligatorio = |b: &Bios| leer(b)?.ok_or_else(|| Error::Bios(format!("a neogeo.zip le falta {} (o es de otra versión).", b.0)));
    pon("biosmode.bin", vec![arcade as u8]);
    if let Some(d) = aes {
        pon("bios_aes.bin", d);
    }
    if let Some(d) = mvs {
        pon("bios_mvs.bin", d);
        pon("sfix.bin", obligatorio(&SFIX)?);
    }
    pon("lo.bin", obligatorio(&LO)?);

    let (pak, idx) = graficos(reg.remove("sprites").ok_or_else(|| falta("sprites"))?)?;
    pon("c.pak", pak);
    pon("c.idx", idx);

    let total: usize = archivos.iter().map(|(_, d)| d.len()).sum();
    if total > LIMITE_OLD_3DS {
        avisos.push(format!("El juego ocupa {} MB de memoria: en una Old 3DS puede fallar al cargar.", total >> 20));
    }
    Ok(Salida { archivos, romset: g.nombre.clone(), arcade, avisos })
}
