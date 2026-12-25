import { ES_ESCRITORIO, invocar } from './escritorio.js';
import { t, trMensaje } from './i18n.svelte.js';
export const tam = (n) => (n >= 1048576 ? (n / 1048576).toFixed(1) + ' MB' : n >= 1024 ? (n / 1024).toFixed(1) + ' KB' : n + ' B');

/** Quita (...) y [...] del nombre, como NSUI. */
export const sinParentesis = (s) => (s || '').replace(/\[.*?\]|\(.*?\)/g, '').replace(/\s+/g, ' ').trim();

export function descargar(bytes, nombre) {
  if (ES_ESCRITORIO) {
    // Escritorio: se guarda directo en la carpeta Descargas.
    return invocar('guardar_descarga', bytes, { headers: { nombre: encodeURIComponent(nombre) } })
      .then((ruta) => window.dispatchEvent(new CustomEvent('nsui-guardado', { detail: ruta })))
      .catch((e) =>
        window.dispatchEvent(
          new CustomEvent('nsui-error', { detail: t('No se pudo guardar {nombre}: {error}', { nombre, error: trMensaje(e) }) }),
        ),
      );
  }
  const url = URL.createObjectURL(new Blob([bytes], { type: 'application/octet-stream' }));
  const a = Object.assign(document.createElement('a'), { href: url, download: nombre });
  document.body.append(a);
  a.click();
  a.remove();
  setTimeout(() => URL.revokeObjectURL(url), 10000);
}

/** Nombre de archivo seguro (letras, números, espacios, . _ -). */
export const nombreArchivo = (s) =>
  (s || 'juego').normalize('NFD').replace(/[\u0300-\u036f]/g, '').replace(/[^\p{L}\p{N} ._-]/gu, '').replace(/\s+/g, ' ').trim() || t('juego');
