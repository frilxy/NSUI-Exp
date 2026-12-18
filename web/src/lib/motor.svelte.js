// Carga única del motor (WebAssembly) con los recursos guardados en el navegador.
import init, { Engine, engine_version, inspect_cia, cia_icon_rgba } from './engine/nsui_engine.js';
import { leerRecursos, guardarRecursos, borrarRecursos } from './almacen.js';

let promesa = null;
let motor = null;

// `version` cambia cada vez que cambian los recursos cargados.
export const estado = $state({ listo: false, version: '', recursos: 0, cambios: 0, error: '' });
export let consolas = [];

export function obtenerMotor() {
  if (!promesa) {
    promesa = (async () => {
      try {
        await init();
        motor = new Engine();
        consolas = JSON.parse(Engine.platforms());
        const lista = await leerRecursos().catch(() => []);
        for (const { name, data } of lista) motor.add_asset(name, data);
        estado.recursos = lista.length;
        estado.version = engine_version();
        estado.listo = true;
        estado.cambios++;
        return motor;
      } catch (e) {
        estado.error = String(e?.message ?? e);
        throw e;
      }
    })();
  }
  return promesa;
}

export function consola(id) {
  return consolas.find((c) => c.id === id);
}

export function consolaPorExtension(nombre) {
  const ext = (nombre.match(/\.([^.]+)$/)?.[1] || '').toLowerCase();
  return Engine.platform_for_extension(ext);
}

export function recursosDe(id) {
  return motor ? JSON.parse(motor.asset_list(id)) : [];
}

export function faltanDe(id) {
  return motor ? JSON.parse(motor.missing(id)) : [];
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
  estado.cambios++;
  return nuevos.length;
}

export async function olvidarRecursos() {
  await borrarRecursos();
  motor?.free();
  motor = new Engine();
  estado.recursos = 0;
  estado.cambios++;
}

export { inspect_cia, cia_icon_rgba };
