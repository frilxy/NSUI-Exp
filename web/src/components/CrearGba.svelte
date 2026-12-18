<script>
  import { untrack } from 'svelte';
  import { estado, obtenerMotor } from '../lib/motor.svelte.js';
  import { buscarMiniatura } from '../lib/miniaturas.js';
  import { tam, sinParentesis, descargar, nombreArchivo } from '../lib/util.js';

  let { irARecursos } = $props();

  let motor = $state.raw(null);
  let rom = $state(null); // Uint8Array
  let romNombre = $state('');
  let info = $state(null);
  let dragging = $state(false);
  let error = $state('');
  let aviso = $state('');
  let creando = $state(false);
  let resultado = $state(null);

  // Imágenes
  let iconoFuente = $state('portada'); // portada | archivo | ninguna
  let bannerFuente = $state('titulo'); // titulo | archivo | ninguna
  let portada = $state(null);
  let titulo = $state(null);
  let iconoArchivo = $state(null);
  let bannerArchivo = $state(null);
  let buscando = $state(false);
  let version = $state(0); // cambia cuando cambian las imágenes cargadas en el motor

  let o = $state({
    method: 'vc', title_id: '', product_code: '', short_name: '', long_name: '', publisher: '',
    icon_frame: 'nintendo', icon_fit_height: false,
    banner_fit_height: false, banner_offset_x: 0, banner_offset_y: 0, frame_color: '#8050ba',
    footer1: '', footer2: '', footer_brightness: 32,
    save_index: 0, color: 'original',
    pixel_perfect: false, bilinear: true, rewind: false, autosave: true,
    hide_activity: false, version_minor: 0, version_micro: 0,
  });

  let cIcono = $state(), cCara = $state(), cPie = $state();

  const titleIdValido = $derived(/^[0-9A-Fa-f]{5}$/.test(o.title_id));
  const codigoValido = $derived(/^[0-9A-Za-z]{1,10}$/.test(o.product_code));
  const mb = $derived(rom ? rom.length / 1048576 : 0);
  const listo = $derived(estado.listo && !estado.faltan.length);

  $effect(() => {
    obtenerMotor().then((m) => (motor = m));
  });

  async function abrirRom(file) {
    if (!file) return;
    error = ''; aviso = ''; resultado = null;
    if (!/\.(gba|agb|bin)$/i.test(file.name)) {
      error = 'Elige una ROM de Game Boy Advance (.gba).';
      return;
    }
    motor = await obtenerMotor();
    if (estado.faltan.length) {
      error = 'Primero carga la carpeta de recursos.';
      return;
    }
    rom = new Uint8Array(await file.arrayBuffer());
    romNombre = file.name;
    info = JSON.parse(motor.gba_rom_info(rom));
    const base = file.name.replace(/\.[^.]+$/, '');
    // La base MAME junta regiones con " ~ ": se elige la que coincide con el archivo.
    const variantes = (info.db_name || '').split(' ~ ').map(sinParentesis).filter(Boolean);
    const plano = (t) => t.toLowerCase().replace(/[^a-z0-9]/g, '');
    const nombre = variantes.find((v) => plano(base).includes(plano(v))) || variantes[0] || sinParentesis(base) || info.internal_title;
    const crc = parseInt(info.crc32, 16);
    Object.assign(o, {
      short_name: nombre,
      long_name: '',
      publisher: info.db_publisher || '',
      title_id: Math.max(crc & 0xfffff, 0x10000).toString(16).toUpperCase().padStart(5, '0'),
      product_code: info.serial || 'NSUI',
      save_index: info.save_default,
      footer1: dosLineas(nombre),
      footer2: info.db_year ? `Año: ${info.db_year}` : '',
      method: mb > 32 ? 'mgba' : 'vc',
    });
    portada = titulo = null;
    iconoFuente = 'portada'; bannerFuente = 'titulo';
    buscando = true;
    const nombres = [base, info.db_name];
    const [p, t] = await Promise.all([buscarMiniatura('Named_Boxarts', nombres), buscarMiniatura('Named_Titles', nombres)]);
    portada = p?.datos ?? null;
    titulo = t?.datos ?? null;
    buscando = false;
    if (!portada) iconoFuente = 'ninguna';
    if (!titulo) bannerFuente = 'ninguna';
  }

  // Pasa al motor las imágenes elegidas.
  $effect(() => {
    if (!motor) return;
    const ic = iconoFuente === 'portada' ? portada : iconoFuente === 'archivo' ? iconoArchivo : null;
    const bn = bannerFuente === 'titulo' ? titulo : bannerFuente === 'archivo' ? bannerArchivo : null;
    try {
      motor.set_icon_image(ic ?? new Uint8Array());
      motor.set_banner_image(bn ?? new Uint8Array());
      aviso = '';
    } catch (e) {
      aviso = 'No se pudo leer la imagen: ' + (e?.message ?? e);
    }
    untrack(() => version++);
  });

  function pintar(canvas, rgba, w, h, offset = 0) {
    if (!canvas) return;
    const datos = new Uint8ClampedArray(rgba.buffer, rgba.byteOffset + offset, w * h * 4);
    canvas.getContext('2d').putImageData(new ImageData(datos, w, h), 0, 0);
  }

  // Vistas previas (con una pequeña espera para no recalcular en cada tecla).
  let espera;
  $effect(() => {
    const json = JSON.stringify(o);
    const _ = version;
    if (!motor || !info) return;
    clearTimeout(espera);
    espera = setTimeout(() => {
      try {
        pintar(cIcono, motor.preview_icon(json), 48, 48);
        const b = motor.preview_banner(json);
        pintar(cCara, b, 128, 128);
        pintar(cPie, b, 256, 64, 128 * 128 * 4);
      } catch (e) {
        aviso = String(e?.message ?? e);
      }
    }, 120);
  });

  /** Parte un nombre largo en dos líneas parejas para el pie del banner. */
  function dosLineas(t) {
    if (t.length <= 20 || !t.includes(' ')) return t;
    let mejor = -1;
    for (let i = t.indexOf(' '); i !== -1; i = t.indexOf(' ', i + 1))
      if (mejor < 0 || Math.abs(i - t.length / 2) < Math.abs(mejor - t.length / 2)) mejor = i;
    return t.slice(0, mejor) + '\n' + t.slice(mejor + 1);
  }

  async function leerImagen(e, destino) {
    const f = e.currentTarget.files?.[0];
    if (!f) return;
    const d = new Uint8Array(await f.arrayBuffer());
    if (destino === 'icono') { iconoArchivo = d; iconoFuente = 'archivo'; }
    else { bannerArchivo = d; bannerFuente = 'archivo'; }
  }

  async function crear() {
    if (!rom || !titleIdValido || !codigoValido) return;
    creando = true; error = ''; resultado = null;
    await new Promise((r) => setTimeout(r, 30)); // deja que se pinte "Creando…"
    try {
      const t = performance.now();
      const cia = motor.export_gba(rom, JSON.stringify(o));
      const rep = JSON.parse(motor.last_report());
      const nombre = `${nombreArchivo(o.short_name)} (${o.method === 'vc' ? 'VC' : o.method === 'mgba' ? 'mGBA' : 'gpSP'}).cia`;
      descargar(cia, nombre);
      resultado = { nombre, tam: cia.length, ms: Math.round(performance.now() - t), avisos: rep.warnings || [] };
    } catch (e) {
      error = 'No se pudo crear el CIA: ' + (e?.message ?? e);
    } finally {
      creando = false;
    }
  }
