// Acciones sobre varios proyectos: generar CIAs, exportar, importar y borrar.
import { lista, leerDatos, borrar, guardar, marcar, empaquetar, desempaquetar, cargarLista } from './proyectos.svelte.js';
import { generarCia } from './generar.js';
import { descargar, nombreArchivo, tam } from './util.js';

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
    decir(`Generando ${hechos + 1} de ${ps.length}: ${p.nombre}…`, 'info', [hechos, ps.length]);
    await new Promise((r) => setTimeout(r, 20));
    try {
      const d = await leerDatos(p.id);
      const { cia, nombre } = await generarCia(d, (h, t) =>
        decir(`Descargando recursos para ${p.nombre}: ${tam(h)} de ${tam(t)}`, 'info', [hechos, ps.length]),
      );
      descargar(cia, nombre);
      await marcar(p.id, { ciaFecha: Date.now() });
    } catch (e) {
      errores.push(`${p.nombre}: ${e?.message ?? e}`);
    }
    hechos++;
  }
  aviso.ocupado = false;
  if (errores.length) decir(`Se generaron ${hechos - errores.length} de ${ps.length}. Fallaron: ${errores.join(' · ')}`, 'error');
  else decir(`Listo: ${ps.length} CIA${ps.length > 1 ? 's' : ''} en tu carpeta de descargas.`, 'ok');
}

export async function exportarSeleccionados() {
  const ps = seleccionados();
  if (!ps.length) return;
  decir('Empaquetando proyectos…');
  const items = [];
  for (const p of ps) items.push({ meta: $state.snapshot(p), datos: await leerDatos(p.id) });
  const archivo = empaquetar(items);
  const nombre = ps.length === 1 ? `${nombreArchivo(ps[0].nombre)}.nsuiproj` : `Proyectos NSUI-Exp (${ps.length}).nsuiproj`;
  descargar(archivo, nombre);
  decir(`Exportado: ${nombre} (${tam(archivo.length)}).`, 'ok');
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
      errores.push(`${f.name}: ${e?.message ?? e}`);
    }
  }
  await cargarLista();
  if (errores.length) decir(`Se abrieron ${n} proyecto(s). Con error: ${errores.join(' · ')}`, 'error');
  else decir(`Se abrieron ${n} proyecto${n === 1 ? '' : 's'}.`, 'ok');
  return n;
}

export async function borrarSeleccionados() {
  const ps = seleccionados();
  if (!ps.length) return;
  const nombres = ps.slice(0, 5).map((p) => p.nombre).join(', ') + (ps.length > 5 ? '…' : '');
  if (!confirm(`¿Borrar ${ps.length} proyecto${ps.length > 1 ? 's' : ''} de este navegador?\n\n${nombres}\n\nNo se puede deshacer (si quieres conservarlos, expórtalos antes).`))
    return;
  await borrar(ps.map((p) => p.id));
  decir(`Se borraron ${ps.length} proyecto${ps.length > 1 ? 's' : ''}.`, 'ok');
}

export function seleccionarTodos(ids) {
  const todos = ids.every((id) => lista.seleccion.includes(id));
  lista.seleccion = todos ? lista.seleccion.filter((id) => !ids.includes(id)) : [...new Set([...lista.seleccion, ...ids])];
}

export function alternar(id) {
  lista.seleccion = lista.seleccion.includes(id) ? lista.seleccion.filter((x) => x !== id) : [...lista.seleccion, id];
}
