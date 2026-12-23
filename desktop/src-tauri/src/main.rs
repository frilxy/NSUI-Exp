// NSUI-Exp para escritorio: la misma interfaz que la web, más:
//  - `recursos://`: entrega los recursos de la carpeta `recursos` que viene junto al .exe
//    (sin internet). Si falta alguno y configuraste tu sitio, lo pide al sitio con tu contraseña.
//  - `guardar_descarga`: guarda los CIAs y proyectos en tu carpeta Descargas.
#![cfg_attr(not(debug_assertions), windows_subsystem = "windows")]

mod envio;

use base64::Engine as _;
use serde::{Deserialize, Serialize};
use std::borrow::Cow;
use std::io::Read as _;
use std::path::PathBuf;
use tauri::http::{Response, StatusCode};
use tauri::{Manager, Runtime};

const SITIO_PREDETERMINADO: &str = "https://nsui-exp-web.vercel.app";

#[derive(Serialize, Deserialize, Default, Clone)]
struct Sitio {
    url: String,
    usuario: String,
    clave: String,
}

fn ruta_config<R: Runtime>(app: &tauri::AppHandle<R>) -> Option<PathBuf> {
    app.path().app_config_dir().ok().map(|d| d.join("sitio.json"))
}

fn leer_sitio<R: Runtime>(app: &tauri::AppHandle<R>) -> Option<Sitio> {
    let s = std::fs::read(ruta_config(app)?).ok()?;
    serde_json::from_slice(&s).ok()
}

fn pedir(sitio: &Sitio, nombre: &str) -> Result<Vec<u8>, (u16, String)> {
    let url = format!("{}/recursos/{}", sitio.url.trim_end_matches('/'), nombre);
    let auth = base64::engine::general_purpose::STANDARD.encode(format!("{}:{}", sitio.usuario, sitio.clave));
    let r = ureq::get(&url)
        .set("Authorization", &format!("Basic {auth}"))
        .set("Cache-Control", "no-cache")
        .timeout(std::time::Duration::from_secs(120))
        .call();
    match r {
        Ok(r) => {
            let mut v = Vec::new();
            r.into_reader().take(256 << 20).read_to_end(&mut v).map_err(|e| (502, e.to_string()))?;
            Ok(v)
        }
        Err(ureq::Error::Status(c, _)) => Err((c, format!("el sitio respondió {c}"))),
        Err(e) => Err((502, e.to_string())),
    }
}

/// Datos del sitio guardados (sin la contraseña).
#[tauri::command]
fn sitio_config(app: tauri::AppHandle) -> serde_json::Value {
    match leer_sitio(&app) {
        Some(s) => serde_json::json!({ "url": s.url, "usuario": s.usuario, "configurado": true }),
        None => serde_json::json!({ "url": SITIO_PREDETERMINADO, "usuario": "nsui", "configurado": false }),
    }
}

/// Prueba el sitio con esos datos y, si funciona, los guarda en este equipo.
#[tauri::command]
fn configurar_sitio(app: tauri::AppHandle, url: String, usuario: String, clave: String) -> Result<(), String> {
    let s = Sitio { url: url.trim().trim_end_matches('/').to_string(), usuario: usuario.trim().to_string(), clave };
    if !s.url.starts_with("https://") {
        return Err("La dirección debe empezar con https://".into());
    }
    match pedir(&s, "manifest.json") {
        Ok(_) => {}
        Err((401, _)) => return Err("Usuario o contraseña incorrectos.".into()),
        Err((_, e)) => return Err(format!("No se pudo conectar con el sitio: {e}")),
    }
    let ruta = ruta_config(&app).ok_or("no hay carpeta de configuración")?;
    std::fs::create_dir_all(ruta.parent().unwrap()).map_err(|e| e.to_string())?;
    std::fs::write(&ruta, serde_json::to_vec(&s).unwrap()).map_err(|e| e.to_string())?;
    Ok(())
}

/// Nombre de archivo sin rutas ni caracteres que Windows no acepta.
fn nombre_seguro(n: &str) -> String {
    let n: String = n.chars().filter(|c| !matches!(c, '/' | '\\' | ':' | '*' | '?' | '"' | '<' | '>' | '|') && !c.is_control()).collect();
    let n = n.trim().trim_start_matches('.').to_string();
    if n.is_empty() { "archivo".into() } else { n }
}

pub(crate) fn decodificar(s: &str) -> String {
    let b = s.as_bytes();
    let mut out = Vec::with_capacity(b.len());
    let mut i = 0;
    while i < b.len() {
        if b[i] == b'%' && i + 2 < b.len() {
            if let Ok(v) = u8::from_str_radix(&s[i + 1..i + 3], 16) {
                out.push(v);
                i += 3;
                continue;
            }
        }
        out.push(b[i]);
        i += 1;
    }
    String::from_utf8_lossy(&out).into_owned()
}