</script>

{#if estado.listo && estado.faltan.length}
  <div class="alerta">
    Faltan los recursos de NSUI en este navegador.
    <button onclick={irARecursos}>Cargar la carpeta de recursos</button>
  </div>
{/if}

<label class="drop" class:dragging class:apagado={!listo}
  ondragover={(e) => { e.preventDefault(); dragging = true; }}
  ondragleave={() => (dragging = false)}
  ondrop={(e) => { e.preventDefault(); dragging = false; abrirRom(e.dataTransfer?.files?.[0]); }}>
  <input type="file" accept=".gba,.agb,.bin" hidden onchange={(e) => abrirRom(e.currentTarget.files?.[0])} />
  {#if rom}
    <strong>{romNombre}</strong> · {tam(rom.length)} — haz clic o arrastra otra ROM para cambiarla
  {:else}
    <strong>Arrastra una ROM de GBA aquí</strong> o haz clic para elegirla
  {/if}
</label>

{#if error}<p class="error">{error}</p>{/if}

{#if info}
  <section class="card">
    <h2>{o.short_name || 'Juego'}</h2>
    <p class="muted">
      {info.found_in_db ? `En la base de datos: ${info.db_name}` : 'No está en la base de datos'} ·
      serie {info.serial} · CRC32 {info.crc32}{info.db_year ? ` · ${info.db_year}` : ''}
    </p>

    <h3>Método</h3>
    <div class="metodos">
      <label class:sel={o.method === 'vc'}>
        <input type="radio" bind:group={o.method} value="vc" disabled={mb > 32} />
        <b>Virtual Console</b><span>Recomendado. Funciona en Old y New 3DS. Hasta 32 MB.</span>
      </label>
      <label class:sel={o.method === 'mgba'}>
        <input type="radio" bind:group={o.method} value="mgba" />
        <b>mGBA (RetroArch)</b>
        <span>{mb > 16 ? `⚠ Con ${mb.toFixed(0)} MB no arranca en Old 3DS.` : 'Mejor en New 3DS.'}</span>
      </label>
      <label class:sel={o.method === 'gpsp'}>
        <input type="radio" bind:group={o.method} value="gpsp" />
        <b>gpSP (RetroArch)</b><span>⚠ Experimental: puede reiniciar una Old 3DS. Se actualiza en R5.</span>
      </label>
    </div>

    <div class="rejilla">
      <label>Nombre corto<input bind:value={o.short_name} maxlength="64" /></label>
      <label>Nombre largo <small>(opcional)</small><input bind:value={o.long_name} maxlength="128" placeholder={o.short_name} /></label>
      <label>Editor<input bind:value={o.publisher} maxlength="64" /></label>
      <label>Title ID <small>0004000 0<b>{o.title_id || '·····'}</b> 00</small>
        <input bind:value={o.title_id} maxlength="5" class:mal={!titleIdValido} /></label>
      <label>Código de producto <small>AGB-P-</small>
        <input bind:value={o.product_code} maxlength="10" class:mal={!codigoValido} /></label>
      {#if o.method === 'vc'}
        <label>Tipo de guardado <small>{info.found_in_db ? 'detectado con la base de datos' : 'detectado en la ROM'}</small>
          <select bind:value={o.save_index}>
            {#each info.save_options as op, i}<option value={i}>{op}</option>{/each}
          </select></label>
        <label>Colores de pantalla
          <select bind:value={o.color}>
            <option value="original">Originales</option>
            <option value="dark1">Más oscuros 1</option>
            <option value="dark2">Más oscuros 2</option>
          </select></label>
      {:else}
        <label>Pantalla
          <select bind:value={o.pixel_perfect}>
            <option value={false}>Recomendada (360×240)</option>
            <option value={true}>Píxel perfecto (240×160)</option>
          </select></label>
        <label class="check"><input type="checkbox" bind:checked={o.bilinear} /> Filtro bilineal</label>
        <label class="check"><input type="checkbox" bind:checked={o.autosave} /> Guardado y carga automáticos</label>
        <label class="check"><input type="checkbox" bind:checked={o.rewind} /> Rebobinar (usa más memoria)</label>
      {/if}
    </div>
  </section>

  <section class="card">
    <h3>Ícono y banner</h3>
    {#if buscando}<p class="muted">Buscando portada y pantalla de título en libretro-thumbnails…</p>{/if}
    {#if aviso}<p class="error">{aviso}</p>{/if}
    <div class="arte">
      <div class="col">
        <canvas bind:this={cIcono} width="48" height="48" class="icono" aria-label="Vista previa del ícono"></canvas>
        <label>Imagen del ícono
          <select bind:value={iconoFuente}>
            <option value="portada" disabled={!portada}>Portada {portada ? '' : '(no encontrada)'}</option>
            <option value="archivo" disabled={!iconoArchivo}>Mi imagen</option>
            <option value="ninguna">Ninguna</option>
          </select></label>
        <label class="archivo">Subir imagen…<input type="file" accept="image/*" hidden onchange={(e) => leerImagen(e, 'icono')} /></label>
        <label>Marco
          <select bind:value={o.icon_frame}>
            <option value="nintendo">Nintendo</option>
            <option value="sega" disabled={!motor?.has_asset('icon_48_frame_sega')}>Sega</option>
            <option value="none">Sin marco</option>
          </select></label>
        <label class="check"><input type="checkbox" bind:checked={o.icon_fit_height} /> Ajustar por alto</label>
      </div>
      <div class="col ancha">
        <canvas bind:this={cCara} width="128" height="128" class="cara" aria-label="Vista previa del cartucho"></canvas>
        <canvas bind:this={cPie} width="256" height="64" class="pie" aria-label="Vista previa del pie del banner"></canvas>
        <div class="rejilla">
          <label>Imagen del banner
            <select bind:value={bannerFuente}>
              <option value="titulo" disabled={!titulo}>Pantalla de título {titulo ? '' : '(no encontrada)'}</option>
              <option value="archivo" disabled={!bannerArchivo}>Mi imagen</option>
              <option value="ninguna">Ninguna</option>
            </select></label>
          <label class="archivo">Subir imagen…<input type="file" accept="image/*" hidden onchange={(e) => leerImagen(e, 'banner')} /></label>
          <label>Color del cartucho <input type="color" bind:value={o.frame_color} /></label>
          <label class="check"><input type="checkbox" bind:checked={o.banner_fit_height} /> Ajustar por alto</label>
          {#if o.banner_fit_height}
            <label>Mover horizontal <input type="range" min="-100" max="100" bind:value={o.banner_offset_x} /></label>
          {:else}
            <label>Mover vertical <input type="range" min="-100" max="100" bind:value={o.banner_offset_y} /></label>
          {/if}
          <label>Pie, línea 1 <small>(Enter = salto de línea)</small><textarea rows="2" bind:value={o.footer1} placeholder={o.short_name}></textarea></label>
          <label>Pie, línea 2<input bind:value={o.footer2} /></label>
          <label>Tono del texto <input type="range" min="0" max="128" bind:value={o.footer_brightness} /></label>
        </div>
      </div>
    </div>
  </section>

  <section class="card">
    <details>
      <summary>Opciones avanzadas</summary>
      <div class="rejilla">
        <label>Versión <small>menor.micro</small>
          <span class="fila"><input type="number" min="0" max="63" bind:value={o.version_minor} /> . <input type="number" min="0" max="15" bind:value={o.version_micro} /></span></label>
        <label class="check"><input type="checkbox" bind:checked={o.hide_activity} /> Ocultar del registro de actividad</label>
      </div>
    </details>
  </section>

  <div class="acciones">
    <button class="principal" onclick={crear} disabled={creando || !titleIdValido || !codigoValido || !listo}>
      {creando ? 'Creando…' : 'Crear CIA'}
    </button>
    {#if !titleIdValido}<span class="error">El Title ID son 5 dígitos hexadecimales.</span>{/if}
    {#if !codigoValido}<span class="error">El código de producto: de 1 a 10 letras o números.</span>{/if}
  </div>

  {#if resultado}
    <div class="hecho">
      <b>Listo:</b> {resultado.nombre} · {tam(resultado.tam)} · {resultado.ms} ms. Se descargó en tu carpeta de descargas.
      {#each resultado.avisos as a}<p class="aviso">⚠ {a}</p>{/each}
    </div>
  {/if}
{/if}

<style>
  .alerta { display: flex; gap: 12px; align-items: center; justify-content: space-between; padding: 12px 16px;
            border-radius: 10px; background: color-mix(in srgb, var(--bad) 12%, var(--panel)); margin-bottom: 16px; }
  .apagado { opacity: 0.6; }
  h2 { margin: 0; font-size: 20px; }
  h3 { margin: 20px 0 10px; font-size: 15px; }
  .card h3:first-child { margin-top: 0; }
  .metodos { display: grid; grid-template-columns: repeat(3, 1fr); gap: 10px; }
  .metodos label { display: grid; grid-template-columns: auto 1fr; gap: 2px 8px; padding: 10px 12px; border: 1px solid var(--line);
                   border-radius: 10px; cursor: pointer; font-size: 14px; }
  .metodos label.sel { border-color: var(--accent); }
  .metodos input { grid-row: span 2; margin-top: 3px; }
  .metodos span { color: var(--muted); font-size: 12.5px; }
  .rejilla { display: grid; grid-template-columns: repeat(auto-fill, minmax(220px, 1fr)); gap: 12px 16px; margin-top: 16px; }
  .rejilla label { display: flex; flex-direction: column; gap: 4px; font-size: 13px; color: var(--muted); }
  .rejilla small { font-size: 11.5px; }
  .check { flex-direction: row !important; align-items: center; color: var(--ink) !important; }
  input:not([type]), input[type='number'], select, textarea { font: inherit; font-size: 14px; color: var(--ink); background: var(--bg);
       border: 1px solid var(--line); border-radius: 8px; padding: 7px 9px; }
  input[type='number'] { width: 72px; }
  .fila { display: flex; gap: 6px; align-items: center; }
  .mal { border-color: var(--bad) !important; }
  .arte { display: flex; gap: 24px; flex-wrap: wrap; }
  .col { display: flex; flex-direction: column; gap: 10px; min-width: 160px; }
  .col > label { display: flex; flex-direction: column; gap: 4px; font-size: 13px; color: var(--muted); }
  .ancha { flex: 1; min-width: 300px; }
  canvas { image-rendering: pixelated; border: 1px solid var(--line); border-radius: 6px;
           background: repeating-conic-gradient(#ccc 0 25%, #fff 0 50%) 0 0 / 12px 12px; }
  .icono { width: 96px; height: 96px; }
  .cara { width: 256px; height: 256px; image-rendering: auto; }
  .pie { width: 512px; max-width: 100%; height: auto; aspect-ratio: 4; image-rendering: auto; }
  .archivo { align-self: flex-start; padding: 6px 10px; border: 1px solid var(--line); border-radius: 8px; cursor: pointer; color: var(--ink) !important; }
  .acciones { display: flex; gap: 16px; align-items: center; margin-top: 20px; flex-wrap: wrap; }
  .principal { font-size: 16px; padding: 12px 28px; }
  .hecho { margin-top: 16px; padding: 14px 16px; border-radius: 10px; background: color-mix(in srgb, var(--ok) 12%, var(--panel)); }
  .aviso { margin: 6px 0 0; color: var(--bad); }
  details summary { cursor: pointer; font-weight: 600; }
  @media (max-width: 700px) { .metodos { grid-template-columns: 1fr; } }
</style>
