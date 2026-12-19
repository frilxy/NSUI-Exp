<script>
  import { estado, obtenerMotor, sitioTraeRecursos, consolaPorExtension } from './lib/motor.svelte.js';
  import { lista, cargarLista, leerDatos } from './lib/proyectos.svelte.js';
  import { aviso, generarSeleccionados, exportarSeleccionados, borrarSeleccionados, importarArchivos, seleccionarTodos } from './lib/acciones.svelte.js';
  import { plataforma } from './lib/plataformas.js';
  import { ES_ESCRITORIO } from './lib/escritorio.js';
  import Biblioteca from './components/Biblioteca.svelte';
  import Consola from './components/Consola.svelte';
  import Crear from './components/Crear.svelte';
  import Recursos from './components/Recursos.svelte';
  import Inspector from './components/Inspector.svelte';

  // ---------- Rutas (#/, #/consola/nes, #/proyecto/<id>, #/nuevo, #/recursos, #/inspector)
  let ruta = $state(leerRuta());
  function leerRuta() {
    const [, tipo = '', id = ''] = (location.hash || '#/').split('/');
    return { tipo, id: decodeURIComponent(id) };
  }
  function ir(hash) {
    if (location.hash === hash) ruta = leerRuta();
    else location.hash = hash;
  }

  // ---------- Editor
  let editor = $state.raw(null); // {clave, inicial}
  let editorId = $state('');
  let editorPlataforma = $state('');
  let claves = 0;

  async function abrirRuta(r) {
    if (r.tipo === 'proyecto' && r.id && r.id !== editorId) {
      if (!lista.cargado) await cargarLista();
      const meta = lista.proyectos.find((p) => p.id === r.id);
      const datos = meta && (await leerDatos(r.id));
      if (!meta || !datos) {
        Object.assign(aviso, { texto: 'Ese proyecto ya no existe en este navegador.', tipo: 'error' });
        ir('#/');
        return;
      }
      editorId = meta.id;
      editorPlataforma = meta.platform;
      editor = { clave: ++claves, inicial: { meta, datos } };
    }
  }
  $effect(() => {
    abrirRuta(ruta);
  });

  async function nuevoDesdeRom(file) {
    await obtenerMotor();
    if (file.name.toLowerCase().endsWith('.nsuiproj')) {
      importarArchivos([file]);
      return;
    }
    const id = consolaPorExtension(file.name);
    if (!id) {
      Object.assign(aviso, { texto: `No reconozco la extensión de «${file.name}».`, tipo: 'error' });
      return;
    }
    editorId = '';
    editorPlataforma = id;
    editor = { clave: ++claves, inicial: { archivo: file } };
    ir('#/nuevo');
  }

  function alGuardar(meta) {
    editorPlataforma = meta.platform;
    if (editorId !== meta.id) {
      editorId = meta.id;
      if (ruta.tipo === 'nuevo') {
        history.replaceState(null, '', '#/proyecto/' + meta.id);
        ruta = leerRuta();
      }
    }
  }

  // Escritorio: avisos de archivos guardados en Descargas.
  $effect(() => {
    const ok = (e) => !aviso.ocupado && Object.assign(aviso, { texto: 'Guardado en ' + e.detail, tipo: 'ok', avance: null });
    const mal = (e) => Object.assign(aviso, { texto: e.detail, tipo: 'error', avance: null });
    window.addEventListener('nsui-guardado', ok);
    window.addEventListener('nsui-error', mal);
    return () => {
      window.removeEventListener('nsui-guardado', ok);
      window.removeEventListener('nsui-error', mal);
    };
  });

  // ---------- Arranque
  obtenerMotor().then(async () => {
    await cargarLista().catch(() => {});
    if (!estado.recursos && !(await sitioTraeRecursos())) ir('#/recursos');
  });

  // ---------- Menús
  let menu = $state('');
  let acerca = $state(false);
  let entradaRom = $state(), entradaProyecto = $state();
  const n = $derived(lista.seleccion.length);
  function hacer(f) {
    menu = '';
    f();
  }
</script>

