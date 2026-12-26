<script>
  import { untrack } from 'svelte';
  import { estado, obtenerMotor, consola, consolas, consolaPorExtension, faltanDe, asegurarRecursos } from '../lib/motor.svelte.js';
  import { buscarMiniatura } from '../lib/miniaturas.js';
  import { tam, sinParentesis, descargar, nombreArchivo } from '../lib/util.js';
  import Opciones from './Opciones.svelte';
  import { guardar, nuevoId, marcar } from '../lib/proyectos.svelte.js';
  import { aplicarExtras, nombreCia } from '../lib/generar.js';
  import { metodoPredeterminado } from '../lib/plataformas.js';
  import { ES_ESCRITORIO } from '../lib/escritorio.js';
  import { instalar } from '../lib/acciones.svelte.js';
  import { t, trMensaje } from '../lib/i18n.svelte.js';
  import { aplicarFuenteBanner, textoPie, usarFuenteBanner } from '../lib/fuente-banner.js';

  // `inicial`: {archivo: File, platform?} para un proyecto nuevo, o {meta, datos} para abrir uno guardado.
  let { irARecursos, inicial = null, alGuardar = () => {}, volver = null, nombreConsola = '' } = $props();
  let pestana = $state('juego');
  // Solo las pestañas que tienen opciones para este método.
  const pestanas = $derived.by(() => {
    const f = mo?.features ?? {};
    const hay = (...k) => k.some((x) => f[x]);
    const pantalla = hay('screen', 'bilinear', 'autosave', 'rewind', 'dark_filter', 'download_play', 'power_led', 'multisample', 'snes_volume',
      'gba_vc', 'overscan', 'clips', 'gba_sleep', 'palettes', 'border') || (f.bottom && mo?.bottoms?.length);
    return [['juego', t('Juego')], ...(pantalla ? [['pantalla', t('Pantalla')]] : []), ['avanzado', t('Avanzado')]];
  });
  $effect(() => {
    if (!pestanas.some(([id]) => id === pestana)) pestana = 'juego';
  });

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
      const pantalla = ['gba', 'gb', 'gbc'].includes(o.platform) ? mo.screens[1] ?? mo.screens[0] : mo.screens[0];
      Object.assign(o, {
        screen_w: pantalla.w, screen_h: pantalla.h,
        mapping: { ...mo.default_mapping },
        core_options: Object.fromEntries(mo.core_options.map((c) => [c.key, c.default ?? c.values[0]])),
        border: mo.default_border, bottom: '', overscan: false, overscan_h: false, overscan_v: true, overscan_stretch: false,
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
        error = t('No se pudieron descargar los recursos: {error}', { error: trMensaje(e?.message ?? e) });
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
      error = t('No reconozco la extensión de ese archivo. Consolas: {lista}', {
        lista: consolas.map((c) => `${t(c.name)} (${c.extensions.join(', ')})`).join(' · '),
      });
      return;
    }
    plat = consola(id);
    try {
      // Bases de datos y lo común primero (el método se baja al elegirlo).
      await asegurarRecursos(id, (hechos, total) => (descarga = { hechos, total }), plat.methods[0].id);
    } catch (e) {
      error = t('No se pudieron descargar los recursos: {error}', { error: trMensaje(e?.message ?? e) });
    } finally {
      descarga = null;
    }
    rom = new Uint8Array(await file.arrayBuffer());
    romNombre = file.name;
    info = JSON.parse(motor.rom_info(id, rom));
    if (!info.found_in_db) {
      // PS1 y otras de disco: no hay CRC conocido; se adivina por el nombre del archivo.
      const adivinado = motor.guess_name(id, file.name);
      if (adivinado) info = { ...info, found_in_db: true, db_name: adivinado };
    }
    // Año y editor de libretro-database cuando la base de NSUI no los trae (y el nombre, si faltaba).
    // Arcade: se busca por el nombre del romset (mslug3.zip); las demás por CRC o nombre oficial.
    const extra = JSON.parse(motor.release_info(id, info.crc32, id === 'arcade' ? file.name : info.db_name || ''));
    info = {
      ...info,
      db_year: info.db_year || extra.year || '',
      db_publisher: info.db_publisher || extra.publisher || '',
      ...(!info.found_in_db && extra.name ? { found_in_db: true, db_name: extra.name } : {}),
    };
    const base = file.name.replace(/\.[^.]+$/, '');
    // Se quitan los paréntesis antes de separar variantes: algunos nombres de arcade traen
    // «(NGM-2500 ~ NGH-2500)» y un split previo los partiría por la mitad.
    const variantes = sinParentesis(info.db_name || '')
      .split(' ~ ')
      .map((v) => v.trim())
      .filter(Boolean);
    const plano = (texto) => texto.toLowerCase().replace(/[^a-z0-9]/g, '');
    const nombre = variantes.find((v) => plano(base).includes(plano(v))) || variantes[0] || sinParentesis(base);
    const crc = parseInt(info.crc32, 16);
    const valido = (m) => m.ready && !(id === 'gba' && m.id === 'vc' && mb > 32);
    const pref = plat.methods.find((m) => m.id === metodoPredeterminado(id) && valido(m));
    const sugerido = plat.methods.find((m) => m.id === extra.method && valido(m));
    const listo = sugerido ?? pref ?? plat.methods.find(valido);
    Object.assign(o, {
      platform: id,
      menu_zh: false,
      method: listo?.id ?? plat.methods[0].id,
      rom_ext: (file.name.match(/\.([^.]+)$/)?.[1] || plat.extensions[0]).toLowerCase(),
      rom_name: file.name,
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
      footer2: info.db_year ? t('Año: {anio}', { anio: info.db_year }) : '',
      pixel_perfect: id !== 'gba',
    });
    portada = titulo = null;
    iconoFuente = 'portada'; bannerFuente = 'titulo';
    buscando = !!plat.libretro;
    const nombres = [base, info.db_name, nombre];
    const [imagenPortada, imagenTitulo] = plat.libretro
      ? await Promise.all([
          buscarMiniatura(plat.libretro, 'Named_Boxarts', nombres),
          buscarMiniatura(plat.libretro, 'Named_Titles', nombres),
        ])
      : [null, null];
    portada = imagenPortada?.datos ?? null;
    titulo = imagenTitulo?.datos ?? null;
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
      error = t('No se pudo guardar el proyecto: {error}', { error: trMensaje(e?.message ?? e) });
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
      aviso = t('No se pudo leer la imagen: {error}', { error: trMensaje(e?.message ?? e) });
    }
    untrack(() => version++);
  });

  // El pie del banner usa una fuente con glifos chinos cuando el texto lo necesita.
  let solicitudFuente = 0;
  $effect(() => {
    const texto = textoPie(o);
    if (!motor) return;
    const id = ++solicitudFuente;
    untrack(async () => {
      try {
        await usarFuenteBanner(motor, texto);
        // La fuente pudo cambiarla una llamada anterior de la cola; al terminar la última
        // hay que repintar igualmente para no dejar la vista previa con la fuente vieja.
        if (id === solicitudFuente) version++;
      } catch (e) {
        if (id === solicitudFuente) {
          aviso = t('No se pudo cargar la fuente del banner: {error}', { error: trMensaje(e?.message ?? e) });
        }
      }
    });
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
        const tex = motor.preview_banner_3d(json);
        if (tex.length > 8) {
          const dt = new DataView(tex.buffer, tex.byteOffset, 8);
          const tw = dt.getUint32(0, true), th = dt.getUint32(4, true);
          anchoCara = tw; altoCara = th; vista3d = true;
          pintar(cCara, tex, tw, th, 8);
        } else {
          anchoCara = w; altoCara = h; vista3d = false;
          pintar(cCara, b, w, h, 8);
        }
      } catch (e) {
        aviso = trMensaje(e?.message ?? e);
      }
    }, 120);
  });

  function dosLineas(texto) {
    if (texto.length <= 20 || !texto.includes(' ')) return texto;
    let mejor = -1;
    for (let i = texto.indexOf(' '); i !== -1; i = texto.indexOf(' ', i + 1))
      if (mejor < 0 || Math.abs(i - texto.length / 2) < Math.abs(mejor - texto.length / 2)) mejor = i;
    return texto.slice(0, mejor) + '\n' + texto.slice(mejor + 1);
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
      await aplicarFuenteBanner(motor, o);
      const inicio = performance.now();
      const cia = motor.export(rom, JSON.stringify(o));
      const rep = JSON.parse(motor.last_report());
      const nombre = nombreCia(o);
      descargar(cia, nombre);
      if (meta) marcar(meta.id, { ciaFecha: Date.now() });
      resultado = { nombre, tam: cia.length, ms: Math.round(performance.now() - inicio), avisos: (rep.warnings || []).map(trMensaje) };
    } catch (e) {
      error = t('No se pudo crear el CIA: {error}', { error: trMensaje(e?.message ?? e) });
    } finally {
      creando = false;
    }
  }
