<script>
  // Barra de acciones sobre los proyectos seleccionados (diseño: «Project Library»).
  import { lista } from '../lib/proyectos.svelte.js';
  import { aviso, instalar, generarSeleccionados, exportarSeleccionados, borrarSeleccionados, importarArchivos, seleccionarTodos } from '../lib/acciones.svelte.js';
  import { ES_ESCRITORIO } from '../lib/escritorio.js';
  import { t } from '../lib/i18n.svelte.js';

  let { ids } = $props(); // los proyectos visibles para «Seleccionar todos»
  const n = $derived(lista.seleccion.length);
</script>

<div class="barra-de-acciones">
  <div class="grupo">
    <label class="boton">{t('Abrir proyecto(s)…')}
      <input type="file" accept=".nsuiproj" multiple hidden onchange={(e) => { importarArchivos([...e.currentTarget.files]); e.currentTarget.value = ''; }} />
    </label>
    <button disabled={!n} onclick={borrarSeleccionados}>{t('Borrar proyecto(s)')}</button>
    <button disabled={!n} onclick={exportarSeleccionados}>{t('Exportar proyecto(s)…')}</button>
    <button class="enlace" disabled={!ids.length} onclick={() => seleccionarTodos(ids)}>
      {ids.length && ids.every((id) => lista.seleccion.includes(id)) ? t('Quitar selección') : t('Seleccionar todos')}
    </button>
    {#if n}<span class="cuantos">{t(n > 1 ? '{n} seleccionados' : '{n} seleccionado', { n })}</span>{/if}
  </div>
  <div class="grupo">
    <button class:principal={n} disabled={!n || aviso.ocupado} onclick={generarSeleccionados}>{n > 1 ? t('Generar CIAs ({n})', { n }) : t('Generar CIA')}</button>
    <button disabled={!ES_ESCRITORIO || !n || aviso.ocupado} title={ES_ESCRITORIO ? t('Manda los CIAs a FBI por Wi-Fi') : t('Disponible en la versión de escritorio (instala por red con FBI)')}
      onclick={() => (instalar.ids = [...lista.seleccion])}>{t('Instalar en 3DS')}</button>
  </div>
</div>

<style>
  .barra-de-acciones { display: flex; justify-content: space-between; align-items: center; gap: 12px; flex-wrap: wrap; padding: 0 12px 0 12px; }
  .grupo { display: flex; align-items: center; gap: 9px; flex-wrap: wrap; }
  .grupo button, .boton { min-width: 144px; height: 24px; padding: 0 12px; font-size: 11.5px; display: inline-flex; align-items: center;
           justify-content: center; }
  .grupo button.enlace { min-width: 0; }
  .boton { cursor: pointer; border-radius: 5px; border: 1px solid var(--line); background: var(--boton); color: var(--ink); }
  .boton:hover { border-color: var(--line2); }
  .cuantos { font-size: 11.5px; color: var(--muted); }
</style>