<svelte:window onhashchange={() => (ruta = leerRuta())} onclick={() => (menu = '')} />

<div class="barra-de-menu" role="menubar">
  {#each [['archivo', 'Archivo'], ['proyecto', 'Proyecto'], ['herramientas', 'Herramientas'], ['ayuda', 'Ayuda']] as [id, nombre]}
    <div class="menu">
      <button class="titulo-menu" class:abierto={menu === id} role="menuitem"
        onclick={(e) => { e.stopPropagation(); menu = menu === id ? '' : id; }}
        onmouseenter={() => menu && (menu = id)}>{nombre}</button>
      {#if menu === id}
        <div class="desplegable" role="menu">
          {#if id === 'archivo'}
            <button role="menuitem" onclick={() => hacer(() => entradaRom.click())}>Nuevo proyecto desde ROM…</button>
            <button role="menuitem" onclick={() => hacer(() => entradaProyecto.click())}>Abrir proyecto(s)…</button>
            <button role="menuitem" disabled={!n} onclick={() => hacer(exportarSeleccionados)}>Exportar seleccionados…</button>
            <hr />
            <button role="menuitem" onclick={() => hacer(() => ir('#/'))}>Biblioteca de proyectos</button>
          {:else if id === 'proyecto'}
            <button role="menuitem" disabled={!n || aviso.ocupado} onclick={() => hacer(generarSeleccionados)}>Generar CIA de seleccionados{n ? ` (${n})` : ''}</button>
            <button role="menuitem" disabled={!lista.proyectos.length} onclick={() => hacer(() => seleccionarTodos(lista.proyectos.map((p) => p.id)))}>Seleccionar / quitar todos</button>
            <button role="menuitem" disabled={!n} onclick={() => hacer(borrarSeleccionados)}>Borrar seleccionados…</button>
          {:else if id === 'herramientas'}
            <button role="menuitem" onclick={() => hacer(() => ir('#/recursos'))}>Recursos {estado.listo ? (estado.recursos ? '✓' : '⚠') : ''}</button>
            <button role="menuitem" onclick={() => hacer(() => ir('#/inspector'))}>Inspeccionar CIA</button>
          {:else}
            <button role="menuitem" onclick={() => hacer(() => (acerca = true))}>Acerca de NSUI-Exp</button>
          {/if}
        </div>
      {/if}
    </div>
  {/each}
  <span class="marca">NSUI-Exp</span>
  <input type="file" hidden bind:this={entradaRom} onchange={(e) => { const f = e.currentTarget.files?.[0]; e.currentTarget.value = ''; if (f) nuevoDesdeRom(f); }} />
  <input type="file" hidden multiple accept=".nsuiproj" bind:this={entradaProyecto} onchange={(e) => { importarArchivos([...e.currentTarget.files]); e.currentTarget.value = ''; }} />
</div>

<main>
  {#if estado.error}
    <p class="error centro">No se pudo cargar el motor: {estado.error}</p>
  {:else if !estado.listo}
    <p class="muted centro">Cargando el motor…</p>
  {:else if ruta.tipo === 'consola' && plataforma(ruta.id)}
    <Consola id={ruta.id} {ir} {nuevoDesdeRom} />
  {:else if (ruta.tipo === 'proyecto' || ruta.tipo === 'nuevo') && editor}
    <div class="editor">
      <button class="regresar" onclick={() => ir(`#/consola/${editorPlataforma}`)}>← {plataforma(editorPlataforma)?.nombre ?? 'Biblioteca'}</button>
      {#key editor.clave}
        <Crear inicial={editor.inicial} {alGuardar} irARecursos={() => ir('#/recursos')} />
      {/key}
    </div>
  {:else if ruta.tipo === 'recursos'}
    <div class="pagina"><button class="regresar" onclick={() => ir('#/')}>← Biblioteca</button><h1>Recursos</h1><Recursos /></div>
  {:else if ruta.tipo === 'inspector'}
    <div class="pagina"><button class="regresar" onclick={() => ir('#/')}>← Biblioteca</button><h1>Inspeccionar CIA</h1><Inspector /></div>
  {:else}
    <Biblioteca {ir} {nuevoDesdeRom} />
  {/if}
</main>

<footer class="estado" class:error={aviso.tipo === 'error'} class:ok={aviso.tipo === 'ok'}>
  {#if aviso.texto}
    <span>{aviso.texto}</span>
    {#if aviso.avance}<progress max={aviso.avance[1]} value={aviso.avance[0]}></progress>{/if}
    {#if !aviso.ocupado}<button class="enlace" onclick={() => (aviso.texto = '')}>cerrar</button>{/if}
  {:else}
    <span class="muted">{ES_ESCRITORIO ? 'Versión de escritorio: los CIAs y proyectos exportados se guardan en tu carpeta Descargas.' : 'Todo se procesa en tu navegador: las ROMs, los proyectos y los CIAs no se suben a ningún servidor.'}</span>
  {/if}
</footer>

{#if acerca}
  <div class="fondo" role="presentation" onclick={() => (acerca = false)}>
    <div class="dialogo" role="dialog" aria-label="Acerca de NSUI-Exp" tabindex="-1" onclick={(e) => e.stopPropagation()} onkeydown={(e) => e.key === 'Escape' && (acerca = false)}>
      <h2>NSUI-Exp</h2>
      <p>Continuación de <b>New Super Ultimate Injector for 3DS</b> de Asdolo, reescrita en Rust.</p>
      <p class="muted">Motor v{estado.version} (WebAssembly) · {ES_ESCRITORIO ? 'escritorio' : 'web'} · {lista.proyectos.length} proyectos guardados en este navegador.</p>
      <button onclick={() => (acerca = false)}>Cerrar</button>
    </div>
  </div>
{/if}

<style>
  .barra-de-menu { position: sticky; top: 0; z-index: 20; height: 26px; padding: 0 13px 0 8px; background: var(--barra); display: flex; align-items: center; gap: 2px; }
  .menu { position: relative; }
  .titulo-menu { background: none; border: none; color: #F2F2F4; font-size: 12px; padding: 4px 8px; border-radius: 4px; }
  .titulo-menu:hover, .titulo-menu.abierto { background: #2E2E31 !important; }
  .desplegable { position: absolute; top: 25px; left: 0; min-width: 240px; padding: 5px; background: var(--panel2); border: 1px solid var(--line);
                 border-radius: 7px; box-shadow: 0 12px 30px #000a; display: flex; flex-direction: column; }
  .desplegable button { background: none; border: none; text-align: left; font-size: 12.5px; padding: 6px 10px; border-radius: 4px; }
  .desplegable button:hover:not(:disabled) { background: #2E2E31; }
  .desplegable hr { border: none; border-top: 1px solid var(--line); margin: 4px 2px; width: auto; }
  .marca { margin-left: auto; font-size: 11px; font-weight: 700; color: var(--muted); letter-spacing: 0.5px; }
  main { min-height: calc(100vh - 26px - 30px); }
  .centro { text-align: center; padding: 60px 20px; }
  .editor, .pagina { max-width: 1000px; margin: 0 auto; padding: 16px 20px 48px; }
  .pagina h1 { font-size: 23px; margin: 14px 0 6px; }
  .regresar { font-size: 12px; padding: 5px 10px; margin-bottom: 12px; }
  .estado { position: sticky; bottom: 0; z-index: 10; height: 30px; padding: 0 16px; display: flex; align-items: center; gap: 12px;
            background: var(--barra); border-top: 1px solid var(--line); font-size: 12px; }
  .estado > span { white-space: nowrap; overflow: hidden; text-overflow: ellipsis; }
  .estado.error { color: var(--bad); }
  .estado.ok { color: var(--ok); }
  .estado progress { width: 180px; }
  .fondo { position: fixed; inset: 0; z-index: 30; background: #0009; display: flex; justify-content: center; align-items: center; }
  .dialogo { width: min(420px, 90vw); padding: 22px; border-radius: 12px; background: var(--panel2); border: 1px solid var(--line); }
  .dialogo h2 { margin: 0 0 8px; }
</style>
