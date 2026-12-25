<script>
  // Lista de proyectos (pantalla de consola y resultados de búsqueda).
  import { lista } from '../lib/proyectos.svelte.js';
  import { alternar, seleccionarTodos } from '../lib/acciones.svelte.js';
  import { plataforma, fecha } from '../lib/plataformas.js';
  import { t } from '../lib/i18n.svelte.js';

  let { proyectos, abrir, mostrarConsola = false, vacio } = $props();

  const ids = $derived(proyectos.map((p) => p.id));
  const todos = $derived(ids.length > 0 && ids.every((id) => lista.seleccion.includes(id)));
</script>

<div class="tabla">
  <div class="fila cab">
    <input type="checkbox" checked={todos} disabled={!ids.length} onchange={() => seleccionarTodos(ids)} aria-label={t('Seleccionar todos')} />
    <span class="nombre">{t('Nombre del proyecto')}</span>
    {#if mostrarConsola}<span class="consola">{t('Consola')}</span>{/if}
    <span class="metodo">{t('Método')}</span>
    <span class="cia">{t('Último CIA')}</span>
    <span class="fecha">{t('Modificado')}</span>
  </div>
  {#each proyectos as p (p.id)}
    <div class="fila" class:sel={lista.seleccion.includes(p.id)} role="button" tabindex="0"
      onclick={() => abrir(p)} onkeydown={(e) => e.key === 'Enter' && abrir(p)}>
      <input type="checkbox" checked={lista.seleccion.includes(p.id)} onclick={(e) => e.stopPropagation()}
        onchange={() => alternar(p.id)} aria-label={t('Seleccionar {nombre}', { nombre: p.nombre })} />
      <span class="nombre">
        {#if p.icono}<img src={p.icono} alt="" width="32" height="32" />{:else}<span class="sin-icono"></span>{/if}
        <span><b>{p.nombre}</b><small>{p.romNombre}</small></span>
      </span>
      {#if mostrarConsola}<span class="consola">{t(plataforma(p.platform)?.nombre ?? p.platform)}</span>{/if}
      <span class="metodo">{t(p.metodoNombre ?? p.metodo)}</span>
      <span class="cia">{p.ciaFecha ? fecha(p.ciaFecha) : '—'}</span>
      <span class="fecha">{fecha(p.modificado)}</span>
    </div>
  {:else}
    {@render vacio?.()}
  {/each}
</div>

<style>
  .tabla { flex: 1; display: flex; flex-direction: column; background: var(--panel); border-radius: 8px; outline: 1px var(--line) solid;
           outline-offset: -1px; overflow: auto; min-height: 220px; }
  .fila { display: grid; grid-template-columns: 22px minmax(200px, 1fr) var(--cols, 150px 150px 150px); gap: 16px; align-items: center;
          padding: 8px 16px; border-bottom: 1px solid #242427; font-size: 13px; cursor: pointer; }
  .tabla:has(.consola) .fila { --cols: 170px 150px 140px 140px; }
  .fila:not(.cab):hover { background: #202024; }
  .fila.sel { background: #23202A; }
  .cab { background: #222225; border-bottom-color: var(--line); color: var(--suave); font-weight: 700; font-size: 12px; cursor: default;
         padding-top: 9px; padding-bottom: 9px; position: sticky; top: 0; z-index: 1; }
  .nombre { display: flex; align-items: center; gap: 10px; min-width: 0; }
  .nombre img, .sin-icono { width: 32px; height: 32px; border-radius: 6px; image-rendering: pixelated; flex: none; background: #2a2a2e; }
  .nombre > span { display: flex; flex-direction: column; min-width: 0; }
  .nombre b, .nombre small { white-space: nowrap; overflow: hidden; text-overflow: ellipsis; }
  .nombre small { color: var(--muted); font-size: 11.5px; }
  .metodo, .cia, .fecha, .consola { color: var(--suave); white-space: nowrap; overflow: hidden; text-overflow: ellipsis; }
  input[type='checkbox'] { accent-color: var(--accent); width: 15px; height: 15px; }
</style>
