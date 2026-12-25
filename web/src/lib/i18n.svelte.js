// Idioma de la interfaz: chino simplificado (por defecto) o español (el original).
import { UI } from './traducciones.js';
import { MOTOR, REGLAS } from './traducciones-motor.js';

const TEXTOS = { ...UI, ...MOTOR };
const CLAVE = 'nsui-idioma';

export const IDIOMAS = [
  { id: 'zh', nombre: '简体中文' },
  { id: 'es', nombre: 'Español' },
];

function leerIdioma() {
  try {
    const g = localStorage.getItem(CLAVE);
    if (g === 'zh' || g === 'es') return g;
  } catch {
    // sin localStorage
  }
  // Esta versión está pensada para usuarios chinos: chino por defecto.
  return 'zh';
}

export const idioma = $state({ actual: leerIdioma() });

export function aplicarIdioma() {
  if (typeof document !== 'undefined') {
    document.documentElement.lang = idioma.actual === 'zh' ? 'zh-CN' : 'es';
  }
}

export function cambiarIdioma(valor) {
  if (valor !== 'zh' && valor !== 'es') return;
  idioma.actual = valor;
  try {
    localStorage.setItem(CLAVE, valor);
  } catch {
    // sin localStorage
  }
  aplicarIdioma();
}

aplicarIdioma();

/** Traduce un texto de la interfaz. `parametros` rellena los {marcadores}. */
export function t(texto, parametros) {
  if (!texto) return texto;
  let s = idioma.actual === 'zh' ? (TEXTOS[texto] ?? texto) : texto;
  if (parametros) {
    s = s.replace(/\{(\w+)\}/g, (marca, nombre) =>
      Object.prototype.hasOwnProperty.call(parametros, nombre) ? String(parametros[nombre]) : marca,
    );
  }
  return s;
}

/** Traduce un aviso o error que viene del motor (Rust), con valores ya rellenados. */
export function trMensaje(texto) {
  if (!texto || idioma.actual !== 'zh') return texto;
  const s = String(texto);
  const exacto = TEXTOS[s];
  if (exacto) return exacto;
  for (const [regla, reemplazo] of REGLAS) {
    if (regla.test(s)) return s.replace(regla, reemplazo);
  }
  // Mensajes del tipo «archivo.zip: explicación»: traduce la explicación si se conoce.
  const dos = s.indexOf(': ');
  if (dos > 0) {
    const resto = s.slice(dos + 2);
    const traducido = trMensaje(resto);
    if (traducido !== resto) return s.slice(0, dos + 2) + traducido;
  }
  return s;
}

/** Nombres del tipo «RetroArch - Avance rápido»: traduce las partes por separado. */
export function traducirFuncion(nombre) {
  return String(nombre ?? '')
    .split(' - ')
    .map((parte) => t(parte))
    .join(' - ');
}

/** Locale para fechas y horas. */
export function localeFecha() {
  return idioma.actual === 'zh' ? 'zh-CN' : 'es-MX';
}
