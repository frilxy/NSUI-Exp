// Generar el CIA de un proyecto guardado (lo usan el editor y la biblioteca).
import { obtenerMotor, consola, asegurarRecursos, faltanDe } from './motor.svelte.js';
import { nombreArchivo } from './util.js';
import { t, trMensaje } from './i18n.svelte.js';
import { aplicarFuenteBanner } from './fuente-banner.js';

export const TIPOS_ARCHIVO = ['border', 'bottom', 'vc_patch', 'gba_bios', 'fds_bios', 'neogeo_bios', 'icon_bin', 'banner_bin'];

/** Archivos del usuario del proyecto (bordes, parches, BIOS, IPS...) → motor. */
export function aplicarExtras(motor, extras) {
  for (const k of TIPOS_ARCHIVO) {
    try {
      motor.set_file(k, extras?.files?.[k]?.data ?? new Uint8Array());
    } catch {
      motor.set_file(k, new Uint8Array());
    }
  }
  motor.clear_ips();
  for (const i of extras?.ips ?? []) motor.add_ips(i.data);
}

export function imagenIcono(d) {
  return d.iconoFuente === 'portada' ? d.portada : d.iconoFuente === 'archivo' ? d.iconoArchivo : null;
}
export function imagenBanner(d) {
  return d.bannerFuente === 'titulo' ? d.titulo : d.bannerFuente === 'archivo' ? d.bannerArchivo : null;
}

export function nombreCia(o) {
  const met = consola(o.platform)?.methods.find((m) => m.id === o.method);
  return `${nombreArchivo(o.short_name)} (${met?.name.replace(/[()]/g, '') ?? o.method}).cia`;
}

/** Arma el CIA de los datos de un proyecto. Devuelve {cia, nombre, avisos}. */
export async function generarCia(d, avance) {
  const motor = await obtenerMotor();
  await asegurarRecursos(d.o.platform, avance, d.o.method);
  const faltan = faltanDe(d.o.platform, d.o.method);
  if (faltan.length)
    throw new Error(t('faltan {n} recursos ({lista}…)', { n: faltan.length, lista: faltan.slice(0, 3).join(', ') }));
  motor.set_icon_image(imagenIcono(d) ?? new Uint8Array());
  motor.set_banner_image(imagenBanner(d) ?? new Uint8Array());
  aplicarExtras(motor, d.extras);
  await aplicarFuenteBanner(motor, d.o);
  const cia = motor.export(d.rom, JSON.stringify(d.o));
  const rep = JSON.parse(motor.last_report());
  return { cia, nombre: nombreCia(d.o), avisos: (rep.warnings || []).map(trMensaje) };
}
