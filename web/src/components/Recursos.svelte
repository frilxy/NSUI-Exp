<script>
  import { estado, obtenerMotor, consolas, recursosDe, agregarArchivos, olvidarRecursos } from '../lib/motor.svelte.js';

  let mensaje = $state('');
  let trabajando = $state(false);
  let dragging = $state(false);
  let abierta = $state('');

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
  });

  async function cargar(files) {
    if (!files?.length) return;
    trabajando = true; mensaje = '';
    try {
      const n = await agregarArchivos([...files]);
      mensaje = n ? `Se guardaron ${n} recursos en este navegador.` : 'Ninguno de esos archivos es un recurso de NSUI-Exp.';
    } catch (e) {
      mensaje = 'No se pudieron guardar: ' + (e?.message ?? e);
    } finally {
      trabajando = false;
    }
  }

  async function olvidar() {
    if (!confirm('¿Borrar los recursos guardados en este navegador? Tendrás que volver a cargar la carpeta.')) return;
    await olvidarRecursos();
    mensaje = 'Recursos borrados de este navegador.';
  }
</script>

<section class="card">
  <h2>Recursos</h2>
  <p class="muted">
    Las bases de CIA, las bases de datos y las plantillas de NSUI no van en el sitio. Elige tu carpeta
    <code>C:\NSUI-exp\recursos</code>: se guarda <b>solo en este navegador</b> y no se sube a ningún servidor.
    Si agregas archivos nuevos a la carpeta, vuelve a elegirla.
  </p>

  <label class="drop" class:dragging
    ondragover={(e) => { e.preventDefault(); dragging = true; }}
    ondragleave={() => (dragging = false)}
    ondrop={(e) => { e.preventDefault(); dragging = false; cargar(e.dataTransfer?.files); }}>
    <input type="file" webkitdirectory multiple hidden onchange={(e) => cargar(e.currentTarget.files)} />
    {#if trabajando}Guardando…{:else}<strong>Haz clic para elegir la carpeta de recursos</strong> o arrastra aquí sus archivos{/if}
  </label>
  {#if mensaje}<p>{mensaje}</p>{/if}

  <table class="consolas">
    <tbody>
      {#each resumen as c (c.id)}
        <tr class:ok={!c.faltan} onclick={() => (abierta = abierta === c.id ? '' : c.id)}>
          <td>{c.faltan ? '⚠' : '✓'}</td>
          <td><b>{c.name}</b></td>
          <td class="muted">
            {c.faltan ? `faltan ${c.faltan}` : 'completo'}{c.opcionales ? ` · ${c.opcionales} opcionales sin cargar` : ''}
          </td>
          <td class="muted">{abierta === c.id ? '▲' : '▼'}</td>
        </tr>
        {#if abierta === c.id}
          <tr><td colspan="4">
            <ul class="lista">
              {#each c.lista as r (r.name)}
                <li class:ok={r.ok} class:falta={!r.ok && r.required}>
                  <span>{r.ok ? '✓' : r.required ? '✗' : '–'}</span><code>{r.name}</code>{#if !r.required}<em>opcional</em>{/if}
                </li>
              {/each}
            </ul>
          </td></tr>
        {/if}
      {/each}
    </tbody>
  </table>

  {#if estado.recursos}
    <p class="muted">{estado.recursos} archivos guardados en este navegador.</p>
    <button class="secundario" onclick={olvidar}>Borrar los recursos de este navegador</button>
  {/if}
</section>

<style>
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
