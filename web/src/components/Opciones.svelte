<script>
  import { t, trMensaje, traducirFuncion } from '../lib/i18n.svelte.js';

  // Opciones del método elegido: las mismas que el «Editor de opciones de contenido»
  // y el «Reasignador de botones» de NSUI, más los archivos extra (parches, BIOS...).
  // `extras` = archivos del usuario guardados en el proyecto: {files: {tipo: {name, data}}, ips: [{name, data}]}.
  // `seccion`: 'pantalla' | 'avanzado' (pestañas del editor); sin ella se muestra todo.
  // `imagenJuego`: la pantalla de título (PNG/JPG) para la vista previa de la pantalla de arriba.
  let { o = $bindable(), plat, motor, mo, extras = $bindable(), seccion = '', imagenJuego = null } = $props();
  const ver = (x) => !seccion || seccion === x;

  let mensaje = $state('');
  let version = $state(0);
  const ips = $derived(extras?.ips?.length ?? 0);
  const archivos = $derived(Object.fromEntries(Object.entries(extras?.files ?? {}).map(([k, v]) => [k, v.name])));

  const f = $derived(mo?.features ?? {});

  function cargar(tipo) {
    return async (e) => {
      const file = e.currentTarget.files?.[0];
      e.currentTarget.value = '';
      if (!file) return;
      mensaje = '';
      try {
        const d = new Uint8Array(await file.arrayBuffer());
        if (tipo === 'ips') {
          motor.add_ips(d);
          extras = { ...extras, ips: [...(extras?.ips ?? []), { name: file.name, data: d }] };
        } else {
          motor.set_file(tipo, d);
          extras = { ...extras, files: { ...(extras?.files ?? {}), [tipo]: { name: file.name, data: d } } };
          if (tipo === 'border') o.border = 'custom';
          if (tipo === 'bottom') o.bottom = 'custom';
          if (tipo === 'icon_bin') o.use_icon_bin = true;
          if (tipo === 'banner_bin') o.use_banner_bin = true;
        }
        version++;
      } catch (err) {
        mensaje = trMensaje(err?.message ?? err);
      }
    };
  }

  function quitar(tipo) {
    if (tipo === 'ips') {
      motor.clear_ips();
      extras = { ...extras, ips: [] };
    } else {
      motor.set_file(tipo, new Uint8Array());
      const { [tipo]: _, ...resto } = extras?.files ?? {};
      extras = { ...extras, files: resto };
      if (tipo === 'border' && o.border === 'custom') o.border = '';
      if (tipo === 'bottom' && o.bottom === 'custom') o.bottom = '';
      if (tipo === 'icon_bin') o.use_icon_bin = false;
      if (tipo === 'banner_bin') o.use_banner_bin = false;
    }
    version++;
  }

  // Vista previa de la pantalla de arriba: el juego al tamaño elegido + el borde encima (como el NSUI original).
  let cPantalla = $state();
  let bitmapJuego = $state(null);
  $effect(() => {
    const img = imagenJuego;
    bitmapJuego = null;
    if (!img?.length) return;
    createImageBitmap(new Blob([img])).then((b) => (bitmapJuego = b)).catch(() => {});
  });
  $effect(() => {
    const json = JSON.stringify(o);
    const _ = version;
    const juego = bitmapJuego;
    if (!cPantalla || !motor) return;
    const ctx = cPantalla.getContext('2d');
    ctx.fillStyle = '#000';
    ctx.fillRect(0, 0, 400, 240);
    const w = Math.min(400, o.screen_w || 400), h = Math.min(240, o.screen_h || 240);
    const x = Math.round((400 - w) / 2), y = Math.round((240 - h) / 2);
    if (juego) {
      ctx.imageSmoothingEnabled = !!o.bilinear;
      ctx.drawImage(juego, x, y, w, h);
    } else {
      const g = ctx.createLinearGradient(x, y, x + w, y + h);
      g.addColorStop(0, '#3b3b48');
      g.addColorStop(1, '#1d1d26');
      ctx.fillStyle = g;
      ctx.fillRect(x, y, w, h);
      ctx.fillStyle = '#9a9aa8';
      ctx.font = '12px Inter, sans-serif';
      ctx.textAlign = 'center';
      ctx.fillText(t('Juego {w}×{h}', { w, h }), 200, 124);
    }
    if (f.border) {
      try {
        const px = motor.preview_border(json);
        if (px.length === 400 * 240 * 4) {
          const tmp = new OffscreenCanvas(400, 240);
          tmp.getContext('2d').putImageData(new ImageData(new Uint8ClampedArray(px.buffer, px.byteOffset, px.length), 400, 240), 0, 0);
          ctx.drawImage(tmp, 0, 0);
        }
      } catch {
        // el recurso del borde todavía no está
      }
    }
  });

  const idiomas = { en: 'Inglés', de: 'Alemán', es: 'Español', fr: 'Francés', it: 'Italiano', ja: 'Japonés', nl: 'Neerlandés', pt: 'Portugués', ru: 'Ruso' };
  const pantalla = $derived(`${o.screen_w}x${o.screen_h}`);
  function elegirPantalla(v) {
    const [w, h] = v.split('x').map(Number);
    o.screen_w = w;
    o.screen_h = h;
  }
  const etiquetasPaleta = ['Fondo de pantalla', 'Color 0 (claro)', 'Color 1', 'Color 2', 'Color 3 (oscuro)'];
