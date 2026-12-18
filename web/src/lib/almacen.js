// Recursos privados guardados SOLO en este navegador (IndexedDB).
const DB = 'nsui-exp';
const STORE = 'recursos';

function abrir() {
  return new Promise((resolve, reject) => {
    const r = indexedDB.open(DB, 1);
    r.onupgradeneeded = () => r.result.createObjectStore(STORE);
    r.onsuccess = () => resolve(r.result);
    r.onerror = () => reject(r.error);
  });
}

function fin(tx) {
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
