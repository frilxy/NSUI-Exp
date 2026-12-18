<script>
  import { untrack } from 'svelte';
  import { estado, obtenerMotor, consola, consolas, consolaPorExtension, faltanDe, asegurarRecursos } from '../lib/motor.svelte.js';
  import { buscarMiniatura } from '../lib/miniaturas.js';
  import { tam, sinParentesis, descargar, nombreArchivo } from '../lib/util.js';
  import Opciones from './Opciones.svelte';
  import { guardar, nuevoId, marcar } from '../lib/proyectos.svelte.js';
  import { aplicarExtras, nombreCia } from '../lib/generar.js';
  import { metodoPredeterminado } from '../lib/plataformas.js';

  // `inicial`: {archivo: File, platform?} para un proyecto nuevo, o {meta, datos} para abrir uno guardado.
  let { irARecursos, inicial = null, alGuardar = () => {} } = $props();

  let meta = $state(null); // datos ligeros del proyecto guardado
  let extras = $state({ files: {}, ips: [] });
  let guardado = $state(''); // '', 'guardando', 'guardado', 'error'

  let motor = $state.raw(null);
  let rom = $state(null);
  let romNombre = $state('');
  let info = $state(null);
  let plat = $state(null); // datos de la consola
  let dragging = $state(false);
  let error = $state('');
  let aviso = $state('');
  let creando = $state(false);
  let resultado = $state(null);

  let iconoFuente = $state('portada');
  let bannerFuente = $state('titulo');
  let portada = $state(null);
  let titulo = $state(null);
  let iconoArchivo = $state(null);
  let bannerArchivo = $state(null);
  let buscando = $state(false);
  let version = $state(0);
  let descarga = $state(null); // { hechos, total }

  let o = $state({
    platform: '', method: '', rom_ext: '', title_id: '', product_code: '', short_name: '', long_name: '', publisher: '',
    icon_frame: 'nintendo', icon_fit_height: false,
    banner_style: '', banner_fit_height: false, banner_offset_x: 0, banner_offset_y: 0, frame_color: '', cart_color: '',
    footer1: '', footer2: '', footer_brightness: 32,
    save_index: 0, color: 'original',
    pixel_perfect: false, bilinear: true, rewind: false, autosave: true,
    overscan: false, overscan_h: true, overscan_v: true, overscan_stretch: false,
    hide_activity: false, version_minor: 0, version_micro: 0,
    screen_w: 0, screen_h: 0, mapping: {}, core_options: {},
    dark_filter: false, sound_multisample: 0, border: '', border_color: '#4b1565', power_led: true,
    colorization: 'old', palette_default: [], palette_alternative: [], palette_bg: [], palette_obj0: [], palette_obj1: [],
    snes_volume: 100, clip_up: 8, clip_down: 8, clip_left: 0, clip_right: 0, bottom: '', ghosting: 0,
    use_icon_bin: false, use_banner_bin: false, download_play: false,
    gba_sleep: false, gba_reset: false, gba_combos: [['l', 'r', 'select'], ['select', 'start'], ['l', 'r', 'select', 'start']],
  });

  // Opciones del método (lo que se puede configurar y sus valores de NSUI).
  const mo = $derived(motor && o.platform && o.method ? JSON.parse(motor.constructor.method_options(o.platform, o.method)) : null);
  let metodoAnterior = '';
  $effect(() => {
    const clave = o.platform + '/' + o.method;
    if (!mo || clave === metodoAnterior) return;
    metodoAnterior = clave;
    untrack(() => {
      const pantalla = o.platform === 'gba' ? mo.screens[1] ?? mo.screens[0] : mo.screens[0];
      Object.assign(o, {
        screen_w: pantalla.w, screen_h: pantalla.h,
        mapping: { ...mo.default_mapping },
        core_options: Object.fromEntries(mo.core_options.map((c) => [c.key, c.default ?? c.values[0]])),
        border: '', bottom: '', overscan: false, overscan_h: false, overscan_v: true, overscan_stretch: false,
        palette_default: [...mo.palettes.default], palette_alternative: [...mo.palettes.alternative],
        palette_bg: [...mo.palettes.bg], palette_obj0: [...mo.palettes.obj0], palette_obj1: [...mo.palettes.obj1],
        border_color: mo.gbc_border_color,
      });
    });
  });

  let cIcono = $state(), cCara = $state(), cPie = $state();
  let vista3d = $state(false);
  let anchoCara = $state(128), altoCara = $state(128);

  const titleIdValido = $derived(/^[0-9A-Fa-f]{5}$/.test(o.title_id));
  const codigoValido = $derived(/^[0-9A-Za-z]{1,10}$/.test(o.product_code));
  const mb = $derived(rom ? rom.length / 1048576 : 0);
  const metodo = $derived(plat?.methods.find((m) => m.id === o.method));
  const estilo = $derived(plat?.banner_styles.find((s) => s.id === o.banner_style));
  const faltan = $derived((estado.cambios, plat && estado.listo && o.method ? faltanDe(plat.id, o.method) : []));
  // Al cambiar de método se descargan solo sus recursos.
  $effect(() => {
    const id = o.platform, met = o.method;
    if (!id || !met || !estado.listo) return;
    untrack(async () => {
      try {
        await asegurarRecursos(id, (hechos, total) => (descarga = { hechos, total }), met);
      } catch (e) {
        error = 'No se pudieron descargar los recursos: ' + (e?.message ?? e);
      } finally {
        descarga = null;
      }
    });
  });
  const esVC = $derived(metodo?.kind === 'VirtualConsole');
  const extensiones = $derived(estado.listo ? consolas.flatMap((c) => c.extensions.map((e) => '.' + e)).join(',') : '');

  $effect(() => {
    obtenerMotor().then((m) => (motor = m));
  });

  async function abrirRom(file) {
    if (!file) return;
    error = ''; aviso = ''; resultado = null;
    motor = await obtenerMotor();
    const id = consolaPorExtension(file.name);
    meta = null;
    extras = { files: {}, ips: [] };
    if (motor) aplicarExtras(motor, extras);
    if (!id) {
      error = 'No reconozco la extensión de ese archivo. Consolas: ' + consolas.map((c) => `${c.name} (${c.extensions.join(', ')})`).join(' · ');
      return;
    }
    plat = consola(id);
    try {
      // Bases de datos y lo común primero (el método se baja al elegirlo).
      await asegurarRecursos(id, (hechos, total) => (descarga = { hechos, total }), plat.methods[0].id);
    } catch (e) {
      error = 'No se pudieron descargar los recursos: ' + (e?.message ?? e);
    } finally {
      descarga = null;
    }
    rom = new Uint8Array(await file.arrayBuffer());
    romNombre = file.name;
    info = JSON.parse(motor.rom_info(id, rom));
    const base = file.name.replace(/\.[^.]+$/, '');
    const variantes = (info.db_name || '').split(' ~ ').map(sinParentesis).filter(Boolean);
    const plano = (t) => t.toLowerCase().replace(/[^a-z0-9]/g, '');
    const nombre = variantes.find((v) => plano(base).includes(plano(v))) || variantes[0] || sinParentesis(base);
    const crc = parseInt(info.crc32, 16);
    const valido = (m) => m.ready && !(id === 'gba' && m.id === 'vc' && mb > 32);
    const pref = plat.methods.find((m) => m.id === metodoPredeterminado(id) && valido(m));
    const listo = pref ?? plat.methods.find(valido);
    Object.assign(o, {
      platform: id,
      method: listo?.id ?? plat.methods[0].id,
      rom_ext: (file.name.match(/\.([^.]+)$/)?.[1] || plat.extensions[0]).toLowerCase(),
      short_name: nombre,
      long_name: '',
      publisher: info.db_publisher || '',
      title_id: Math.max(crc & 0xfffff, 0x10000).toString(16).toUpperCase().padStart(5, '0'),
      product_code: info.serial || 'NSUI',
      save_index: info.save_default ?? 0,
      banner_style: plat.banner_styles[0].id,
      frame_color: plat.frame_color,
      cart_color: plat.cart_color,
      footer1: dosLineas(nombre),
      footer2: info.db_year ? `Año: ${info.db_year}` : '',
      pixel_perfect: id !== 'gba',
    });
    portada = titulo = null;
    iconoFuente = 'portada'; bannerFuente = 'titulo';
    buscando = true;
    const nombres = [base, info.db_name, nombre];
    const [p, t] = await Promise.all([
      buscarMiniatura(plat.libretro, 'Named_Boxarts', nombres),
      buscarMiniatura(plat.libretro, 'Named_Titles', nombres),
    ]);
    portada = p?.datos ?? null;
    titulo = t?.datos ?? null;
    buscando = false;
    if (!portada) iconoFuente = 'ninguna';
    if (!titulo) bannerFuente = 'ninguna';
    // Proyecto nuevo: se guarda de inmediato y luego con cada cambio.
    meta = { id: nuevoId(), platform: id };
    await guardarAhora();
  }

  async function abrirProyecto(m, d) {
    error = ''; aviso = ''; resultado = null;
    motor = await obtenerMotor();
    plat = consola(d.o.platform);
    rom = d.rom;
    romNombre = d.romNombre;
    info = d.info;
    portada = d.portada ?? null;
    titulo = d.titulo ?? null;
    iconoArchivo = d.iconoArchivo ?? null;
    bannerArchivo = d.bannerArchivo ?? null;
    iconoFuente = d.iconoFuente ?? 'portada';
    bannerFuente = d.bannerFuente ?? 'titulo';
    extras = d.extras ?? { files: {}, ips: [] };
    aplicarExtras(motor, extras);
    // Que el cambio de método no reinicie las opciones guardadas.
    metodoAnterior = d.o.platform + '/' + d.o.method;
    Object.assign(o, d.o);
    huellaGuardada = huella();
    meta = m;
    guardado = 'guardado';
  }

  // Abrir lo que llega de la biblioteca (una sola vez por proyecto).
  let abierto = null;
  $effect(() => {
    const ini = inicial;
    if (!ini || ini === abierto) return;
    abierto = ini;
    untrack(() => (ini.archivo ? abrirRom(ini.archivo) : abrirProyecto(ini.meta, ini.datos)));
  });

  function datosProyecto() {
    return $state.snapshot({ rom, romNombre, info, o, portada, titulo, iconoArchivo, bannerArchivo, iconoFuente, bannerFuente, extras });
  }

  async function guardarAhora() {
    if (!meta || !rom) return;
    guardado = 'guardando';
    try {
      let icono = meta.icono ?? '';
      try {
        if (cIcono?.width) icono = cIcono.toDataURL('image/png');
      } catch {
        // sin vista previa todavía
      }
      meta = await guardar(
        { ...$state.snapshot(meta), platform: o.platform, nombre: o.short_name || romNombre, metodo: o.method,
          metodoNombre: metodo?.name ?? o.method, romNombre, icono },
        datosProyecto(),
      );
      guardado = 'guardado';
      huellaGuardada = huella();
      alGuardar(meta);
    } catch (e) {
      guardado = 'error';
      error = 'No se pudo guardar el proyecto: ' + (e?.message ?? e);
    }
  }

  // Guardado automático (un momento después del último cambio).
  let esperaGuardar;
  let huellaGuardada = '';
  const huella = () =>
    JSON.stringify(o) + iconoFuente + bannerFuente + (iconoArchivo?.length ?? 0) + (bannerArchivo?.length ?? 0) +
    JSON.stringify(Object.entries(extras.files ?? {}).map(([k, v]) => [k, v.name])) + (extras.ips?.length ?? 0);
  $effect(() => {
    const h = huella();
    if (!untrack(() => meta)) return;
    if (h === huellaGuardada) return;
    clearTimeout(esperaGuardar);
    esperaGuardar = setTimeout(() => untrack(guardarAhora), 900);
    return () => clearTimeout(esperaGuardar);
  });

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

  function pintar(canvas, datos, w, h, offset) {
    if (!canvas) return;
    canvas.width = w; canvas.height = h;
    const px = new Uint8ClampedArray(datos.buffer, datos.byteOffset + offset, w * h * 4);
    canvas.getContext('2d').putImageData(new ImageData(px, w, h), 0, 0);
  }

  let espera;
  $effect(() => {
    const json = JSON.stringify(o);
    const _ = version;
    if (!motor || !info || faltan.length) return;
    clearTimeout(espera);
    espera = setTimeout(() => {
      try {
        pintar(cIcono, motor.preview_icon(json), 48, 48, 0);
        if (meta) {
          const url = cIcono.toDataURL('image/png');
          if (url !== meta.icono) {
            meta.icono = url;
            marcar(meta.id, { icono: url });
          }
        }
        const b = motor.preview_banner(json);
        const dv = new DataView(b.buffer, b.byteOffset, 8);
        const w = dv.getUint32(0, true), h = dv.getUint32(4, true);
        pintar(cPie, b, 256, 64, 8 + w * h * 4);
        // Cartucho en 3D como NSUI; si faltan sus imágenes, la textura plana.
        const t = motor.preview_banner_3d(json);
        if (t.length > 8) {
          const dt = new DataView(t.buffer, t.byteOffset, 8);
          const tw = dt.getUint32(0, true), th = dt.getUint32(4, true);
          anchoCara = tw; altoCara = th; vista3d = true;
          pintar(cCara, t, tw, th, 8);
        } else {
          anchoCara = w; altoCara = h; vista3d = false;
          pintar(cCara, b, w, h, 8);
        }
      } catch (e) {
        aviso = String(e?.message ?? e);
      }
    }, 120);
  });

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
    await new Promise((r) => setTimeout(r, 30));
    try {
      const t = performance.now();
      const cia = motor.export(rom, JSON.stringify(o));
      const rep = JSON.parse(motor.last_report());
      const nombre = nombreCia(o);
      descargar(cia, nombre);
      if (meta) marcar(meta.id, { ciaFecha: Date.now() });
      resultado = { nombre, tam: cia.length, ms: Math.round(performance.now() - t), avisos: rep.warnings || [] };
    } catch (e) {
      error = 'No se pudo crear el CIA: ' + (e?.message ?? e);
    } finally {
      creando = false;
    }
  }