</script>

<div class="ed" role="region" aria-label={t('Editor del proyecto')}
  ondragover={(e) => { e.preventDefault(); dragging = true; }}
  ondragleave={(e) => { if (e.currentTarget === e.target) dragging = false; }}
  ondrop={(e) => { e.preventDefault(); dragging = false; abrirRom(e.dataTransfer?.files?.[0]); }}
  class:dragging>
  <header class="ed-barra">
    {#if volver}<button class="regresar" onclick={volver} title={t('Volver a la lista de proyectos')}>← {nombreConsola}</button>{/if}
    <div class="titulo">
      <b>{o.short_name || romNombre || t('Proyecto nuevo')}</b>
      <small>
        {#if rom}{romNombre} · {tam(rom.length)}{#if info} · CRC32 {info.crc32}{info.found_in_db ? ` · ${info.db_name}` : ''}{/if}{/if}
        {#if meta} · <span class:error={guardado === 'error'}>{guardado === 'guardando' ? t('Guardando…') : guardado === 'error' ? t('No se guardó') : t('Guardado ✓')}</span>{/if}
      </small>
    </div>
    {#if plat && info}
      <label class="metodo">{t('Método')}
        <select bind:value={o.method}>
          {#each plat.methods as m (m.id)}
            <option value={m.id} disabled={!m.ready || (plat.id === 'gba' && m.id === 'vc' && mb > 32)}>{t(m.name)}</option>
          {/each}
        </select>
      </label>
      <button class="principal" onclick={crear} disabled={creando || !titleIdValido || !codigoValido || !metodo?.ready || faltan.length > 0}>
        {creando ? t('Creando…') : t('Generar CIA')}
      </button>
      {#if ES_ESCRITORIO && meta}
        <button onclick={() => (instalar.ids = [meta.id])} disabled={creando || !titleIdValido || !codigoValido || faltan.length > 0}
          title={t('Manda este juego a FBI por Wi-Fi')}>{t('Instalar en 3DS')}</button>
      {/if}
    {/if}
  </header>

  {#if error}<p class="aviso-barra error">{error}</p>{/if}
  {#if descarga}
    <div class="aviso-barra">
      {t('Descargando los recursos de {nombre}: {hechos} de {total}', { nombre: t(plat?.name), hechos: tam(descarga.hechos), total: tam(descarga.total) })}
      <progress max={descarga.total} value={descarga.hechos}></progress>
    </div>
  {:else if plat && faltan.length}
    <div class="aviso-barra error">
      {t('Faltan {n} recursos de {nombre}.', { n: faltan.length, nombre: t(plat.name) })} <button onclick={irARecursos}>{t('Ir a Recursos')}</button>
    </div>
  {/if}
  {#if resultado}
    <div class="aviso-barra ok">
      <b>{t('Listo:')}</b> {resultado.nombre} · {tam(resultado.tam)} · {resultado.ms} ms.
      {#each resultado.avisos as a}<span class="aviso">⚠ {a}</span>{/each}
    </div>
  {/if}

  {#if info && plat}
    <div class="ed-cuerpo">
      <aside class="ed-vista">
        <div class="titulo-seccion">{t('Vista previa')}</div>
        <div class="previas">
          <canvas bind:this={cIcono} width="48" height="48" class="icono" aria-label={t('Vista previa del ícono')}></canvas>
          <canvas bind:this={cCara} class="cara" class:plana={!vista3d && anchoCara > altoCara} class:v3d={vista3d} aria-label={t('Vista previa del banner')}></canvas>
        </div>
        <canvas bind:this={cPie} class="pie" aria-label={t('Vista previa del pie del banner')}></canvas>
        {#if buscando}<p class="muted chico">{t('Buscando portada y pantalla de título…')}</p>{/if}
        {#if aviso}<p class="error chico">{aviso}</p>{/if}
        {#if metodo?.note}<p class="nota"><b>{t(metodo.name)}:</b> {t(metodo.note)}</p>{/if}
        <p class="muted chico">{t(plat.name)} · {info.found_in_db ? (info.db_year ? t('en la base de datos, {anio}', { anio: info.db_year }) : t('en la base de datos')) : t('no está en la base de datos')}</p>
      </aside>

      <section class="ed-opciones">
        <nav class="pestanas" role="tablist">
          {#each pestanas as [id, nombre]}
            <button role="tab" aria-selected={pestana === id} class:activa={pestana === id} onclick={() => (pestana = id)}>{nombre}</button>
          {/each}
        </nav>
        <div class="contenido">
          {#if pestana === 'juego'}
            <div class="rejilla">
              <label>{t('Nombre corto')}<input bind:value={o.short_name} maxlength="64" /></label>
              <label>{t('Nombre largo')} <small>{t('(opcional)')}</small><input bind:value={o.long_name} maxlength="128" placeholder={o.short_name} /></label>
              <label>{t('Editor')}<input bind:value={o.publisher} maxlength="64" /></label>
              <label>Title ID <small>0004000 0<b>{o.title_id || '·····'}</b> 00</small>
                <input bind:value={o.title_id} maxlength="5" class:mal={!titleIdValido} /></label>
              <label>{t('Código de producto')} <small>{plat.product_prefix}</small>
                <input bind:value={o.product_code} maxlength="10" class:mal={!codigoValido} /></label>
              {#if esVC && ['gb', 'gbc', 'nes', 'fds', 'snes'].includes(plat.id)}
                <label class="check"><input type="checkbox" bind:checked={o.menu_zh} /> {t('Menú inferior en chino simplificado')}</label>
              {/if}
              {#if plat.id === 'gba' && esVC}
                <label>{t('Tipo de guardado')} <small>{info.found_in_db ? t('según la base de datos') : t('detectado en la ROM')}</small>
                  <select bind:value={o.save_index}>
                    {#each info.save_options as op, i}<option value={i}>{t(op)}</option>{/each}
                  </select></label>
                <label>{t('Colores de pantalla')}
                  <select bind:value={o.color}>
                    <option value="original">{t('Originales')}</option>
                    <option value="dark1">{t('Más oscuros 1')}</option>
                    <option value="dark2">{t('Más oscuros 2')}</option>
                  </select></label>
              {/if}
            </div>
            {#if !titleIdValido}<p class="error chico">{t('El Title ID son 5 dígitos hexadecimales.')}</p>{/if}
            {#if !codigoValido}<p class="error chico">{t('El código de producto: de 1 a 10 letras o números.')}</p>{/if}
            <h4 class="sub">{t('Ícono y banner')}</h4>
            <div class="rejilla">
              <label>{t('Imagen del ícono')}
                <select bind:value={iconoFuente}>
                  <option value="portada" disabled={!portada}>{portada ? t('Portada') : t('Portada (no encontrada)')}</option>
                  <option value="archivo" disabled={!iconoArchivo}>{t('Mi imagen')}</option>
                  <option value="ninguna">{t('Ninguna')}</option>
                </select></label>
              <label>{t('Marco del ícono')}
                <select bind:value={o.icon_frame}>
                  <option value="nintendo">Nintendo</option>
                  <option value="sega" disabled={!motor?.has_asset('icon_48_frame_sega')}>Sega</option>
                  <option value="none">{t('Sin marco')}</option>
                </select></label>
              <label class="archivo">{t('Subir imagen del ícono…')}<input type="file" accept="image/*" hidden onchange={(e) => leerImagen(e, 'icono')} /></label>
              <label class="check"><input type="checkbox" bind:checked={o.icon_fit_height} /> {t('Ícono: ajustar por alto')}</label>
              <label>{t('Estilo del banner')}
                <select bind:value={o.banner_style}>
                  {#each plat.banner_styles as st (st.id)}<option value={st.id}>{t(st.name)}</option>{/each}
                </select></label>
              <label>{t('Imagen del banner')}
                <select bind:value={bannerFuente}>
                  <option value="titulo" disabled={!titulo}>{titulo ? t('Pantalla de título') : t('Pantalla de título (no encontrada)')}</option>
                  <option value="archivo" disabled={!bannerArchivo}>{t('Mi imagen')}</option>
                  <option value="ninguna">{t('Ninguna')}</option>
                </select></label>
              <label class="archivo">{t('Subir imagen del banner…')}<input type="file" accept="image/*" hidden onchange={(e) => leerImagen(e, 'banner')} /></label>
              <label class="check"><input type="checkbox" bind:checked={o.banner_fit_height} /> {t('Banner: ajustar por alto')}</label>
              {#if estilo?.frame_color}<label>{t('Color del marco')} <input type="color" bind:value={o.frame_color} /></label>{/if}
              {#if estilo?.cart_color}<label>{t('Color del cartucho')} <input type="color" bind:value={o.cart_color} /></label>{/if}
              {#if o.banner_fit_height}
                <label>{t('Mover horizontal')} <input type="range" min="-100" max="100" bind:value={o.banner_offset_x} /></label>
              {:else}
                <label>{t('Mover vertical')} <input type="range" min="-100" max="100" bind:value={o.banner_offset_y} /></label>
              {/if}
              <label>{t('Pie, línea 1')} <small>{t('(Enter = salto)')}</small><textarea rows="2" bind:value={o.footer1} placeholder={o.short_name}></textarea></label>
              <label>{t('Pie, línea 2')}<input bind:value={o.footer2} /></label>
              <label>{t('Tono del texto del pie')} <input type="range" min="0" max="128" bind:value={o.footer_brightness} /></label>
            </div>
          {:else if pestana === 'pantalla'}
            <Opciones bind:o bind:extras {plat} {motor} {mo} seccion="pantalla" imagenJuego={bannerFuente === 'archivo' ? bannerArchivo : titulo} />
          {:else}
            <Opciones bind:o bind:extras {plat} {motor} {mo} seccion="avanzado" />
            <h4 class="sub">{t('Título en la 3DS')}</h4>
            <div class="rejilla">
              <label>{t('Versión')} <small>{t('menor.micro')}</small>
                <span class="fila"><input type="number" min="0" max="63" bind:value={o.version_minor} /> . <input type="number" min="0" max="15" bind:value={o.version_micro} /></span></label>
              <label class="check"><input type="checkbox" bind:checked={o.hide_activity} /> {t('Ocultar del registro de actividad')}</label>
            </div>
          {/if}
        </div>
      </section>
    </div>
  {:else if !error}
    <p class="muted centro">{t('Abriendo la ROM…')}</p>
  {/if}
</div>

<style>
  .ed { height: 100%; display: flex; flex-direction: column; font-size: 13px; }
  .ed.dragging { outline: 2px dashed var(--accent); outline-offset: -6px; }
  .ed-barra { display: flex; align-items: center; gap: 14px; padding: 10px 16px; background: var(--cabecera); border-bottom: 1px solid #2B2B2F; }
  .regresar { font-size: 12px; padding: 5px 10px; white-space: nowrap; }
  .titulo { flex: 1; min-width: 0; display: flex; flex-direction: column; }
  .titulo b { font-size: 17px; white-space: nowrap; overflow: hidden; text-overflow: ellipsis; }
  .titulo small { color: var(--muted); font-size: 11.5px; white-space: nowrap; overflow: hidden; text-overflow: ellipsis; }
  .metodo { display: flex; align-items: center; gap: 8px; color: var(--muted); font-size: 12px; }
  .metodo select { max-width: 260px; }
  .ed-barra .principal { padding: 7px 18px; font-size: 13px; }
  .aviso-barra { display: flex; align-items: center; gap: 12px; flex-wrap: wrap; padding: 7px 16px; font-size: 12.5px; background: var(--panel2);
                 border-bottom: 1px solid var(--line); }
  .aviso-barra progress { flex: 1; min-width: 120px; }
  .aviso-barra .aviso { color: var(--bad); }
  .ed-cuerpo { flex: 1; min-height: 0; display: grid; grid-template-columns: 340px 1fr; }
  .ed-vista { overflow: auto; padding: 14px 16px; border-right: 1px solid var(--line); background: #141416; display: flex; flex-direction: column; gap: 10px; }
  .titulo-seccion { font-size: 10px; font-weight: 700; letter-spacing: 1px; color: var(--muted); text-transform: uppercase; }
  .previas { display: flex; gap: 12px; align-items: flex-start; }
  canvas { image-rendering: pixelated; border: 1px solid var(--line); border-radius: 6px;
           background: repeating-conic-gradient(#ccc 0 25%, #fff 0 50%) 0 0 / 12px 12px; }
  .icono { width: 72px; height: 72px; flex: none; }
  .cara { width: 220px; height: 220px; image-rendering: auto; }
  .cara.plana { width: 220px; height: auto; }
  .cara.v3d { width: 220px; height: auto; border: none; background: none; }
  .pie { width: 100%; height: auto; aspect-ratio: 4; image-rendering: auto; }
  .nota { margin: 0; padding: 8px 10px; border-radius: 6px; background: var(--panel); border: 1px solid var(--line); font-size: 12px; color: var(--suave); }
  .chico { margin: 0; font-size: 12px; }
  .ed-opciones { min-width: 0; display: flex; flex-direction: column; }
  .pestanas { display: flex; gap: 2px; padding: 8px 16px 0; border-bottom: 1px solid var(--line); background: var(--bg); }
  .pestanas button { border: 1px solid transparent; border-bottom: none; border-radius: 6px 6px 0 0; background: none; color: var(--muted);
                     font-size: 12.5px; padding: 7px 14px; margin-bottom: -1px; }
  .pestanas button.activa { background: var(--panel); border-color: var(--line); color: var(--ink); font-weight: 700; }
  .contenido { flex: 1; overflow: auto; padding: 14px 16px 20px; background: var(--panel); }
  .contenido :global(.card) { margin-top: 0; margin-bottom: 12px; padding: 14px; border-radius: 8px; background: var(--panel2); }
  .contenido :global(h3) { font-size: 13px; margin: 0 0 8px; }
  .contenido :global(input:not([type])), .contenido :global(input[type='number']), .contenido :global(select), .contenido :global(textarea),
  .metodo select { font: inherit; font-size: 12.5px; color: var(--ink); background: var(--bg); border: 1px solid var(--line); border-radius: 5px; padding: 4px 7px; }
  .rejilla { display: grid; grid-template-columns: repeat(auto-fill, minmax(210px, 1fr)); gap: 10px 14px; }
  .rejilla label { display: flex; flex-direction: column; gap: 3px; font-size: 12px; color: var(--muted); }
  .rejilla small { font-size: 11px; }
  .check { flex-direction: row !important; align-items: center; gap: 6px !important; color: var(--ink) !important; }
  input[type='number'] { width: 64px; }
  .fila { display: flex; gap: 6px; align-items: center; }
  .mal { border-color: var(--bad) !important; }
  .archivo { align-self: end; padding: 5px 10px !important; border: 1px solid var(--line); border-radius: 5px; cursor: pointer; color: var(--ink) !important;
             background: var(--boton); flex-direction: row !important; justify-content: center; }
  .centro { text-align: center; padding: 40px; }
  .sub { margin: 18px 0 8px; font-size: 12.5px; color: var(--suave); border-top: 1px solid var(--line); padding-top: 14px; }
</style>
