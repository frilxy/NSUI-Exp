<script>
  import { estado, obtenerMotor, listaRecursosGba, tieneRecurso, agregarArchivos, olvidarRecursos } from '../lib/motor.svelte.js';

  let mensaje = $state('');
  let trabajando = $state(false);
  let dragging = $state(false);
  let lista = $state([]);
  // Se recalcula cuando cambian los recursos cargados.
  let filas = $derived((estado.faltan, estado.recursos, lista.map((r) => ({ ...r, ok: tieneRecurso(r.name) }))));

  $effect(() => {
    obtenerMotor().then(() => (lista = listaRecursosGba()));
  });

  async function cargar(files) {
    if (!files?.length) return;
    trabajando = true; mensaje = '';
    try {
      const n = await agregarArchivos([...files]);
      mensaje = n ? `Se guardaron ${n} recursos en este navegador.` : 'Ninguno de esos archivos es un recurso de NSUI-Exp.';
      lista = listaRecursosGba();
    } catch (e) {
      mensaje = 'No se pudieron guardar: ' + (e?.message ?? e);
    } finally {
      trabajando = false;
    }
  }

  async function olvidar() {
    if (!confirm('¿Borrar los recursos guardados en este navegador? Tendrás que volver a cargar la carpeta.')) return;
    await olvidarRecursos();
    lista = listaRecursosGba();
    mensaje = 'Recursos borrados de este navegador.';
  }
</script>

<section class="card">
  <h2>Recursos</h2>
  <p class="muted">
    Las bases de CIA, las bases de datos y las plantillas de NSUI no van en el sitio. Elige tu carpeta
    <code>C:\NSUI-exp\recursos</code> una sola vez: se guarda <b>solo en este navegador</b> y no se sube a ningún servidor.
  </p>

  <label class="drop" class:dragging
    ondragover={(e) => { e.preventDefault(); dragging = true; }}
    ondragleave={() => (dragging = false)}
    ondrop={(e) => { e.preventDefault(); dragging = false; cargar(e.dataTransfer?.files); }}>
    <input type="file" webkitdirectory multiple hidden onchange={(e) => cargar(e.currentTarget.files)} />
    {#if trabajando}Guardando…{:else}<strong>Haz clic para elegir la carpeta de recursos</strong> o arrastra aquí sus archivos{/if}
  </label>
  {#if mensaje}<p>{mensaje}</p>{/if}

  <h3>Game Boy Advance {estado.faltan.length ? `— faltan ${estado.faltan.length}` : '— completo ✓'}</h3>
  <ul class="lista">
    {#each filas as r (r.name)}
      <li class:ok={r.ok} class:falta={!r.ok && !r.optional}>
        <span>{r.ok ? '✓' : r.optional ? '–' : '✗'}</span><code>{r.name}</code>{#if r.optional}<em>opcional</em>{/if}
      </li>
    {/each}
  </ul>

  {#if estado.recursos}
    <button class="secundario" onclick={olvidar}>Borrar los recursos de este navegador</button>
  {/if}
</section>

<style>
  .lista { list-style: none; padding: 0; margin: 8px 0 20px; columns: 2; font-size: 13px; }
  .lista li { display: flex; gap: 6px; align-items: baseline; break-inside: avoid; padding: 2px 0; color: var(--muted); }
  .lista li.ok { color: var(--ok); }
  .lista li.falta { color: var(--bad); }
  .lista em { font-size: 11px; }
  @media (max-width: 600px) { .lista { columns: 1; } }
</style>
