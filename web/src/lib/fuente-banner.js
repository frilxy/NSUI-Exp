// Fuente CJK para el pie del banner (Source Han Sans SC, licencia OFL).
// El motor usa Liberation Sans Bold por defecto, que no tiene glifos chinos.
// Cuando el texto del pie contiene caracteres CJK se le pasa esta fuente al motor.

import fuenteUrl from '../../../assets/fonts/SourceHanSansSC-Bold.otf?url';
import licenciaUrl from '../../../assets/fonts/LICENSE-SourceHanSans.txt?url';

const URL_FUENTE = fuenteUrl;
export const licenciaFuenteCjk = licenciaUrl;

// Caracteres CJK (han, kana, hangul) y puntuación / formas de ancho completo.
const CJK = /[\u2E80-\u2FFF\u3000-\u303F\u3040-\u30FF\u3400-\u4DBF\u4E00-\u9FFF\uF900-\uFAFF\uFF00-\uFFEF\uAC00-\uD7AF]/;

let promesa = null;
let cola = Promise.resolve();
let motorActual = null;
let fuenteActual = null; // null = fuente incluida en el motor, 'cjk' = Source Han Sans

export function necesitaFuenteCjk(texto) {
  return CJK.test(texto || '');
}

/** Texto efectivo del pie, igual que en el motor (si footer1 está vacío usa short_name). */
export function textoPie(o) {
  const linea1 = (o?.footer1 ?? '').trim() ? o.footer1 : (o?.short_name ?? '');
  return `${linea1}\n${o?.footer2 ?? ''}`;
}

export function cargarFuenteCjk() {
  if (!promesa) {
    promesa = fetch(URL_FUENTE)
      .then((r) => {
        if (!r.ok) throw new Error(`no se pudo cargar la fuente para chino (${r.status})`);
        return r.arrayBuffer();
      })
      .then((b) => new Uint8Array(b));
    promesa.catch(() => {
      promesa = null;
    });
  }
  return promesa;
}

/**
 * Aplica al motor la fuente que necesita el texto del pie.
 * Las llamadas se encadenan para que una carga lenta no pise un cambio posterior.
 * Devuelve true si hubo que cambiar la fuente del motor.
 */
export function usarFuenteBanner(motor, texto) {
  const tarea = cola.then(async () => {
    if (!motor) return false;
    const deseado = necesitaFuenteCjk(texto) ? 'cjk' : null;
    if (motor === motorActual && deseado === fuenteActual) return false;
    if (deseado) motor.set_footer_font(await cargarFuenteCjk());
    else motor.set_footer_font(new Uint8Array());
    motorActual = motor;
    fuenteActual = deseado;
    return true;
  });
  cola = tarea.catch(() => {});
  return tarea;
}

/** Variante que recibe las opciones del proyecto. */
export function aplicarFuenteBanner(motor, o) {
  return usarFuenteBanner(motor, textoPie(o));
}
