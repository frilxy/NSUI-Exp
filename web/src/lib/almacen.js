// Recursos privados guardados SOLO en este navegador (IndexedDB).
const DB = 'nsui-exp';
const STORE = 'recursos';

// v2: además de los recursos, los proyectos (datos ligeros) y su contenido (ROM, imágenes...).
export function abrir() {
  return new Promise((resolve, reject) => {
    const r = indexedDB.open(DB, 2);
    r.onupgradeneeded = () => {
      for (const s of [STORE, 'proyectos', 'proyectos_datos'])
        if (!r.result.objectStoreNames.contains(s)) r.result.createObjectStore(s);
    };
    r.onsuccess = () => resolve(r.result);
    r.onerror = () => reject(r.error);
  });
}

export function fin(tx) {
  return new Promise((resolve, reject) => {
    tx.oncomplete = () => resolve();
    tx.onerror = () => reject(tx.error);
    tx.onabort = () => reject(tx.error);
  });
}

export async function guardarRecursos(lista) {
  const db = await abrir();
  const tx = db.transaction(STORE, 'readwrite');
  for (const { name, data } of lista) tx.objectStore(STORE).put(data, name);
  await fin(tx);
  db.close();
}

export async function leerRecursos() {
  const db = await abrir();
  const tx = db.transaction(STORE, 'readonly');
  const out = [];
  await new Promise((resolve, reject) => {
    const c = tx.objectStore(STORE).openCursor();
    c.onsuccess = () => {
      const cur = c.result;
      if (!cur) return resolve();
      out.push({ name: cur.key, data: cur.value });
      cur.continue();
    };
    c.onerror = () => reject(c.error);
  });
  db.close();
  return out;
}

export async function borrarRecursos() {
  const db = await abrir();
  const tx = db.transaction(STORE, 'readwrite');
  tx.objectStore(STORE).clear();
  await fin(tx);
  db.close();
}
