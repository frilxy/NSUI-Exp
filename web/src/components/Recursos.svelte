<script>
  import { estado, obtenerMotor, consolas, recursosDe, agregarArchivos, olvidarRecursos, asegurarRecursos, sitioTraeRecursos } from '../lib/motor.svelte.js';
  import { tam } from '../lib/util.js';
  import { ES_ESCRITORIO } from '../lib/escritorio.js';
  import SitioEscritorio from './SitioEscritorio.svelte';
  import { t, trMensaje } from '../lib/i18n.svelte.js';

  let mensaje = $state('');
  let trabajando = $state(false);
  let dragging = $state(false);
  let abierta = $state('');
  let enSitio = $state(false);
  let bajando = $state(null);

  // Se recalcula cuando cambian los recursos cargados.
  let resumen = $derived(
    (estado.cambios,
    estado.listo
      ? consolas.map((c) => {
          const lista = recursosDe(c.id);
          const faltan = lista.filter((r) => r.required && !r.ok).length;
          return { ...c, lista, faltan, opcionales: lista.filter((r) => !r.required && !r.ok).length };
        })
      : [])
  );

  $effect(() => {
    obtenerMotor();
    sitioTraeRecursos().then((v) => (enSitio = v));
  });

  async function bajarTodo() {
    mensaje = '';
    try {
      let n = 0;
      for (const c of consolas) {
        n += await asegurarRecursos(c.id, (hechos, total) => (bajando = { consola: t(c.name), hechos, total }));
      }
      mensaje = n ? t('Se descargaron {n} recursos.', { n }) : t('Ya tenías todos los recursos al día.');
    } catch (e) {
      mensaje = t('No se pudieron descargar: {error}', { error: trMensaje(e?.message ?? e) });
    } finally {
      bajando = null;
    }
  }

  async function cargar(files) {
    if (!files?.length) return;
    trabajando = true; mensaje = '';
    try {
      const n = await agregarArchivos([...files]);
      mensaje = n ? t('Se guardaron {n} recursos en este navegador.', { n }) : t('Ninguno de esos archivos es un recurso de NSUI-Exp.');
    } catch (e) {
      mensaje = t('No se pudieron guardar: {error}', { error: trMensaje(e?.message ?? e) });
    } finally {
      trabajando = false;
    }
  }

  async function olvidar() {
  if (!confirm(t('¿Borrar los recursos guardados en este navegador? Tendrás que volver a cargar la carpeta.'))) return;
  await olvidarRecursos();
  mensaje = t('Recursos borrados de este navegador.');
  }
</script>

{#if ES_ESCRITORIO}<SitioEscritorio alListo={() => sitioTraeRecursos().then((v) => (enSitio = v))} />{/if}


<section class="card">
  <h2>{t('Recursos')}</h2>
  {#if enSitio}
    <p class="muted">
      {t('Los recursos vienen con el sitio: se descargan solos (solo los de la consola que usas) la primera vez y se guardan en este navegador. Si se actualizan en el repo, se vuelven a descargar solos.')}
    </p>
    <button onclick={bajarTodo} disabled={!!bajando}>{t('Descargar ahora los de todas las consolas')}</button>
    {#if bajando}
      <p>{t('{consola}: {hechos} de {total}', { consola: bajando.consola, hechos: tam(bajando.hechos), total: tam(bajando.total) })}</p>
      <progress max={bajando.total} value={bajando.hechos}></progress>
    {/if}
    <h3>{t('O cárgalos desde una carpeta')}</h3>
  {:else}
    <p class="muted">
      {@html t('Elige tu carpeta <code>C:\\NSUI-exp\\recursos</code>: se guarda <b>solo en este navegador</b>. Si agregas archivos nuevos a la carpeta, vuelve a elegirla.')}
    </p>
  {/if}

  <label class="drop" class:dragging
    ondragover={(e) => { e.preventDefault(); dragging = true; }}
    ondragleave={() => (dragging = false)}
    ondrop={(e) => { e.preventDefault(); dragging = false; cargar(e.dataTransfer?.files); }}>
    <input type="file" webkitdirectory multiple hidden onchange={(e) => cargar(e.currentTarget.files)} />
    {#if trabajando}{t('Guardando…')}{:else}<strong>{t('Haz clic para elegir la carpeta de recursos')}</strong> {t('o arrastra aquí sus archivos')}{/if}
  </label>
  {#if mensaje}<p>{mensaje}</p>{/if}

  <table class="consolas">
    <tbody>
      {#each resumen as c (c.id)}
        <tr class:ok={!c.faltan} onclick={() => (abierta = abierta === c.id ? '' : c.id)}>
          <td>{c.faltan ? (enSitio ? '↓' : '⚠') : '✓'}</td>
          <td><b>{t(c.name)}</b></td>
          <td class="muted">
            {c.faltan ? (enSitio ? t('se descarga sola al usarla') : t('faltan {n}', { n: c.faltan })) : t('lista')}{c.opcionales && !enSitio ? ' · ' + t('{n} opcionales sin cargar', { n: c.opcionales }) : ''}
          </td>
          <td class="muted">{abierta === c.id ? '▲' : '▼'}</td>
        </tr>
        {#if abierta === c.id}
          <tr><td colspan="4">
            <ul class="lista">
              {#each c.lista as r (r.name)}
                <li class:ok={r.ok} class:falta={!r.ok && r.required}>
                  <span>{r.ok ? '✓' : r.required ? '✗' : '–'}</span><code>{r.name}</code>{#if !r.required}<em>{t('opcional')}</em>{/if}
                </li>
              {/each}
            </ul>
          </td></tr>
        {/if}
      {/each}
    </tbody>
  </table>

  {#if estado.recursos}
    <p class="muted">{t('{n} archivos guardados en este navegador.', { n: estado.recursos })}</p>
    <button class="secundario" onclick={olvidar}>{t('Borrar los recursos de este navegador')}</button>
  {/if}
</section>

<style>
  progress { width: 100%; }
  h3 { margin: 20px 0 8px; font-size: 15px; }
  .consolas { width: 100%; border-collapse: collapse; margin: 16px 0; font-size: 14px; }
  .consolas td { padding: 8px; border-bottom: 1px solid var(--line); cursor: pointer; }
  .consolas tr.ok td:first-child { color: var(--ok); }
  .consolas tr:not(.ok) td:first-child { color: var(--bad); }
  .lista { list-style: none; padding: 0; margin: 4px 0; columns: 2; font-size: 12.5px; }
  .lista li { display: flex; gap: 6px; align-items: baseline; break-inside: avoid; padding: 1px 0; color: var(--muted); }
  .lista li.ok { color: var(--ok); }
  .lista li.falta { color: var(--bad); }
  .lista em { font-size: 11px; }
  @media (max-width: 600px) { .lista { columns: 1; } }
</style>
