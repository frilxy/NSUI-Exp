// Candado de todo el sitio (incluidos /recursos): usuario y contraseña por HTTP Basic.
// Se configuran en Vercel → Settings → Environment Variables:
//   NSUI_CLAVE   (obligatoria)  — sin ella el sitio queda cerrado.
//   NSUI_USUARIO (opcional)     — por defecto "nsui".
import { next } from '@vercel/functions';

export const config = { matcher: ['/', '/(.*)'] };

function iguales(a, b) {
  // Comparación en tiempo constante.
  let d = a.length ^ b.length;
  for (let i = 0; i < Math.max(a.length, b.length); i++) d |= (a.charCodeAt(i) || 0) ^ (b.charCodeAt(i) || 0);
  return d === 0;
}

const texto = { 'content-type': 'text/plain; charset=utf-8', 'cache-control': 'no-store' };

export default function middleware(request) {
  const clave = process.env.NSUI_CLAVE;
  if (!clave) {
    return new Response('Sitio cerrado: falta configurar NSUI_CLAVE en Vercel.', { status: 503, headers: texto });
  }
  const usuario = process.env.NSUI_USUARIO || 'nsui';
  const h = request.headers.get('authorization') || '';
  if (h.startsWith('Basic ')) {
    try {
      const datos = new TextDecoder().decode(Uint8Array.from(atob(h.slice(6)), (c) => c.charCodeAt(0)));
      const i = datos.indexOf(':');
      if (i > 0 && iguales(datos.slice(0, i), usuario) && iguales(datos.slice(i + 1), clave)) return next();
    } catch {
      // encabezado mal formado → se pide de nuevo
    }
  }
  return new Response('Se necesita usuario y contraseña.', {
    status: 401,
    headers: { ...texto, 'www-authenticate': 'Basic realm="NSUI-Exp", charset="UTF-8"' },
  });
}
