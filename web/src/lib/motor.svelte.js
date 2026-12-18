// Carga única del motor (WebAssembly) con los recursos guardados en el navegador.
import init, { Engine, engine_version, inspect_cia, cia_icon_rgba } from './engine/nsui_engine.js';
import { leerRecursos, guardarRecursos, borrarRecursos } from './almacen.js';

let promesa = null;
let motor = null;

export const estado = $state({ listo: false, version: '', faltan: [], recursos: 0, error: '' });

function refrescar() {
  estado.faltan = JSON.parse(motor.missing_gba());
}

export function obtenerMotor() {
  if (!promesa) {
    promesa = (async () => {
      try {
        await init();
        motor = new Engine();
        const lista = await leerRecursos().catch(() => []);
        for (const { name, data } of lista) motor.add_asset(name, data);
        estado.recursos = lista.length;
        estado.version = engine_version();
        refrescar();
        estado.listo = true;
        return motor;
      } catch (e) {
        estado.error = String(e?.message ?? e);
        throw e;
      }
    })();
  }
  return promesa;
}

export function listaRecursosGba() {
  return JSON.parse(Engine.gba_asset_list());
}

export function tieneRecurso(nombre) {
  return motor ? motor.has_asset(nombre) : false;
}

/** Agrega archivos elegidos por el usuario; devuelve cuántos se reconocieron. */
export async function agregarArchivos(files) {
  const m = await obtenerMotor();
  const nuevos = [];
  for (const f of files) {
    if (!Engine.is_known_asset(f.name)) continue;
    const data = new Uint8Array(await f.arrayBuffer());
    m.add_asset(f.name, data);
    nuevos.push({ name: f.name, data });
  }
  if (nuevos.length) await guardarRecursos(nuevos);
  estado.recursos = (await leerRecursos()).length;
  refrescar();
  return nuevos.length;
}

export async function olvidarRecursos() {
  await borrarRecursos();
  motor?.free();
  motor = new Engine();
  estado.recursos = 0;
  refrescar();
}

export { inspect_cia, cia_icon_rgba };