</script>

{#if mo}
  <section class="card">
    {#if mensaje}<p class="error">{mensaje}</p>{/if}
  {#if ver('pantalla')}
    {#if f.screen || f.border}
      <div class="vista-pantalla">
        <canvas bind:this={cPantalla} width="400" height="240" aria-label={t('Vista previa de la pantalla de arriba')}></canvas>
        <span class="muted">{t('Así se verá la pantalla de arriba ({w}×{h}{borde})', { w: o.screen_w ?? 400, h: o.screen_h ?? 240, borde: f.border ? t(', con el borde') : '' })}</span>
      </div>
    {/if}
    <div class="rejilla">
      {#if f.screen}
        <label>{t('Pantalla')}
          <select value={pantalla} onchange={(e) => elegirPantalla(e.currentTarget.value)}>
            {#each mo.screens as s}<option value={`${s.w}x${s.h}`}>{t(s.name)} ({s.w}×{s.h})</option>{/each}
            {#if !mo.screens.some((s) => `${s.w}x${s.h}` === pantalla)}<option value={pantalla}>{t('Personalizada ({pantalla})', { pantalla })}</option>{/if}
          </select></label>
        <label>{t('Ancho × alto')} <small>{t('personalizado')}</small>
          <span class="fila"><input type="number" min="16" max="400" bind:value={o.screen_w} /> × <input type="number" min="16" max="240" bind:value={o.screen_h} /></span></label>
      {/if}
      {#if f.bilinear}<label class="check"><input type="checkbox" bind:checked={o.bilinear} /> {t('Filtro bilineal')}</label>{/if}
      {#if f.autosave}<label class="check"><input type="checkbox" bind:checked={o.autosave} /> {t('Guardado y carga automáticos')}</label>{/if}
      {#if f.rewind}<label class="check"><input type="checkbox" bind:checked={o.rewind} /> {t('Rebobinar (usa más memoria)')}</label>{/if}
      {#if f.dark_filter}<label class="check"><input type="checkbox" bind:checked={o.dark_filter} /> {t('Filtro oscuro de la VC')}</label>{/if}
      {#if f.download_play}<label class="check"><input type="checkbox" bind:checked={o.download_play} /> {t('Descarga Simple (jugar en otra 3DS sin el juego)')}</label>{/if}
      {#if f.power_led}<label class="check"><input type="checkbox" bind:checked={o.power_led} /> {t('Mostrar el LED de encendido')}</label>{/if}
      {#if f.multisample}
        <label>{t('Calidad de sonido')} <small>{t('0 = la más rápida, 4 = la mejor')}</small>
          <input type="range" min="0" max="4" bind:value={o.sound_multisample} /></label>
      {/if}
      {#if f.snes_volume}
        <label>{t('Volumen de la VC')} <small>{t('{v} (NSUI usa 100)', { v: o.snes_volume })}</small>
          <input type="range" min="0" max="255" bind:value={o.snes_volume} /></label>
      {/if}
      {#if f.gba_vc}
        <label>{t('Efecto fantasma (ghosting)')} <small>{t('{v} (0 = como la VC)', { v: o.ghosting })}</small>
          <input type="range" min="0" max="254" bind:value={o.ghosting} /></label>
      {/if}
      {#if f.overscan}
        <label class="check"><input type="checkbox" bind:checked={o.overscan} /> {t('Recortar el overscan')}</label>
        {#if o.overscan}
          <label class="check"><input type="checkbox" bind:checked={o.overscan_h} /> {t('Horizontal')}</label>
          <label class="check"><input type="checkbox" bind:checked={o.overscan_v} /> {t('Vertical')}</label>
          {#if o.method === 'virtuanes'}<label class="check"><input type="checkbox" bind:checked={o.overscan_stretch} /> {t('Estirar para llenar')}</label>{/if}
        {/if}
      {/if}
      {#if f.clips}
        <label class="check"><input type="checkbox" bind:checked={o.overscan} /> {t('Recorte propio de la imagen')}</label>
        {#if o.overscan}
          <label>{t('Recorte (píxeles)')} <small>{t('arriba · abajo · izquierda · derecha')}</small>
            <span class="fila">
              <input type="number" min="0" max="64" bind:value={o.clip_up} />
              <input type="number" min="0" max="64" bind:value={o.clip_down} />
              <input type="number" min="0" max="64" bind:value={o.clip_left} />
              <input type="number" min="0" max="64" bind:value={o.clip_right} />
            </span></label>
        {/if}
      {/if}
    </div>

    {#if f.gba_sleep}
      <h4>{t('Suspensión y reinicio (parche de Asdolo)')}</h4>
      <div class="rejilla">
        <label class="check"><input type="checkbox" bind:checked={o.gba_sleep} /> {t('Suspender el juego con botones')}</label>
        <label class="check"><input type="checkbox" bind:checked={o.gba_reset} /> {t('Reiniciar el juego con botones')}</label>
      </div>
      {#if o.gba_sleep || o.gba_reset}
        <div class="combos">
          {#each [[0, 'Dormir', o.gba_sleep], [1, 'Despertar', o.gba_sleep], [2, 'Reiniciar', o.gba_reset]] as [i, nombre, activo]}
            {#if activo}
              <div><b>{t(nombre)}:</b>
                {#each ['l', 'r', 'select', 'start', 'a', 'b', 'up', 'down', 'left', 'right'] as bt}
                  <label><input type="checkbox" checked={o.gba_combos[i].includes(bt)}
                    onchange={(e) => (o.gba_combos[i] = e.currentTarget.checked ? [...o.gba_combos[i], bt] : o.gba_combos[i].filter((x) => x !== bt))} />
                    {({ l: 'L', r: 'R', select: 'Select', start: 'Start', a: 'A', b: 'B', up: '↑', down: '↓', left: '←', right: '→' })[bt]}</label>
                {/each}
              </div>
            {/if}
          {/each}
        </div>
      {/if}
    {/if}

    {#if f.palettes}
      <h4>{t('Colores (Game Boy clásico)')}</h4>
      <div class="rejilla">
        <label>{t('Modo de color')}
          <select bind:value={o.colorization}>
            <option value="old">{t('Paletas de la VC (gris y verde; se cambian con L+R)')}</option>
            <option value="bootstrap1">{t('Colores de Game Boy Color (3 paletas)')}</option>
            <option value="bootstrap2">{t('Colores de Game Boy Color (2 paletas)')}</option>
          </select></label>
      </div>
      {#if o.colorization === 'old'}
        <div class="paletas">
          {#each [['palette_default', 'Paleta gris'], ['palette_alternative', 'Paleta verde']] as [k, nombre]}
            <div><b>{t(nombre)}</b>
              {#each o[k] as _, i}<label title={t(etiquetasPaleta[i])}><input type="color" bind:value={o[k][i]} /> {t(etiquetasPaleta[i])}</label>{/each}
            </div>
          {/each}
        </div>
      {:else}
        <div class="paletas">
          {#each [['palette_bg', 'Fondo'], ['palette_obj0', 'Objetos 0'], ...(o.colorization === 'bootstrap1' ? [['palette_obj1', 'Objetos 1']] : [])] as [k, nombre]}
            <div><b>{t(nombre)}</b>
              {#each o[k] as _, i}<label><input type="color" bind:value={o[k][i]} /> {t('Color {i}', { i })}</label>{/each}
            </div>
          {/each}
        </div>
      {/if}
    {/if}

    {#if f.border}
      <h4>{t('Borde de la pantalla superior')}</h4>
      <div class="borde">
        <div class="rejilla">
          <label>{t('Borde')}
            <select bind:value={o.border}>
              <option value="">{t('El de NSUI para este método')}</option>
              <option value="none">{t('Sin borde')}</option>
              {#each mo.borders as b}<option value={b.id}>{t(b.name)}</option>{/each}
              <option value="custom" disabled={!archivos.border}>{archivos.border ? t('Mi imagen ({archivo})', { archivo: archivos.border }) : t('Mi imagen')}</option>
            </select></label>
          {#if f.gbc_border_color && o.border === 'gbc_color'}
            <label>{t('Color del borde')} <input type="color" bind:value={o.border_color} /></label>
          {/if}
          <label class="archivo">{t('Subir borde (400×240)…')}<input type="file" accept="image/*" hidden onchange={cargar('border')} /></label>
        </div>
      </div>
    {/if}

    {#if f.bottom && mo.bottoms.length}
      <h4>{t('Pantalla inferior')}</h4>
      <div class="rejilla">
        <label>{t('Imagen')}
          <select bind:value={o.bottom}>
            <option value="">{t('Ninguna')}</option>
            {#each mo.bottoms as b}<option value={b.id}>{t('La de NSUI ({idioma})', { idioma: t(idiomas[b.lang] ?? b.lang) })}</option>{/each}
            <option value="custom" disabled={!archivos.bottom}>{archivos.bottom ? t('Mi imagen ({archivo})', { archivo: archivos.bottom }) : t('Mi imagen')}</option>
          </select></label>
        <label class="archivo">{t('Subir imagen (320×240)…')}<input type="file" accept="image/*" hidden onchange={cargar('bottom')} /></label>
      </div>
    {/if}

  {/if}
  {#if ver('avanzado')}
    {#if f.mapping}
      <details open={!!seccion}>
        <summary>{t('Botones')}</summary>
        <div class="botones">
          {#each mo.buttons as b (b.id)}
            <label><span>{t(b.name)}</span>
              <select bind:value={o.mapping[b.id]}>
                {#each mo.functions as fn}<option value={fn.id}>{traducirFuncion(fn.name)}</option>{/each}
              </select></label>
          {/each}
        </div>
        <button onclick={() => (o.mapping = { ...mo.default_mapping })}>{t('Volver a los de NSUI')}</button>
      </details>
    {/if}

    {#if mo.core_options.length}
      <details open={!!seccion}>
        <summary>{t('Opciones del emulador')}</summary>
        <div class="rejilla">
          {#each mo.core_options.filter((c) => c.values?.length) as co (co.key)}
            <label>{t(co.label)}
              <select bind:value={o.core_options[co.key]}>
                {#each co.values as v}<option value={v}>{t(v)}</option>{/each}
              </select></label>
          {/each}
        </div>
      </details>
    {/if}

    <details open={!!seccion}>
      <summary>{t('Parches, BIOS e ícono/banner propios')}</summary>
      <div class="archivos">
        {#if f.ips !== false}
        <div>
          <b>{t('Parches IPS')}</b> <span class="muted">{ips ? t(ips > 1 ? '{n} cargados (se aplican en orden)' : '{n} cargado (se aplican en orden)', { n: ips }) : t('ninguno')}</span>
          <label class="archivo">{t('Agregar .ips…')}<input type="file" accept=".ips" hidden onchange={cargar('ips')} /></label>
          {#if ips}<button onclick={() => quitar('ips')}>{t('Quitar')}</button>{/if}
        </div>
        {/if}
        {#if f.vc_patch}
          <div>
            <b>{t('Parche de la VC')}</b> <span class="muted">{archivos.vc_patch ?? t('ninguno')} (rom.bin.patch)</span>
            <label class="archivo">{t('Elegir…')}<input type="file" hidden onchange={cargar('vc_patch')} /></label>
            {#if archivos.vc_patch}<button onclick={() => quitar('vc_patch')}>{t('Quitar')}</button>{/if}
          </div>
        {/if}
        {#if f.gba_bios}
          <div>
            <b>{t('BIOS de GBA')}</b> <span class="muted">{archivos.gba_bios ?? t('ninguna (opcional, 16 KB)')}</span>
            <label class="archivo">{t('Elegir gba_bios.bin…')}<input type="file" hidden onchange={cargar('gba_bios')} /></label>
            {#if archivos.gba_bios}<button onclick={() => quitar('gba_bios')}>{t('Quitar')}</button>{/if}
          </div>
        {/if}
        {#if f.fds_bios}
          <div>
            <b>{t('BIOS del Famicom Disk System')}</b> <span class="muted">{archivos.fds_bios ?? t('falta (disksys.rom, 8 KB): sin ella el disco no arranca')}</span>
            <label class="archivo">{t('Elegir disksys.rom…')}<input type="file" hidden onchange={cargar('fds_bios')} /></label>
            {#if archivos.fds_bios}<button onclick={() => quitar('fds_bios')}>{t('Quitar')}</button>{/if}
          </div>
        {/if}
        {#if f.neogeo_bios}
          <div>
            <b>{t('BIOS de Neo Geo')}</b> <span class="muted">{archivos.neogeo_bios ?? t('ya incluida la de arcade; sube tu neogeo.zip si trae la de consola (neo-epo.bin o neo-po.bin)')}</span>
            <label class="archivo">{t('Elegir neogeo.zip…')}<input type="file" accept=".zip" hidden onchange={cargar('neogeo_bios')} /></label>
            {#if archivos.neogeo_bios}<button onclick={() => quitar('neogeo_bios')}>{t('Quitar')}</button>{/if}
          </div>
        {/if}
        <div>
          <b>{t('Ícono propio')}</b> <span class="muted">{archivos.icon_bin ?? t('archivo .icn / .bin (SMDH)')}</span>
          <label class="archivo">{t('Elegir…')}<input type="file" accept=".icn,.bin,.smdh" hidden onchange={cargar('icon_bin')} /></label>
          {#if archivos.icon_bin}<button onclick={() => quitar('icon_bin')}>{t('Quitar')}</button>{/if}
        </div>
        <div>
          <b>{t('Banner propio')}</b> <span class="muted">{archivos.banner_bin ?? t('archivo .bnr / .bin')}</span>
          <label class="archivo">{t('Elegir…')}<input type="file" accept=".bnr,.bin" hidden onchange={cargar('banner_bin')} /></label>
          {#if archivos.banner_bin}<button onclick={() => quitar('banner_bin')}>{t('Quitar')}</button>{/if}
        </div>
      </div>
    </details>
  {/if}
  </section>
{/if}

<style>
  h3 { margin: 0 0 10px; font-size: 14px; }
  h4 { margin: 14px 0 6px; font-size: 12.5px; color: var(--suave); }
  h4:first-child { margin-top: 0; }
  .rejilla { display: grid; grid-template-columns: repeat(auto-fill, minmax(200px, 1fr)); gap: 8px 14px; margin-top: 6px; }
  .rejilla.una { grid-template-columns: 1fr; align-content: start; }
  .rejilla label, .botones label { display: flex; flex-direction: column; gap: 3px; font-size: 12px; color: var(--muted); }
  .check { flex-direction: row !important; align-items: center; color: var(--ink) !important; }
  .fila { display: flex; gap: 6px; align-items: center; }
  input[type='number'] { width: 64px; }
  select, input[type='number'] { font: inherit; font-size: 12.5px; color: var(--ink); background: var(--bg); border: 1px solid var(--line); border-radius: 5px; padding: 4px 7px; }
  .combos { display: flex; flex-direction: column; gap: 8px; margin-top: 10px; font-size: 13px; }
  .combos div { display: flex; gap: 10px; flex-wrap: wrap; align-items: center; }
  .combos label { display: flex; gap: 4px; align-items: center; }
  .paletas { display: flex; gap: 24px; flex-wrap: wrap; }
  .paletas div { display: flex; flex-direction: column; gap: 4px; font-size: 12px; }
  .paletas input[type='color'] { width: 34px; height: 20px; padding: 0; border: 1px solid var(--line); border-radius: 4px; background: none; }
  .paletas label { display: flex; gap: 8px; align-items: center; }
  .borde { display: block; }
  .vista-pantalla { display: flex; flex-direction: column; gap: 4px; margin-bottom: 10px; font-size: 11.5px; }
  .vista-pantalla canvas { width: 400px; max-width: 100%; image-rendering: pixelated; background: #000; }
  canvas { width: 300px; max-width: 100%; height: auto; border: 1px solid var(--line); border-radius: 6px;
           background: repeating-conic-gradient(#ccc 0 25%, #fff 0 50%) 0 0 / 12px 12px; }
  .botones { display: grid; grid-template-columns: repeat(auto-fill, minmax(230px, 1fr)); gap: 8px 16px; margin: 10px 0; }
  .botones span { color: var(--ink); font-weight: 600; }
  details { margin-top: 12px; }
  details:first-child { margin-top: 0; }
  details summary { cursor: pointer; font-weight: 600; }
  .archivos { display: flex; flex-direction: column; gap: 8px; margin-top: 8px; font-size: 12.5px; }
  .archivos > div { display: flex; gap: 10px; align-items: center; flex-wrap: wrap; }
  .archivo { padding: 4px 10px; border: 1px solid var(--line); border-radius: 5px; cursor: pointer; color: var(--ink) !important; font-size: 12px; background: var(--boton); }
</style>
