// Acciones sobre varios proyectos: generar CIAs, exportar, importar y borrar.
import { lista, leerDatos, borrar, guardar, marcar, empaquetar, desempaquetar, cargarLista } from './proyectos.svelte.js';
import { generarCia } from './generar.js';
import { descargar, nombreArchivo, tam } from './util.js';
import { t, trMensaje } from './i18n.svelte.js';

// Mensaje de la barra de estado: {texto, tipo: 'info'|'ok'|'error', avance?: [hechos, total]}
export const aviso = $state({ texto: '', tipo: 'info', avance: null, ocupado: false });

// «Instalar en 3DS» (escritorio): ids de los proyectos a mandar, o null si el diálogo está cerrado.
export const instalar = $state({ ids: null });

function decir(texto, tipo = 'info', avance = null) {
  Object.assign(aviso, { texto, tipo, avance });
}

const seleccionados = () => lista.proyectos.filter((p) => lista.seleccion.includes(p.id));

export async function generarSeleccionados() {
  const ps = seleccionados();
  if (!ps.length || aviso.ocupado) return;
  aviso.ocupado = true;
  const errores = [];
  let hechos = 0;
  for (const p of ps) {
    decir(t('Generando {i} de {n}: {nombre}…', { i: hechos + 1, n: ps.length, nombre: p.nombre }), 'info', [hechos, ps.length]);
    await new Promise((r) => setTimeout(r, 20));
    try {
      const d = await leerDatos(p.id);
      const { cia, nombre } = await generarCia(d, (h, total) =>
        decir(
          t('Descargando recursos para {nombre}: {hechos} de {total}', { nombre: p.nombre, hechos: tam(h), total: tam(total) }),
          'info',
          [hechos, ps.length],
        ),
      );
      descargar(cia, nombre);
      await marcar(p.id, { ciaFecha: Date.now() });
    } catch (e) {
      errores.push(`${p.nombre}: ${trMensaje(e?.message ?? e)}`);
    }
    hechos++;
  }
  aviso.ocupado = false;
  if (errores.length)
    decir(
      t('Se generaron {ok} de {total}. Fallaron: {errores}', {
        ok: hechos - errores.length,
        total: ps.length,
        errores: errores.join(' · '),
      }),
      'error',
    );
  else decir(t(ps.length > 1 ? 'Listo: {n} CIAs en tu carpeta de descargas.' : 'Listo: {n} CIA en tu carpeta de descargas.', { n: ps.length }), 'ok');
}

export async function exportarSeleccionados() {
  const ps = seleccionados();
  if (!ps.length) return;
  decir(t('Empaquetando proyectos…'));
  const items = [];
  for (const p of ps) items.push({ meta: $state.snapshot(p), datos: await leerDatos(p.id) });
  const archivo = empaquetar(items);
  const nombre = ps.length === 1 ? `${nombreArchivo(ps[0].nombre)}.nsuiproj` : t('Proyectos NSUI-Exp ({n}).nsuiproj', { n: ps.length });
  descargar(archivo, nombre);
  decir(t('Exportado: {nombre} ({tam}).', { nombre, tam: tam(archivo.length) }), 'ok');
}

export async function importarArchivos(files) {
  let n = 0;
  const errores = [];
  for (const f of files) {
    try {
      const items = desempaquetar(new Uint8Array(await f.arrayBuffer()));
      for (const { meta, datos } of items) {
        await guardar(meta, datos);
        n++;
      }
    } catch (e) {
      errores.push(`${f.name}: ${trMensaje(e?.message ?? e)}`);
    }
  }
  await cargarLista();
  if (errores.length) decir(t('Se abrieron {n} proyecto(s). Con error: {errores}', { n, errores: errores.join(' · ') }), 'error');
  else decir(t(n === 1 ? 'Se abrieron {n} proyecto.' : 'Se abrieron {n} proyectos.', { n }), 'ok');
  return n;
}

export async function borrarSeleccionados() {
  const ps = seleccionados();
  if (!ps.length) return;
  const nombres = ps.slice(0, 5).map((p) => p.nombre).join(', ') + (ps.length > 5 ? '…' : '');
  const texto = t(
    ps.length > 1
      ? '¿Borrar {n} proyectos de este navegador?\n\n{lista}\n\nNo se puede deshacer (si quieres conservarlos, expórtalos antes).'
      : '¿Borrar {n} proyecto de este navegador?\n\n{lista}\n\nNo se puede deshacer (si quieres conservarlos, expórtalos antes).',
    { n: ps.length, lista: nombres },
  );
  if (!confirm(texto)) return;
  await borrar(ps.map((p) => p.id));
  decir(t(ps.length > 1 ? 'Se borraron {n} proyectos.' : 'Se borraron {n} proyecto.', { n: ps.length }), 'ok');
}

export function seleccionarTodos(ids) {
  const todos = ids.every((id) => lista.seleccion.includes(id));
  lista.seleccion = todos ? lista.seleccion.filter((id) => !ids.includes(id)) : [...new Set([...lista.seleccion, ...ids])];
}

export function alternar(id) {
  lista.seleccion = lista.seleccion.includes(id) ? lista.seleccion.filter((x) => x !== id) : [...lista.seleccion, id];
}
