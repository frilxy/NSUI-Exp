// Diferencias de la versión de escritorio (Tauri) frente a la web.
export const ES_ESCRITORIO = typeof window !== 'undefined' && !!window.__TAURI_INTERNALS__;

// En escritorio los recursos llegan por el protocolo propio `recursos://`, que los pide al sitio
// con tu usuario y contraseña. En Windows (WebView2) ese protocolo se escribe http://recursos.localhost/.
export const URL_RECURSOS = !ES_ESCRITORIO
  ? '/recursos/'
  : navigator.userAgent.includes('Windows')
    ? 'http://recursos.localhost/'
    : 'recursos://localhost/';

export function invocar(cmd, args, opciones) {
  return window.__TAURI_INTERNALS__.invoke(cmd, args, opciones);
}
