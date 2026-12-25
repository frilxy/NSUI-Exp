// Proyectos guardados en este navegador (IndexedDB), como los .nsuiproj de la versión de escritorio.
// «proyectos» guarda lo ligero (para listar rápido) y «proyectos_datos» la ROM, imágenes y archivos.
import { abrir, fin } from './almacen.js';
import { t } from './i18n.svelte.js';

export const lista = $state({ proyectos: [], cargado: false, seleccion: [] });

function pedir(req) {
  return new Promise((resolve, reject) => {
    req.onsuccess = () => resolve(req.result);
    req.onerror = () => reject(req.error);
  });
}

export async function cargarLista() {
  const db = await abrir();
  const todos = await pedir(db.transaction('proyectos').objectStore('proyectos').getAll());
  db.close();
  todos.sort((a, b) => b.modificado - a.modificado);
  lista.proyectos = todos;
  lista.cargado = true;
  lista.seleccion = lista.seleccion.filter((id) => todos.some((p) => p.id === id));
  return todos;
}

export function nuevoId() {
  return crypto.randomUUID();
}

/** Guarda (o actualiza) un proyecto. `meta`: {id, platform, nombre, metodo, metodoNombre, icono, ciaFecha}. */
export async function guardar(meta, datos) {
  const db = await abrir();
  const tx = db.transaction(['proyectos', 'proyectos_datos'], 'readwrite');
  const m = { ...meta, modificado: Date.now() };
  if (!m.creado) m.creado = m.modificado;
  tx.objectStore('proyectos').put(m, m.id);
  if (datos) tx.objectStore('proyectos_datos').put(datos, m.id);
  await fin(tx);
  db.close();
  const i = lista.proyectos.findIndex((p) => p.id === m.id);
  if (i >= 0) lista.proyectos[i] = m;
  else lista.proyectos.unshift(m);
  lista.proyectos.sort((a, b) => b.modificado - a.modificado);
  return m;
}

/** Cambia solo datos ligeros (sin tocar la fecha de modificación si `tocar` es false). */
export async function marcar(id, cambios, tocar = false) {
  const p = lista.proyectos.find((x) => x.id === id);
  if (!p) return;
  const db = await abrir();
  const tx = db.transaction('proyectos', 'readwrite');
  const m = { ...$state.snapshot(p), ...cambios };
  if (tocar) m.modificado = Date.now();
  tx.objectStore('proyectos').put(m, id);
  await fin(tx);
  db.close();
  Object.assign(p, cambios);
}

export async function leerDatos(id) {
  const db = await abrir();
  const d = await pedir(db.transaction('proyectos_datos').objectStore('proyectos_datos').get(id));
  db.close();
  return d;
}

export async function borrar(ids) {
  const db = await abrir();
  const tx = db.transaction(['proyectos', 'proyectos_datos'], 'readwrite');
  for (const id of ids) {
    tx.objectStore('proyectos').delete(id);
    tx.objectStore('proyectos_datos').delete(id);
  }
  await fin(tx);
  db.close();
  lista.proyectos = lista.proyectos.filter((p) => !ids.includes(p.id));
  lista.seleccion = lista.seleccion.filter((id) => !ids.includes(id));
}

export function contar(platform) {
  return lista.proyectos.filter((p) => p.platform === platform).length;
}

// ---------- Archivo .nsuiproj ----------
// «NSUIPROJ» + versión (u32) + largo del JSON (u32) + JSON + bloques binarios.
// En el JSON cada Uint8Array se reemplaza por {"$bin": índice}.
const MAGIA = new TextEncoder().encode('NSUIPROJ');

export function empaquetar(items) {
  const bloques = [];
  const quitar = (v) => {
    if (v instanceof Uint8Array) return { $bin: bloques.push(v) - 1 };
    if (Array.isArray(v)) return v.map(quitar);
    if (v && typeof v === 'object') return Object.fromEntries(Object.entries(v).map(([k, x]) => [k, quitar(x)]));
    return v;
  };
  const cuerpo = quitar({ formato: 'nsui-exp', version: 1, proyectos: items });
  cuerpo.bloques = bloques.map((b) => b.length);
  const json = new TextEncoder().encode(JSON.stringify(cuerpo));
  const total = 16 + json.length + bloques.reduce((s, b) => s + b.length, 0);
  const out = new Uint8Array(total);
  const dv = new DataView(out.buffer);
  out.set(MAGIA, 0);
  dv.setUint32(8, 1, true);
  dv.setUint32(12, json.length, true);
  out.set(json, 16);
  let off = 16 + json.length;
  for (const b of bloques) {
    out.set(b, off);
    off += b.length;
  }
  return out;
}

export function desempaquetar(buf) {
  if (buf.length < 16 || MAGIA.some((c, i) => buf[i] !== c)) throw new Error(t('No es un archivo de proyecto de NSUI-Exp (.nsuiproj).'));
  const dv = new DataView(buf.buffer, buf.byteOffset, buf.byteLength);
  const largo = dv.getUint32(12, true);
  const cuerpo = JSON.parse(new TextDecoder().decode(buf.subarray(16, 16 + largo)));
  const bloques = [];
  let off = 16 + largo;
  for (const n of cuerpo.bloques) {
    bloques.push(buf.slice(off, off + n));
    off += n;
  }
  const poner = (v) => {
    if (v && typeof v === 'object' && !Array.isArray(v) && '$bin' in v) return bloques[v.$bin];
    if (Array.isArray(v)) return v.map(poner);
    if (v && typeof v === 'object') return Object.fromEntries(Object.entries(v).map(([k, x]) => [k, poner(x)]));
    return v;
  };
  return poner(cuerpo.proyectos);
}
