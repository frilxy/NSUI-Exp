<script>
  import { estado, obtenerMotor, sitioTraeRecursos, consolaPorExtension } from './lib/motor.svelte.js';
  import { lista, cargarLista, leerDatos } from './lib/proyectos.svelte.js';
  import { aviso, instalar, generarSeleccionados, exportarSeleccionados, borrarSeleccionados, importarArchivos, seleccionarTodos } from './lib/acciones.svelte.js';
  import { plataforma } from './lib/plataformas.js';
  import { ES_ESCRITORIO } from './lib/escritorio.js';
  import { idioma, IDIOMAS, cambiarIdioma, t } from './lib/i18n.svelte.js';
  import { licenciaFuenteCjk } from './lib/fuente-banner.js';
  import Biblioteca from './components/Biblioteca.svelte';
  import Consola from './components/Consola.svelte';
  import Crear from './components/Crear.svelte';
  import Recursos from './components/Recursos.svelte';
  import Inspector from './components/Inspector.svelte';
  import InstalarRed from './components/InstalarRed.svelte';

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
        Object.assign(aviso, { texto: t('Ese proyecto ya no existe en este navegador.'), tipo: 'error' });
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
      Object.assign(aviso, { texto: t('No reconozco la extensión de «{nombre}».', { nombre: file.name }), tipo: 'error' });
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
    const ok = (e) =>
      !aviso.ocupado && Object.assign(aviso, { texto: t('Guardado en {ruta}', { ruta: e.detail }), tipo: 'ok', avance: null });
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