</script>

{#if meta}
  <p class="estado-guardado muted">
    {guardado === 'guardando' ? 'Guardando…' : guardado === 'error' ? '⚠ No se guardó' : 'Proyecto guardado en este navegador ✓'}
  </p>
{/if}

<label class="drop" class:dragging class:chico={rom}
  ondragover={(e) => { e.preventDefault(); dragging = true; }}
  ondragleave={() => (dragging = false)}
  ondrop={(e) => { e.preventDefault(); dragging = false; abrirRom(e.dataTransfer?.files?.[0]); }}>
  <input type="file" accept={extensiones} hidden onchange={(e) => abrirRom(e.currentTarget.files?.[0])} />
  {#if rom}
    <strong>{romNombre}</strong> · {plat?.name} · {tam(rom.length)} — haz clic o arrastra otra ROM para crear otro proyecto
  {:else}
    <strong>Arrastra una ROM aquí</strong> o haz clic para elegirla<br />
    <span class="muted">{consolas.map((c) => c.name).join(', ')}</span>
  {/if}
</label>

{#if error}<p class="error">{error}</p>{/if}

{#if descarga}
  <div class="bajando">
    Descargando los recursos de {plat?.name} (solo la primera vez): {tam(descarga.hechos)} de {tam(descarga.total)}
    <progress max={descarga.total} value={descarga.hechos}></progress>
  </div>
{/if}

{#if plat && faltan.length && !descarga}
  <div class="alerta">
    Faltan {faltan.length} recursos de {plat.name} en este navegador.
    <button onclick={irARecursos}>Cargar la carpeta de recursos</button>
  </div>
{/if}

{#if info && plat && !faltan.length}
  <section class="card">
    <h2>{o.short_name || 'Juego'}</h2>
    <p class="muted">
      {plat.name} · {info.found_in_db ? `en la base de datos: ${info.db_name}` : 'no está en la base de datos'} ·
      CRC32 {info.crc32}{info.db_year ? ` · ${info.db_year}` : ''}
    </p>

    <h3>Método</h3>
    <div class="metodos">
      {#each plat.methods as m (m.id)}
        <label class:sel={o.method === m.id} class:apagado={!m.ready}>
          <input type="radio" bind:group={o.method} value={m.id} disabled={!m.ready || (plat.id === 'gba' && m.id === 'vc' && mb > 32)} />
          <b>{m.name}</b>
          <span>{m.note || ' '}</span>
        </label>
      {/each}
    </div>

    <div class="rejilla">
      <label>Nombre corto<input bind:value={o.short_name} maxlength="64" /></label>
      <label>Nombre largo <small>(opcional)</small><input bind:value={o.long_name} maxlength="128" placeholder={o.short_name} /></label>
      <label>Editor<input bind:value={o.publisher} maxlength="64" /></label>
      <label>Title ID <small>0004000 0<b>{o.title_id || '·····'}</b> 00</small>
        <input bind:value={o.title_id} maxlength="5" class:mal={!titleIdValido} /></label>
      <label>Código de producto <small>{plat.product_prefix}</small>
        <input bind:value={o.product_code} maxlength="10" class:mal={!codigoValido} /></label>
      {#if plat.id === 'gba' && esVC}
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
      {/if}
    </div>
  </section>

  <Opciones bind:o bind:extras {plat} {motor} {mo} />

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
        <canvas bind:this={cCara} class="cara" class:plana={!vista3d && anchoCara > altoCara} class:v3d={vista3d} style={vista3d ? `width:${anchoCara * 2}px` : ''} aria-label="Vista previa del banner"></canvas>
        <canvas bind:this={cPie} class="pie" aria-label="Vista previa del pie del banner"></canvas>
        <div class="rejilla">
          <label>Estilo del banner
            <select bind:value={o.banner_style}>
              {#each plat.banner_styles as s (s.id)}<option value={s.id}>{s.name}</option>{/each}
            </select></label>
          <label>Imagen del banner
            <select bind:value={bannerFuente}>
              <option value="titulo" disabled={!titulo}>Pantalla de título {titulo ? '' : '(no encontrada)'}</option>
              <option value="archivo" disabled={!bannerArchivo}>Mi imagen</option>
              <option value="ninguna">Ninguna</option>
            </select></label>
          <label class="archivo">Subir imagen…<input type="file" accept="image/*" hidden onchange={(e) => leerImagen(e, 'banner')} /></label>
          {#if estilo?.frame_color}<label>Color del marco <input type="color" bind:value={o.frame_color} /></label>{/if}
          {#if estilo?.cart_color}<label>Color del cartucho <input type="color" bind:value={o.cart_color} /></label>{/if}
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
    <button class="principal" onclick={crear} disabled={creando || !titleIdValido || !codigoValido || !metodo?.ready}>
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
  .estado-guardado { margin: 0 0 8px; font-size: 12.5px; }
  .drop.chico { padding: 12px 16px; }
  .bajando { margin-top: 16px; padding: 12px 16px; border-radius: 10px; background: var(--panel); border: 1px solid var(--line); }
  .bajando progress { display: block; width: 100%; margin-top: 8px; }
  .alerta { display: flex; gap: 12px; align-items: center; justify-content: space-between; padding: 12px 16px; margin-top: 16px;
            border-radius: 10px; background: color-mix(in srgb, var(--bad) 12%, var(--panel)); }
  h2 { margin: 0; font-size: 20px; }
  h3 { margin: 20px 0 10px; font-size: 15px; }
  .card h3:first-child { margin-top: 0; }
  .metodos { display: grid; grid-template-columns: repeat(auto-fill, minmax(220px, 1fr)); gap: 10px; }
  .metodos label { display: grid; grid-template-columns: auto 1fr; gap: 2px 8px; padding: 10px 12px; border: 1px solid var(--line);
                   border-radius: 10px; cursor: pointer; font-size: 14px; }
  .metodos label.sel { border-color: var(--accent); }
  .metodos label.apagado { opacity: 0.55; cursor: default; }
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
  .cara.plana { width: 512px; max-width: 100%; height: auto; }
  .cara.v3d { height: auto; max-width: 100%; border: none; background: none; }
  .pie { width: 512px; max-width: 100%; height: auto; aspect-ratio: 4; image-rendering: auto; }
  .archivo { align-self: flex-start; padding: 6px 10px; border: 1px solid var(--line); border-radius: 8px; cursor: pointer; color: var(--ink) !important; }
  .acciones { display: flex; gap: 16px; align-items: center; margin-top: 20px; flex-wrap: wrap; }
  .principal { font-size: 16px; padding: 12px 28px; }
  .hecho { margin-top: 16px; padding: 14px 16px; border-radius: 10px; background: color-mix(in srgb, var(--ok) 12%, var(--panel)); }
  .aviso { margin: 6px 0 0; color: var(--bad); }
  details summary { cursor: pointer; font-weight: 600; }
</style>
