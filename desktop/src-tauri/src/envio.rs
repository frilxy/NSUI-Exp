//! «Instalar en 3DS» por red, como el NSUI original y servefiles.py de FBI:
//! NSUI-Exp sirve los CIAs por HTTP desde esta PC y FBI (Remote Install) los descarga.
//! - Por IP: se abre una conexión al puerto 5000 de la 3DS y se manda la lista de URLs
//!   (largo u32 big-endian + URLs separadas por saltos de línea). FBI responde 1 byte al terminar.
//! - Por QR: el código contiene las mismas URLs, para «Scan QR Code».
use serde::Serialize;
use std::io::{Read, Write};
use std::net::{SocketAddr, TcpStream, UdpSocket};
use std::path::PathBuf;
use std::sync::atomic::{AtomicBool, AtomicU64, Ordering};
use std::sync::{Arc, Mutex};
use std::time::Duration;
use tauri::Manager;

pub struct Archivo {
    nombre: String,
    ruta: PathBuf,
    tam: u64,
    enviados: Arc<AtomicU64>,
}

#[derive(Default)]
pub struct Envio {
    archivos: Vec<Archivo>,
    servidor: Option<Arc<tiny_http::Server>>,
    fbi_termino: Arc<AtomicBool>,
    error: Arc<Mutex<String>>,
}

pub type Estado = Mutex<Envio>;

fn carpeta(app: &tauri::AppHandle) -> Result<PathBuf, String> {
    let d = app.path().app_cache_dir().map_err(|e| e.to_string())?.join("envio");
    std::fs::create_dir_all(&d).map_err(|e| e.to_string())?;
    Ok(d)
}

/// Nombre seguro para la URL: solo letras, números, - y _.
fn slug(n: &str) -> String {
    let base = n.trim_end_matches(".cia");
    let s: String = base.chars().map(|c| if c.is_ascii_alphanumeric() || c == '-' { c } else { '_' }).collect();
    let s = s.trim_matches('_');
    let s = if s.is_empty() { "juego" } else { s };
    s.chars().take(60).collect()
}

fn detener(e: &mut Envio) {
    if let Some(s) = e.servidor.take() {
        s.unblock();
    }
    for a in e.archivos.drain(..) {
        let _ = std::fs::remove_file(&a.ruta);
    }
    e.fbi_termino.store(false, Ordering::SeqCst);
    *e.error.lock().unwrap() = String::new();
}

/// Empieza un envío nuevo (borra el anterior).
#[tauri::command]
pub fn envio_nuevo(estado: tauri::State<'_, Estado>) {
    detener(&mut estado.lock().unwrap());
}

/// Agrega un CIA (cuerpo binario; nombre en la cabecera «nombre»).
#[tauri::command]
pub fn envio_agregar(app: tauri::AppHandle, estado: tauri::State<'_, Estado>, request: tauri::ipc::Request<'_>) -> Result<(), String> {
    let tauri::ipc::InvokeBody::Raw(datos) = request.body() else {
        return Err("faltan los datos del CIA".into());
    };
    let nombre = request.headers().get("nombre").and_then(|v| v.to_str().ok()).map(crate::decodificar).unwrap_or_default();
    let mut e = estado.lock().unwrap();
    let n = format!("{:02}-{}.cia", e.archivos.len() + 1, slug(&nombre));
    let ruta = carpeta(&app)?.join(&n);
    std::fs::write(&ruta, datos).map_err(|e| e.to_string())?;
    e.archivos.push(Archivo { nombre: n, ruta, tam: datos.len() as u64, enviados: Arc::new(AtomicU64::new(0)) });
    Ok(())
}

/// IP de esta PC en la red de la 3DS (la interfaz que se usaría para llegar a ella).
fn ip_local(destino: &str) -> Option<String> {
    let s = UdpSocket::bind("0.0.0.0:0").ok()?;
    let d = if destino.trim().is_empty() { "192.168.1.1" } else { destino.trim() };
    s.connect((d, 5000)).ok()?;
    Some(s.local_addr().ok()?.ip().to_string())
}

#[derive(Serialize)]
pub struct Inicio {
    urls: Vec<String>,
    ip_pc: String,
    qr_svg: String,
}

