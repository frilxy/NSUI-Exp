// Carga única del motor (WebAssembly) con los recursos guardados en el navegador.
import init, { Engine, engine_version, inspect_cia, cia_icon_rgba } from './engine/nsui_engine.js';
import { leerRecursos, guardarRecursos, borrarRecursos } from './almacen.js';
import { URL_RECURSOS } from './escritorio.js';
import { t, trMensaje } from './i18n.svelte.js';

let promesa = null;
let motor = null;

// `version` cambia cada vez que cambian los recursos cargados.
export const estado = $state({ listo: false, version: '', recursos: 0, cambios: 0, error: '' });
export let consolas = [];

export function obtenerMotor() {
  if (!promesa) {
    promesa = (async () => {
      try {
        await init();
        motor = new Engine();
        consolas = JSON.parse(Engine.platforms());
        const lista = await leerRecursos().catch(() => []);
        for (const { name, data } of lista) motor.add_asset(name, data);
        estado.recursos = lista.length;
        estado.version = engine_version();
        estado.listo = true;
        estado.cambios++;
        return motor;
      } catch (e) {
        estado.error = trMensaje(e?.message ?? e);
        throw e;
      }
    })();
  }
  return promesa;
}

export function consola(id) {
  return consolas.find((c) => c.id === id);
}

export function consolaPorExtension(nombre) {
  const ext = (nombre.match(/\.([^.]+)$/)?.[1] || '').toLowerCase();
  return Engine.platform_for_extension(ext);
}

export function recursosDe(id) {
  return motor ? JSON.parse(motor.asset_list(id)) : [];
}

export function faltanDe(id, metodo) {
  if (!motor) return [];
  return JSON.parse(metodo ? motor.missing_method(id, metodo) : motor.missing(id));
}

/** Agrega archivos elegidos por el usuario; devuelve cuántos se reconocieron. */
export async function agregarArchivos(files) {
  const m = await obtenerMotor();
  const nuevos = [];
  for (const f of files) {
    if (!Engine.is_known_asset(f.name)) continue;
    const data = new Uint8Array(await f.arrayBuffer());
    m.add_asset(f.name, data);
    nuevos.push({ name: f.name, data });
  }
  if (nuevos.length) await guardarRecursos(nuevos);
  estado.recursos = (await leerRecursos()).length;
  estado.cambios++;
  return nuevos.length;
}

export async function olvidarRecursos() {
  await borrarRecursos();
  try {
    localStorage.removeItem(CLAVE_SHA);
  } catch {
    // nada
  }
  motor?.free();
  motor = new Engine();
  estado.recursos = 0;
  estado.cambios++;
}

// ----------------------------------------------- Descarga automática desde el sitio

const CLAVE_SHA = 'nsui-recursos-sha';
let manifiesto = null;

async function leerManifiesto() {
  if (manifiesto === null) {
    try {
      const r = await fetch(URL_RECURSOS + 'manifest.json', { cache: 'no-cache' });
      manifiesto = r.ok ? await r.json() : { files: [] };
    } catch {
      manifiesto = { files: [] };
    }
  }
  return manifiesto;
}

/** Vuelve a leer la lista de recursos del sitio (p. ej. después de poner la contraseña en escritorio). */
export function reiniciarManifiesto() {
  manifiesto = null;
}

function shasGuardados() {
  try {
    return JSON.parse(localStorage.getItem(CLAVE_SHA) || '{}');
  } catch {
    return {};
  }
}

/** ¿El sitio trae recursos? */
export async function sitioTraeRecursos() {
  return (await leerManifiesto()).files.length > 0;
}

/**
 * Descarga (si hace falta) los recursos de una consola y los guarda en el navegador.
 * `avance(hechos, total)` recibe bytes. Devuelve cuántos archivos se descargaron.
 */
export async function asegurarRecursos(idConsola, avance = () => {}, metodo = '') {
  const m = await obtenerMotor();
  const man = await leerManifiesto();
  if (!man.files.length) return 0;
  const shas = shasGuardados();
  const lista = metodo ? JSON.parse(m.asset_list_method(idConsola, metodo)) : recursosDe(idConsola);
  const necesarios = new Set(lista.map((r) => r.name));
  const bajar = man.files.filter((f) => necesarios.has(f.name) && (shas[f.name] !== f.sha256 || !m.has_asset(f.name)));
  if (!bajar.length) return 0;
  const total = bajar.reduce((a, f) => a + f.size, 0);
  let hechos = 0;
  avance(0, total);
  const nuevos = [];
  for (const f of bajar) {
    const r = await fetch(URL_RECURSOS + encodeURIComponent(f.name));
    if (!r.ok) throw new Error(t('no se pudo descargar {nombre} ({estado})', { nombre: f.name, estado: r.status }));
    const partes = [];
    const lector = r.body.getReader();
    for (;;) {
      const { done, value } = await lector.read();
      if (done) break;
      partes.push(value);
      hechos += value.length;
      avance(hechos, total);
    }
    const data = new Uint8Array(await new Blob(partes).arrayBuffer());
    m.add_asset(f.name, data);
    nuevos.push({ name: f.name, data });
    shas[f.name] = f.sha256;
  }
  await guardarRecursos(nuevos);
  try {
    localStorage.setItem(CLAVE_SHA, JSON.stringify(shas));
  } catch {
    // sin localStorage: se volverán a comprobar la próxima vez
  }
  estado.recursos = (await leerRecursos()).length;
  estado.cambios++;
  return nuevos.length;
}

export { inspect_cia, cia_icon_rgba };