<div class="raiz">
<div class="barra-de-menu" role="menubar">
  {#each [['archivo', t('Archivo')], ['proyecto', t('Proyecto')], ['herramientas', t('Herramientas')], ['ayuda', t('Ayuda')]] as [id, nombre]}
    <div class="menu">
      <button class="titulo-menu" class:abierto={menu === id} role="menuitem"
        onclick={(e) => { e.stopPropagation(); menu = menu === id ? '' : id; }}
        onmouseenter={() => menu && (menu = id)}>{nombre}</button>
      {#if menu === id}
        <div class="desplegable" role="menu">
          {#if id === 'archivo'}
            <button role="menuitem" onclick={() => hacer(() => entradaRom.click())}>{t('Nuevo proyecto desde ROM…')}</button>
            <button role="menuitem" onclick={() => hacer(() => entradaProyecto.click())}>{t('Abrir proyecto(s)…')}</button>
            <button role="menuitem" disabled={!n} onclick={() => hacer(exportarSeleccionados)}>{t('Exportar seleccionados…')}</button>
            <hr />
            <button role="menuitem" onclick={() => hacer(() => ir('#/'))}>{t('Biblioteca de proyectos')}</button>
          {:else if id === 'proyecto'}
            <button role="menuitem" disabled={!n || aviso.ocupado} onclick={() => hacer(generarSeleccionados)}>{t('Generar CIA de seleccionados')}{n ? ` (${n})` : ''}</button>
            <button role="menuitem" disabled={!lista.proyectos.length} onclick={() => hacer(() => seleccionarTodos(lista.proyectos.map((p) => p.id)))}>{t('Seleccionar / quitar todos')}</button>
            <button role="menuitem" disabled={!n} onclick={() => hacer(borrarSeleccionados)}>{t('Borrar seleccionados…')}</button>
          {:else if id === 'herramientas'}
            <button role="menuitem" onclick={() => hacer(() => ir('#/recursos'))}>{t('Recursos')} {estado.listo ? (estado.recursos ? '✓' : '⚠') : ''}</button>
            <button role="menuitem" onclick={() => hacer(() => ir('#/inspector'))}>{t('Inspeccionar CIA')}</button>
          {:else}
            <button role="menuitem" onclick={() => hacer(() => (acerca = true))}>{t('Acerca de NSUI-Exp')}</button>
          {/if}
        </div>
      {/if}
    </div>
  {/each}
  <select class="idioma" value={idioma.actual} onchange={(e) => cambiarIdioma(e.currentTarget.value)} aria-label={t('Idioma')}>
    {#each IDIOMAS as i (i.id)}<option value={i.id}>{i.nombre}</option>{/each}
  </select>
  <span class="marca">NSUI-Exp</span>
  <input type="file" hidden bind:this={entradaRom} onchange={(e) => { const f = e.currentTarget.files?.[0]; e.currentTarget.value = ''; if (f) nuevoDesdeRom(f); }} />
  <input type="file" hidden multiple accept=".nsuiproj" bind:this={entradaProyecto} onchange={(e) => { importarArchivos([...e.currentTarget.files]); e.currentTarget.value = ''; }} />
</div>

<main>
  {#if estado.error}
    <p class="error centro">{t('No se pudo cargar el motor: {error}', { error: estado.error })}</p>
  {:else if !estado.listo}
    <p class="muted centro">{t('Cargando el motor…')}</p>
  {:else if ruta.tipo === 'consola' && plataforma(ruta.id)}
    <Consola id={ruta.id} {ir} {nuevoDesdeRom} />
  {:else if (ruta.tipo === 'proyecto' || ruta.tipo === 'nuevo') && editor}
    {#key editor.clave}
      <Crear inicial={editor.inicial} {alGuardar} irARecursos={() => ir('#/recursos')}
        volver={() => ir(`#/consola/${editorPlataforma}`)} nombreConsola={t(plataforma(editorPlataforma)?.nombre ?? 'Biblioteca')} />
    {/key}
  {:else if ruta.tipo === 'recursos'}
    <div class="pagina"><button class="regresar" onclick={() => ir('#/')}>{t('← Biblioteca')}</button><h1>{t('Recursos')}</h1><Recursos /></div>
  {:else if ruta.tipo === 'inspector'}
    <div class="pagina"><button class="regresar" onclick={() => ir('#/')}>{t('← Biblioteca')}</button><h1>{t('Inspeccionar CIA')}</h1><Inspector /></div>
  {:else}
    <Biblioteca {ir} {nuevoDesdeRom} />
  {/if}
</main>

<footer class="estado" class:error={aviso.tipo === 'error'} class:ok={aviso.tipo === 'ok'}>
  {#if aviso.texto}
    <span>{aviso.texto}</span>
    {#if aviso.avance}<progress max={aviso.avance[1]} value={aviso.avance[0]}></progress>{/if}
    {#if !aviso.ocupado}<button class="enlace" onclick={() => (aviso.texto = '')}>{t('cerrar')}</button>{/if}
  {:else}
    <span class="muted">{ES_ESCRITORIO ? t('Versión de escritorio: los CIAs y proyectos exportados se guardan en tu carpeta Descargas.') : t('Todo se procesa en tu navegador: las ROMs, los proyectos y los CIAs no se suben a ningún servidor.')}</span>
  {/if}
</footer>
</div>

{#if instalar.ids}<InstalarRed ids={instalar.ids} cerrar={() => (instalar.ids = null)} />{/if}

{#if acerca}
  <div class="fondo" role="presentation" onclick={() => (acerca = false)}>
    <div class="dialogo" role="dialog" aria-label={t('Acerca de NSUI-Exp')} tabindex="-1" onclick={(e) => e.stopPropagation()} onkeydown={(e) => e.key === 'Escape' && (acerca = false)}>
      <h2>NSUI-Exp</h2>
      <p>{@html t('Continuación de <b>New Super Ultimate Injector for 3DS</b> de <b>Asdolo</b>, reescrita en Rust.')}</p>
      <p class="muted">{t('Motor v{version} (WebAssembly) · {modo} · {n} proyectos guardados.', { version: estado.version, modo: ES_ESCRITORIO ? t('escritorio') : t('web'), n: lista.proyectos.length })}</p>
      <h3>{t('Créditos')}</h3>
      <ul class="creditos">
        <li><b>Asdolo</b>: {@html t('New Super Ultimate Injector (beta 27), Ultimate GG VC Injector, Ultimate T16-PCE VC Injector, Ultimate Web Forwarder Maker y gba-sleephack. Las bases, plantillas y bancos de datos de NSUI salen de su trabajo.')}</li>
        <li><b>RetroArch / libretro</b> {@html t('y los autores de sus núcleos: FCEUmm, Nestopia, QuickNES, Gambatte, TGB Dual, mGBA, gpSP, Genesis Plus GX, PicoDrive, CATSFC, PocketSNES y FB Alpha.')}</li>
        <li><b>bubble2k16</b>: {t('Snes9x para 3DS y VirtuaNES para 3DS.')}</li>
        <li>{@html t('<b>BreadChaser</b>: PSX3D y BreadBox (PS1). <b>AverageJohtonian</b>: Windows PlayStation 3DS Forwarder, y la lista de nombres de PS1 que trae.')}</li>
        <li>{@html t('Los autores de <b>CPS Forwarder Creator</b> y <b>Neo-Geo Forwarder Creator</b> (bases de CPS1, CPS2 y Neo Geo).')}</li>
        <li>{@html t('<b>neo3ds</b>, de <b>zzcx88 / rootmyself</b>, <b>sbkim</b> y colaboradores: motor y convertidor de Neo Geo (<a href="https://github.com/zzcx88/neo3ds" target="_blank" rel="noreferrer">código fuente</a>, GPL-2.0, solo uso no comercial). Usa <b>gngeo</b> (Peponas Mathieu), <b>Cyclone 68000</b> (Dave, notaz), <b>DrZ80</b> (Reesy), <b>YM2610</b> (Jarek Burczynski, Tatsuyuki Satoh), <b>Zstandard</b> (Meta) y los datos y el descifrado de <b>MAME</b> (S. Smith, David Haywood, Fabio Priuli, Razoola, Mr.K y colaboradores).')}</li>
        <li>{@html t('<b>libretro-thumbnails</b> y <b>libretro-database</b>: portadas, pantallas de título y años de lanzamiento.')}</li>
        <li>{@html t('<b>devkitPro</b> (libctru, citro3d), <b>3DSGuy / profi200</b> (makerom), <b>dnasdw</b> (3dstool) y <b>Steveice10</b> (bannertool): formatos de 3DS que NSUI-Exp reimplementa.')}</li>
        <li>{@html t('<b>Rasmus Andersson</b>: fuente Inter (licencia OFL). Interfaz hecha con Svelte, y la versión de escritorio con Tauri.')}</li>
      </ul>
      <p class="muted">{@html t('La fuente para el texto chino del banner es <a href="{url}" target="_blank" rel="noreferrer">Source Han Sans SC</a> (licencia OFL 1.1).', { url: licenciaFuenteCjk })}</p>
      <button onclick={() => (acerca = false)}>{t('Cerrar')}</button>
    </div>
  </div>
{/if}

<style>
  .barra-de-menu { flex: none; position: relative; z-index: 20; height: 26px; padding: 0 13px 0 8px; background: var(--barra); display: flex; align-items: center; gap: 2px; }
  .menu { position: relative; }
  .titulo-menu { background: none; border: none; color: #F2F2F4; font-size: 12px; padding: 4px 8px; border-radius: 4px; }
  .titulo-menu:hover, .titulo-menu.abierto { background: #2E2E31 !important; }
  .desplegable { position: absolute; top: 25px; left: 0; min-width: 240px; padding: 5px; background: var(--panel2); border: 1px solid var(--line);
                 border-radius: 7px; box-shadow: 0 12px 30px #000a; display: flex; flex-direction: column; }
  .desplegable button { background: none; border: none; text-align: left; font-size: 12.5px; padding: 6px 10px; border-radius: 4px; }
  .desplegable button:hover:not(:disabled) { background: #2E2E31; }
  .desplegable hr { border: none; border-top: 1px solid var(--line); margin: 4px 2px; width: auto; }
  .idioma { margin-left: auto; font: inherit; font-size: 11.5px; color: #F2F2F4; background: #2E2E31; border: 1px solid var(--line2);
            border-radius: 4px; padding: 2px 5px; }
  .marca { margin-left: 10px; font-size: 11px; font-weight: 700; color: var(--muted); letter-spacing: 0.5px; }
  /* Ventana fija: menú arriba, barra de estado abajo y el contenido en medio (con su propio desplazamiento). */
  .raiz { height: 100vh; display: flex; flex-direction: column; }
  main { flex: 1; min-height: 0; overflow: auto; }
  .centro { text-align: center; padding: 60px 20px; }
  .pagina { max-width: 1000px; margin: 0 auto; padding: 16px 20px 48px; }
  .pagina h1 { font-size: 23px; margin: 14px 0 6px; }
  .regresar { font-size: 12px; padding: 5px 10px; margin-bottom: 12px; }
  .estado { flex: none; z-index: 10; height: 30px; padding: 0 16px; display: flex; align-items: center; gap: 12px;
            background: var(--barra); border-top: 1px solid var(--line); font-size: 12px; }
  .estado > span { white-space: nowrap; overflow: hidden; text-overflow: ellipsis; }
  .estado.error { color: var(--bad); }
  .estado.ok { color: var(--ok); }
  .estado progress { width: 180px; }
  .fondo { position: fixed; inset: 0; z-index: 30; background: #0009; display: flex; justify-content: center; align-items: center; }
  .dialogo { width: min(560px, 92vw); max-height: 85vh; overflow: auto; padding: 22px; border-radius: 12px; background: var(--panel2); border: 1px solid var(--line); }
  .dialogo h2 { margin: 0 0 8px; }
  .dialogo h3 { margin: 14px 0 6px; font-size: 14px; }
  .creditos { margin: 0 0 14px; padding-left: 18px; font-size: 12.5px; color: var(--suave); display: flex; flex-direction: column; gap: 5px; }
</style>
