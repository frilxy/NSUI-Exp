<script>
  // Proyectos de una consola (diseño: «NES - Famicom · Projects»).
  import { lista } from '../lib/proyectos.svelte.js';
  import { importarArchivos } from '../lib/acciones.svelte.js';
  import { plataforma, logo } from '../lib/plataformas.js';
  import { consola } from '../lib/motor.svelte.js';
  import { t } from '../lib/i18n.svelte.js';
  import BarraAcciones from './BarraAcciones.svelte';
  import TablaProyectos from './TablaProyectos.svelte';

  let { id, ir, nuevoDesdeRom } = $props();

  const p = $derived(plataforma(id));
  const c = $derived(consola(id));
  const proyectos = $derived(lista.proyectos.filter((x) => x.platform === id));
  const extensiones = $derived((c?.extensions ?? []).map((x) => '.' + x).join(','));
  let arrastrando = $state(false);

  // Sitio web: no hay ROM; se crea un acceso directo .url con la dirección.
  let url = $state('https://');
  let nombreSitio = $state('');
  const urlValida = $derived(/^https?:\/\/[^\s]{3,}$/.test(url.trim()) && url.trim().length <= 128);
  function crearSitio(e) {
    e.preventDefault();
    if (!urlValida) return;
    const u = url.trim();
    const nombre = (nombreSitio.trim() || new URL(u).hostname.replace(/^www\./, '')).replace(/[\\/:*?"<>|]/g, '');
    nuevoDesdeRom(new File([`[InternetShortcut]\r\nURL=${u}\r\n`], `${nombre}.url`));
  }
</script>

<div class="area-de-proyectos" class:arrastrando role="region" aria-label={t('Proyectos de {nombre}', { nombre: t(p?.nombre ?? id) })}
  ondragover={(e) => { e.preventDefault(); arrastrando = true; }}
  ondragleave={(e) => { if (e.currentTarget === e.target) arrastrando = false; }}
  ondrop={(e) => {
    e.preventDefault(); arrastrando = false;
    const f = e.dataTransfer?.files?.[0];
    if (!f) return;
    if (f.name.toLowerCase().endsWith('.nsuiproj')) importarArchivos([...e.dataTransfer.files]);
    else nuevoDesdeRom(f);
  }}>
  <div class="contexto">
    <button class="regresar" onclick={() => ir('#/')}>
      <svg viewBox="0 0 14 14" width="14" height="14" aria-hidden="true"><path d="M11.375 7H2.625M6.125 10.5L2.625 7L6.125 3.5" stroke-width="1.225" stroke-linecap="round" stroke-linejoin="round" stroke="#F3F3F5" fill="none"/></svg>
      {t('Volver a la biblioteca')}
    </button>
    <div class="plataforma-seleccionada">
      <div class="logotipo" style:background={p?.color}><img src={logo(id === 'nes' ? 'nes_chico' : id)} alt="" /></div>
      <div class="identidad">
        <span class="etiqueta">{t('BIBLIOTECA DE LA CONSOLA')}</span>
        <span class="titulo">{t(p?.nombre ?? id)}</span>
      </div>
    </div>
  </div>

  <div class="lista-de-proyectos">
    <div class="encabezado">
      <div class="titulo-y-contador">
        <h2>{t('Proyectos')}</h2>
        <span class="total">{t(proyectos.length === 1 ? '{n} proyecto' : '{n} proyectos', { n: proyectos.length })}</span>
      </div>
      <div class="botones">
        <label class="boton">
          <svg viewBox="0 0 15 15" width="15" height="15" aria-hidden="true"><path d="M1.875 4.375C1.875 4.04348 2.0067 3.72554 2.24112 3.49112C2.47554 3.2567 2.79348 3.125 3.125 3.125H5.625L6.875 4.375H11.875C12.2065 4.375 12.5245 4.5067 12.7589 4.74112C12.9933 4.97554 13.125 5.29348 13.125 5.625V10.625C13.125 10.9565 12.9933 11.2745 12.7589 11.5089C12.5245 11.7433 12.2065 11.875 11.875 11.875H3.125C2.79348 11.875 2.47554 11.7433 2.24112 11.5089C2.0067 11.2745 1.875 10.9565 1.875 10.625V4.375Z" stroke-linecap="round" stroke-linejoin="round" stroke="#DEDDE2" fill="none"/></svg>
          {t('Abrir proyecto')}
          <input type="file" accept=".nsuiproj" multiple hidden onchange={(e) => { importarArchivos([...e.currentTarget.files]); e.currentTarget.value = ''; }} />
        </label>
        {#if id !== 'web'}
          <label class="boton nuevo">{t('+ Nuevo desde ROM')}
            <input type="file" accept={extensiones} hidden onchange={(e) => { const f = e.currentTarget.files?.[0]; e.currentTarget.value = ''; if (f) nuevoDesdeRom(f); }} />
          </label>
        {/if}
      </div>
    </div>

    {#if id === 'web'}
      <form class="sitio" onsubmit={crearSitio}>
        <label>{t('Dirección')} <input bind:value={url} placeholder="https://www.youtube.com/" maxlength="128" /></label>
        <label>{t('Nombre')} <input bind:value={nombreSitio} placeholder="YouTube" maxlength="64" /></label>
        <button class="principal" disabled={!urlValida}>{t('+ Crear forwarder')}</button>
        <span class="muted">{t('Abre la página en el navegador de la 3DS. Máximo 128 caracteres. También puedes arrastrar un acceso directo (.url).')}</span>
      </form>
    {/if}

    {#if proyectos.length}<BarraAcciones ids={proyectos.map((x) => x.id)} />{/if}

    <TablaProyectos {proyectos} abrir={(x) => ir(`#/proyecto/${x.id}`)}>
      {#snippet vacio()}
        <div class="sin-proyectos">
          <svg viewBox="0 0 48 48" width="48" height="48" aria-hidden="true"><rect x="0.5" y="0.5" width="47" height="47" rx="9.5" fill="#2C2329" stroke="#443039"/><path d="M15 19C15 18.4696 15.2107 17.9609 15.5858 17.5858C15.9609 17.2107 16.4696 17 17 17H21L23 19H31C31.5304 19 32.0391 19.2107 32.4142 19.5858C32.7893 19.9609 33 20.4696 33 21V29C33 29.5304 32.7893 30.0391 32.4142 30.4142C32.0391 30.7893 31.5304 31 31 31H17C16.4696 31 15.9609 30.7893 15.5858 30.4142C15.2107 30.0391 15 29.5304 15 29V19Z" stroke-width="1.6" stroke-linecap="round" stroke-linejoin="round" stroke="#FF9BA9" fill="none"/></svg>
          <b>{t('Aún no hay proyectos')}</b>
          {#if id === 'web'}
            <span>{t('Escribe arriba la dirección de la página para crear tu primer forwarder web.')}</span>
          {:else}
            <span>{t('Arrastra una ROM ({extensiones}) aquí o usa «Nuevo desde ROM» para crear tu primer proyecto de {nombre}.', { extensiones: (c?.extensions ?? []).join(', '), nombre: t(p?.nombre ?? id) })}</span>
          {/if}
        </div>
      {/snippet}
    </TablaProyectos>
  </div>
</div>

<style>
  .area-de-proyectos { min-height: 100%; padding: 16px 18px 20px 17px; display: flex; flex-direction: column; gap: 16px; }
  .area-de-proyectos.arrastrando { outline: 2px dashed var(--accent); outline-offset: -6px; }
  .contexto { display: flex; flex-direction: column; align-items: flex-start; gap: 12px; }
  .regresar { display: inline-flex; align-items: center; gap: 9px; padding: 5px 10px 5px 9px; font-size: 12px; border-color: #343437; }
  .plataforma-seleccionada { align-self: stretch; display: flex; align-items: center; gap: 16px; padding: 13px 18px 13px 14px; background: var(--panel2);
                             border-radius: 9px; outline: 1px var(--line) solid; outline-offset: -1px; }
  .logotipo { width: 112px; height: 64px; border-radius: 7px; display: flex; justify-content: center; align-items: center; overflow: hidden; }
  .logotipo img { width: 100px; height: 53px; object-fit: contain; }
  .identidad { display: flex; flex-direction: column; gap: 2px; }
  .etiqueta { color: var(--muted); font-size: 10px; font-weight: 700; letter-spacing: 1px; }
  .titulo { font-size: 23px; font-weight: 700; line-height: 31px; }
  .lista-de-proyectos { flex: 1; display: flex; flex-direction: column; gap: 10px; }
  .encabezado { display: flex; justify-content: space-between; align-items: center; gap: 10px; flex-wrap: wrap; }
  .titulo-y-contador { display: flex; align-items: center; gap: 10px; }
  h2 { margin: 0; font-size: 18px; line-height: 24px; }
  .total { padding: 3px 8px; background: var(--boton); border-radius: 10px; font-size: 11px; color: #D0CFD4; }
  .botones { display: flex; gap: 8px; }
  .boton { display: inline-flex; align-items: center; gap: 8px; padding: 7px 11px; border-radius: 5px; background: var(--boton); border: 1px solid var(--line2);
           font-size: 12px; font-weight: 700; cursor: pointer; }
  .boton:hover { background: #2B2B2E; }
  .boton.nuevo { background: var(--accent); border-color: var(--accent); }
  .boton.nuevo:hover { background: #D50E1F; }
  .sitio { display: flex; gap: 10px; align-items: end; flex-wrap: wrap; padding: 12px; border: 1px solid var(--line); border-radius: 8px; background: var(--panel2); }
  .sitio label { display: flex; flex-direction: column; gap: 3px; font-size: 12px; color: var(--muted); }
  .sitio input { font: inherit; font-size: 13px; color: var(--ink); background: var(--bg); border: 1px solid var(--line); border-radius: 5px; padding: 6px 8px; width: 260px; }
  .sitio .muted { font-size: 11.5px; flex-basis: 100%; }
  .sin-proyectos { flex: 1; display: flex; flex-direction: column; justify-content: center; align-items: center; gap: 6px; padding: 40px 20px;
                   text-align: center; }
  .sin-proyectos b { margin-top: 6px; font-size: 16px; }
  .sin-proyectos span { color: var(--muted); font-size: 13px; max-width: 460px; }
</style>
