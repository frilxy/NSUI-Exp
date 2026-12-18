// Portadas y pantallas de título de libretro-thumbnails (GitHub).
const BASE = 'https://raw.githubusercontent.com/libretro-thumbnails/Nintendo_-_Game_Boy_Advance/master';

// libretro reemplaza estos caracteres por "_" en los nombres de archivo.
const limpiar = (s) => s.replace(/[&*/:`<>?\\|"]/g, '_');

export async function buscarMiniatura(tipo, nombres) {
  for (const n of nombres) {
    if (!n) continue;
    const url = `${BASE}/${tipo}/${encodeURIComponent(limpiar(n))}.png`;
    try {
      const r = await fetch(url);
      if (r.ok) return { datos: new Uint8Array(await r.arrayBuffer()), url };
    } catch {
      // sin conexión o bloqueado: se intenta el siguiente nombre
    }
  }
  return null;
}