/// Guarda un archivo (CIA o proyecto) en Descargas, sin sobrescribir. Devuelve la ruta.
#[tauri::command]
fn guardar_descarga(app: tauri::AppHandle, request: tauri::ipc::Request<'_>) -> Result<String, String> {
    let tauri::ipc::InvokeBody::Raw(datos) = request.body() else {
        return Err("faltan los datos del archivo".into());
    };
    let nombre = request.headers().get("nombre").and_then(|v| v.to_str().ok()).map(decodificar).unwrap_or_default();
    let nombre = nombre_seguro(&nombre);
    let dir = app.path().download_dir().or_else(|_| app.path().document_dir()).map_err(|e| e.to_string())?;
    std::fs::create_dir_all(&dir).map_err(|e| e.to_string())?;
    let (base, ext) = match nombre.rfind('.') {
        Some(p) if p > 0 => (nombre[..p].to_string(), nombre[p..].to_string()),
        _ => (nombre.clone(), String::new()),
    };
    let mut ruta = dir.join(&nombre);
    let mut n = 2;
    while ruta.exists() {
        ruta = dir.join(format!("{base} ({n}){ext}"));
        n += 1;
    }
    std::fs::write(&ruta, datos).map_err(|e| e.to_string())?;
    Ok(ruta.to_string_lossy().into_owned())
}

/// Carpeta `recursos` que viene con el programa. Se busca:
/// - Windows/Linux: junto al ejecutable (o junto al .AppImage en Linux);
/// - Mac: dentro de la app (NSUI-Exp.app/Contents/Resources/recursos) o junto a NSUI-Exp.app.
fn carpeta_local() -> Option<PathBuf> {
    let exe = std::env::current_exe().ok()?;
    let dir_exe = exe.parent()?.to_path_buf();
    let mut candidatos = vec![dir_exe.join("recursos"), dir_exe.join("../Resources/recursos"), dir_exe.join("../../../recursos")];
    if let Some(ai) = std::env::var_os("APPIMAGE") {
        if let Some(d) = PathBuf::from(ai).parent() {
            candidatos.insert(0, d.join("recursos"));
        }
    }
    candidatos.into_iter().find(|d| d.join("manifest.json").is_file())
}

/// ¿Trae el programa sus recursos?
#[tauri::command]
fn recursos_locales() -> bool {
    carpeta_local().is_some()
}

fn respuesta(codigo: u16, tipo: &str, cuerpo: Vec<u8>) -> Response<Cow<'static, [u8]>> {
    Response::builder()
        .status(StatusCode::from_u16(codigo).unwrap_or(StatusCode::BAD_GATEWAY))
        .header("Access-Control-Allow-Origin", "*")
        .header("Cache-Control", "no-store")
        .header("Content-Type", tipo)
        .body(Cow::Owned(cuerpo))
        .unwrap()
}

fn main() {
    tauri::Builder::default()
        .manage(envio::Estado::default())
        .register_asynchronous_uri_scheme_protocol("recursos", |ctx, req, responder| {
            let app = ctx.app_handle().clone();
            let nombre = decodificar(req.uri().path().trim_start_matches('/'));
            std::thread::spawn(move || {
                // Solo nombres de archivo de la carpeta de recursos.
                if nombre.is_empty() || nombre.contains(['/', '\\']) || nombre.contains("..") {
                    return responder.respond(respuesta(404, "text/plain", b"no existe".to_vec()));
                }
                let tipo = if nombre.ends_with(".json") { "application/json" } else { "application/octet-stream" };
                // 1) La carpeta «recursos» junto al programa.
                if let Some(dir) = carpeta_local() {
                    if let Ok(v) = std::fs::read(dir.join(&nombre)) {
                        return responder.respond(respuesta(200, tipo, v));
                    }
                }
                // 2) Tu sitio (si lo configuraste).
                let Some(sitio) = leer_sitio(&app) else {
                    return responder.respond(respuesta(401, "text/plain", b"falta configurar el sitio".to_vec()));
                };
                match pedir(&sitio, &nombre) {
                    Ok(v) => responder.respond(respuesta(200, tipo, v)),
                    Err((c, e)) => responder.respond(respuesta(c, "text/plain", e.into_bytes())),
                }
            });
        })
        .invoke_handler(tauri::generate_handler![sitio_config, configurar_sitio, guardar_descarga, recursos_locales,
            envio::envio_nuevo, envio::envio_agregar, envio::envio_iniciar, envio::envio_fbi, envio::envio_estado, envio::envio_detener])
        .run(tauri::generate_context!())
        .expect("no se pudo iniciar NSUI-Exp");
}