/// Levanta el servidor HTTP con los CIAs agregados y devuelve las URLs y el QR.
#[tauri::command(rename_all = "snake_case")]
pub fn envio_iniciar(estado: tauri::State<'_, Estado>, ip_3ds: String) -> Result<Inicio, String> {
    let mut e = estado.lock().unwrap();
    if e.archivos.is_empty() {
        return Err("no hay CIAs para enviar".into());
    }
    if let Some(s) = e.servidor.take() {
        s.unblock();
    }
    let ip_pc = ip_local(&ip_3ds).ok_or("No encontré la red de esta PC. ¿Estás conectado al mismo Wi-Fi que la 3DS?")?;
    let servidor = [8380u16, 8381, 8382, 0]
        .iter()
        .find_map(|p| tiny_http::Server::http(SocketAddr::from(([0, 0, 0, 0], *p))).ok())
        .ok_or("No pude abrir un puerto para servir los CIAs.")?;
    let puerto = servidor.server_addr().to_ip().map(|a| a.port()).unwrap_or(8380);
    let servidor = Arc::new(servidor);
    let tabla: Vec<(String, PathBuf, u64, Arc<AtomicU64>)> =
        e.archivos.iter().map(|a| (a.nombre.clone(), a.ruta.clone(), a.tam, a.enviados.clone())).collect();
    let s2 = servidor.clone();
    std::thread::spawn(move || {
        for req in s2.incoming_requests() {
            let pedido = req.url().trim_start_matches('/').to_string();
            match tabla.iter().find(|(n, ..)| *n == pedido) {
                Some((_, ruta, tam, enviados)) => {
                    let (tam, enviados) = (*tam, enviados.clone());
                    let ruta = ruta.clone();
                    std::thread::spawn(move || {
                        if let Ok(f) = std::fs::File::open(&ruta) {
                            enviados.store(0, Ordering::SeqCst);
                            let lector = Contador { f, enviados };
                            let cab = tiny_http::Header::from_bytes(&b"Content-Type"[..], &b"application/octet-stream"[..]).unwrap();
                            // Sin «chunked»: tiny_http lo usa por defecto en archivos de más de 32 KB, pero FBI
                            // (httpc de la 3DS) necesita el Content-Length para saber el tamaño del CIA.
                            let r = tiny_http::Response::new(tiny_http::StatusCode(200), vec![cab], lector, Some(tam as usize), None)
                                .with_chunked_threshold(usize::MAX);
                            let _ = req.respond(r);
                        } else {
                            let _ = req.respond(tiny_http::Response::empty(404));
                        }
                    });
                }
                None => {
                    let _ = req.respond(tiny_http::Response::empty(404));
                }
            }
        }
    });
    e.servidor = Some(servidor);
    let urls: Vec<String> = e.archivos.iter().map(|a| format!("http://{ip_pc}:{puerto}/{}", a.nombre)).collect();
    let qr = qrcode::QrCode::new(urls.join("\n").as_bytes()).map_err(|e| format!("el código QR no cabe: {e}"))?;
    let qr_svg = qr.render::<qrcode::render::svg::Color>().min_dimensions(260, 260).quiet_zone(true).build();
    Ok(Inicio { urls, ip_pc, qr_svg })
}

struct Contador {
    f: std::fs::File,
    enviados: Arc<AtomicU64>,
}
impl Read for Contador {
    fn read(&mut self, buf: &mut [u8]) -> std::io::Result<usize> {
        let n = self.f.read(buf)?;
        self.enviados.fetch_add(n as u64, Ordering::SeqCst);
        Ok(n)
    }
}

/// Manda la lista de URLs a FBI («Receive URLs over the network», puerto 5000).
#[tauri::command(rename_all = "snake_case")]
pub fn envio_fbi(estado: tauri::State<'_, Estado>, ip_3ds: String, urls: Vec<String>) -> Result<(), String> {
    let ip: std::net::IpAddr = ip_3ds.trim().parse().map_err(|_| "Esa IP no es válida (ejemplo: 192.168.1.75).".to_string())?;
    let mut s = TcpStream::connect_timeout(&SocketAddr::new(ip, 5000), Duration::from_secs(6))
        .map_err(|_| "No respondió la 3DS. En FBI entra a Remote Install → Receive URLs over the network y revisa la IP.".to_string())?;
    let datos = urls.join("\n").into_bytes();
    s.write_all(&(datos.len() as u32).to_be_bytes()).map_err(|e| e.to_string())?;
    s.write_all(&datos).map_err(|e| e.to_string())?;
    let e = estado.lock().unwrap();
    let (fin, error) = (e.fbi_termino.clone(), e.error.clone());
    drop(e);
    fin.store(false, Ordering::SeqCst);
    // FBI manda un byte cuando termina de instalar todo (o cierra la conexión).
    std::thread::spawn(move || {
        let _ = s.set_read_timeout(Some(Duration::from_secs(60 * 60)));
        let mut b = [0u8; 1];
        if let Err(x) = s.read(&mut b) {
            *error.lock().unwrap() = x.to_string();
        }
        fin.store(true, Ordering::SeqCst);
    });
    Ok(())
}

#[derive(Serialize)]
pub struct Avance {
    archivos: Vec<(String, u64, u64)>,
    fbi_termino: bool,
}

#[tauri::command]
pub fn envio_estado(estado: tauri::State<'_, Estado>) -> Avance {
    let e = estado.lock().unwrap();
    Avance {
        archivos: e.archivos.iter().map(|a| (a.nombre.clone(), a.tam, a.enviados.load(Ordering::SeqCst).min(a.tam))).collect(),
        fbi_termino: e.fbi_termino.load(Ordering::SeqCst),
    }
}

/// Cierra el servidor y borra los CIAs temporales.
#[tauri::command]
pub fn envio_detener(estado: tauri::State<'_, Estado>) {
    detener(&mut estado.lock().unwrap());
}
