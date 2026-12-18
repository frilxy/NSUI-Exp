// Portadas y pantallas de título de libretro-thumbnails (GitHub).
const BASE = 'https://raw.githubusercontent.com/libretro-thumbnails';

// libretro reemplaza estos caracteres por "_" en los nombres de archivo.
const limpiar = (s) => s.replace(/[&*/:`<>?\\|"]/g, '_');
const esImagen = (d) => d.length > 8 && d[0] === 0x89 && d[1] === 0x50 && d[2] === 0x4e && d[3] === 0x47;

async function traer(url, saltos = 0) {
  const r = await fetch(url);
  if (!r.ok) return null;
  const datos = new Uint8Array(await r.arrayBuffer());
  if (esImagen(datos)) return { datos, url };
  // Algunas miniaturas son enlaces simbólicos de Git: el archivo trae el nombre del destino.
  if (saltos < 2 && datos.length < 512) {
    const destino = new TextDecoder().decode(datos).trim();
    if (destino.endsWith('.png') && !destino.includes('\n')) {
      const carpeta = url.slice(0, url.lastIndexOf('/') + 1);
      const partes = destino.split('/').map((p) => (p === '..' || p === '.' ? p : encodeURIComponent(p)));
      return traer(new URL(partes.join('/'), carpeta).href, saltos + 1);
    }
  }
  return null;
}

export async function buscarMiniatura(sistema, tipo, nombres) {
  for (const n of nombres) {
    if (!n) continue;
    try {
      const r = await traer(`${BASE}/${sistema}/master/${tipo}/${encodeURIComponent(limpiar(n))}.png`);
      if (r) return r;
    } catch {
      // sin conexión o bloqueado: se intenta el siguiente nombre
    }
  }
  return null;
}
