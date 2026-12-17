<script>
  import { onMount } from 'svelte';
  import init, { inspect_cia, cia_icon_rgba, engine_version } from './lib/engine/nsui_engine.js';

  let ready = $state(false);
  let version = $state('');
  let busy = $state(false);
  let dragging = $state(false);
  let error = $state('');
  let info = $state(null);
  let fileName = $state('');
  let canvas = $state();

  onMount(async () => {
    await init();
    version = engine_version();
    ready = true;
  });

  const fmt = (n) => (n >= 1048576 ? (n / 1048576).toFixed(2) + ' MB' : n >= 1024 ? (n / 1024).toFixed(1) + ' KB' : n + ' B');

  async function open(file) {
    if (!file || !ready) return;
    busy = true; error = ''; info = null; fileName = file.name;
    try {
      const bytes = new Uint8Array(await file.arrayBuffer());
      info = JSON.parse(inspect_cia(bytes));
      const rgba = cia_icon_rgba(bytes);
      queueMicrotask(() => drawIcon(rgba));
    } catch (e) {
      error = String(e?.message ?? e);
    } finally {
      busy = false;
    }
  }

  function drawIcon(rgba) {
    if (!canvas || rgba.length !== 48 * 48 * 4) return;
    const ctx = canvas.getContext('2d');
    ctx.putImageData(new ImageData(new Uint8ClampedArray(rgba), 48, 48), 0, 0);
  }

  function onDrop(e) {
    e.preventDefault(); dragging = false;
    open(e.dataTransfer?.files?.[0]);
  }
</script>

<main>
  <header>
    <h1>NSUI-Exp</h1>
    <p class="sub">Inspector de CIA · motor Rust {version ? 'v' + version : ''} en WebAssembly</p>
  </header>

  <label
    class="drop" class:dragging
    ondragover={(e) => { e.preventDefault(); dragging = true; }}
    ondragleave={() => (dragging = false)}
    ondrop={onDrop}
  >
    <input type="file" accept=".cia" onchange={(e) => open(e.currentTarget.files?.[0])} hidden />
    {#if !ready}
      Cargando el motor…
    {:else if busy}
      Leyendo {fileName}…
    {:else}
      <strong>Arrastra un archivo .cia aquí</strong> o haz clic para elegirlo
    {/if}
  </label>

  {#if error}
    <p class="error">No se pudo leer <b>{fileName}</b>: {error}</p>
  {/if}

  {#if info}
    <section class="card">
      <div class="head">
        <canvas bind:this={canvas} width="48" height="48" aria-label="Ícono del CIA"></canvas>
        <div>
          <h2>{info.title.long || info.title.short || 'Sin título'}</h2>
          <p class="muted">{info.title.publisher}</p>
        </div>
      </div>
      <dl>
        <dt>Archivo</dt><dd>{fileName} · {fmt(info.size)}</dd>
        <dt>Title ID</dt><dd><code>{info.title_id}</code></dd>
        <dt>Código de producto</dt><dd><code>{info.product_code}</code></dd>
        <dt>Contenidos</dt><dd>{info.contents} · versión {info.title_version}</dd>
        <dt>Verificación TMD</dt>
        <dd class={info.tmd_hash_ok ? 'ok' : 'bad'}>{info.tmd_hash_ok ? 'Correcta (SHA-256 coincide)' : 'Hash incorrecto'}</dd>
        <dt>SHA-256</dt><dd><code class="small">{info.sha256}</code></dd>
      </dl>
      <h3>Archivos ({info.files.length})</h3>
      <table>
        <thead><tr><th>Área</th><th>Ruta</th><th class="num">Tamaño</th></tr></thead>
        <tbody>
          {#each info.files as f}
            <tr><td>{f.area}</td><td><code>{f.path}</code></td><td class="num">{fmt(f.size)}</td></tr>
          {/each}
        </tbody>
      </table>
    </section>
  {/if}

  <footer>Todo se procesa en tu navegador: el archivo no se sube a ningún servidor.</footer>
</main>

<style>
  main { max-width: 760px; margin: 0 auto; padding: 32px 20px 48px; }
  h1 { margin: 0; font-size: 28px; letter-spacing: -0.02em; }
  h1::first-letter { color: var(--accent); }
  .sub { margin: 4px 0 24px; color: var(--muted); }
  .drop { display: block; padding: 40px 20px; text-align: center; border: 2px dashed var(--line);
          border-radius: 12px; background: var(--panel); cursor: pointer; color: var(--muted); }
  .drop strong { color: var(--ink); }
  .drop.dragging { border-color: var(--accent); }
  .error { color: var(--bad); }
  .card { margin-top: 24px; padding: 20px; border: 1px solid var(--line); border-radius: 12px; background: var(--panel); }
  .head { display: flex; gap: 16px; align-items: center; }
  canvas { width: 96px; height: 96px; image-rendering: pixelated; border-radius: 8px; border: 1px solid var(--line); }
  h2 { margin: 0; font-size: 20px; }
  h3 { margin: 24px 0 8px; font-size: 15px; }
  .muted { margin: 4px 0 0; color: var(--muted); }
  dl { display: grid; grid-template-columns: max-content 1fr; gap: 6px 16px; margin: 20px 0 0; }
  dt { color: var(--muted); }
  dd { margin: 0; word-break: break-all; }
  .ok { color: var(--ok); } .bad { color: var(--bad); }
  code { font-family: ui-monospace, 'Cascadia Code', monospace; }
  .small { font-size: 12px; }
  table { width: 100%; border-collapse: collapse; font-size: 14px; }
  th, td { text-align: left; padding: 6px 8px; border-bottom: 1px solid var(--line); }
  .num { text-align: right; white-space: nowrap; }
  footer { margin-top: 32px; color: var(--muted); font-size: 13px; text-align: center; }
</style>
