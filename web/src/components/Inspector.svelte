<script>
  import { obtenerMotor, inspect_cia, cia_icon_rgba } from '../lib/motor.svelte.js';
  import { tam } from '../lib/util.js';
  import { t, trMensaje } from '../lib/i18n.svelte.js';

  let busy = $state(false);
  let dragging = $state(false);
  let error = $state('');
  let info = $state(null);
  let fileName = $state('');
  let canvas = $state();

  async function open(file) {
    if (!file) return;
    await obtenerMotor();
    busy = true; error = ''; info = null; fileName = file.name;
    try {
      const bytes = new Uint8Array(await file.arrayBuffer());
      info = JSON.parse(inspect_cia(bytes));
      const rgba = cia_icon_rgba(bytes);
      queueMicrotask(() => {
        if (canvas && rgba.length === 48 * 48 * 4)
          canvas.getContext('2d').putImageData(new ImageData(new Uint8ClampedArray(rgba), 48, 48), 0, 0);
      });
    } catch (e) {
      error = trMensaje(e?.message ?? e);
    } finally {
      busy = false;
    }
  }
</script>

<label class="drop" class:dragging
  ondragover={(e) => { e.preventDefault(); dragging = true; }}
  ondragleave={() => (dragging = false)}
  ondrop={(e) => { e.preventDefault(); dragging = false; open(e.dataTransfer?.files?.[0]); }}>
  <input type="file" accept=".cia" onchange={(e) => open(e.currentTarget.files?.[0])} hidden />
  {#if busy}{t('Leyendo {nombre}…', { nombre: fileName })}{:else}<strong>{t('Arrastra un archivo .cia aquí')}</strong> {t('o haz clic para elegirlo')}{/if}
</label>

{#if error}<p class="error">{t('No se pudo leer {nombre}: {error}', { nombre: fileName, error })}</p>{/if}

{#if info}
  <section class="card">
    <div class="head">
      <canvas bind:this={canvas} width="48" height="48" aria-label={t('Ícono del CIA')}></canvas>
      <div>
        <h2>{info.title.long || info.title.short || t('Sin título')}</h2>
        <p class="muted">{info.title.publisher}</p>
      </div>
    </div>
    <dl>
      <dt>{t('Archivo')}</dt><dd>{fileName} · {tam(info.size)}</dd>
      <dt>Title ID</dt><dd><code>{info.title_id}</code></dd>
      <dt>{t('Código de producto')}</dt><dd><code>{info.product_code}</code></dd>
      <dt>{t('Contenidos')}</dt><dd>{info.contents} · {t('versión')} {info.title_version}</dd>
      <dt>{t('Verificación TMD')}</dt>
      <dd class={info.tmd_hash_ok ? 'ok' : 'bad'}>{info.tmd_hash_ok ? t('Correcta (SHA-256 coincide)') : t('Hash incorrecto')}</dd>
      <dt>SHA-256</dt><dd><code class="small">{info.sha256}</code></dd>
    </dl>
    <h3>{t('Archivos ({n})', { n: info.files.length })}</h3>
    <table>
      <thead><tr><th>{t('Área')}</th><th>{t('Ruta')}</th><th class="num">{t('Tamaño')}</th></tr></thead>
      <tbody>
        {#each info.files as f}<tr><td>{f.area}</td><td><code>{f.path}</code></td><td class="num">{tam(f.size)}</td></tr>{/each}
      </tbody>
    </table>
  </section>
{/if}

<style>
  .head { display: flex; gap: 16px; align-items: center; }
  canvas { width: 96px; height: 96px; image-rendering: pixelated; border-radius: 8px; border: 1px solid var(--line); }
  h2 { margin: 0; font-size: 20px; }
  h3 { margin: 24px 0 8px; font-size: 15px; }
  dl { display: grid; grid-template-columns: max-content 1fr; gap: 6px 16px; margin: 20px 0 0; }
  dt { color: var(--muted); }
  dd { margin: 0; word-break: break-all; }
  .small { font-size: 12px; }
  table { width: 100%; border-collapse: collapse; font-size: 14px; }
  th, td { text-align: left; padding: 6px 8px; border-bottom: 1px solid var(--line); }
  .num { text-align: right; white-space: nowrap; }
</style>
