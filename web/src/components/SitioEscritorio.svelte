<script>
  // Escritorio: de dónde bajar los recursos (tu sitio de Vercel, que pide contraseña).
  import { invocar } from '../lib/escritorio.js';
  import { reiniciarManifiesto, sitioTraeRecursos } from '../lib/motor.svelte.js';

  let { alListo = () => {} } = $props();

  let url = $state('');
  let usuario = $state('');
  let clave = $state('');
  let configurado = $state(false);
  let editando = $state(false);
  let mensaje = $state('');
  let probando = $state(false);
  let locales = $state(false);

  $effect(() => {
    invocar('recursos_locales').then((v) => (locales = v));
    invocar('sitio_config').then((c) => {
      url = c.url;
      usuario = c.usuario;
      configurado = c.configurado;
      editando = false;
    });
  });

  async function guardar(e) {
    e.preventDefault();
    probando = true;
    mensaje = '';
    try {
      await invocar('configurar_sitio', { url, usuario, clave });
      clave = '';
      configurado = true;
      editando = false;
      reiniciarManifiesto();
      mensaje = (await sitioTraeRecursos()) ? 'Conectado. Los recursos se bajan solos al crear cada CIA.' : 'Conectado, pero el sitio no tiene recursos.';
      alListo();
    } catch (err) {
      mensaje = String(err);
    } finally {
      probando = false;
    }
  }
</script>

<div class="card">
  <h3>Recursos de la versión de escritorio</h3>
  <p class={locales ? 'ok' : 'error'}>
    {locales ? '✓ Este programa trae sus recursos (carpeta «recursos» junto a NSUI-Exp.exe). No necesita internet.'
      : '⚠ No encontré la carpeta «recursos» junto a NSUI-Exp.exe. Descomprime el .zip completo, o conecta tu sitio abajo.'}
  </p>
  {#if !editando}
    <p class="muted">Opcional: tu sitio privado se usa solo si a la carpeta le falta algún recurso.
      {#if configurado}Conectado a <b>{url}</b> como <b>{usuario}</b>.{/if}
      <button class="enlace" onclick={() => (editando = true)}>{configurado ? 'Cambiar' : 'Conectar sitio'}</button></p>
  {/if}
  {#if editando}
    <p class="muted">La app de escritorio baja los recursos (bases, bancos de datos, plantillas) de tu sitio privado. Escribe la misma dirección,
      usuario y contraseña que usas en el navegador. Se guardan solo en esta computadora.</p>
    <form onsubmit={guardar}>
      <label>Dirección <input bind:value={url} required placeholder="https://nsui-exp-web.vercel.app" /></label>
      <label>Usuario <input bind:value={usuario} required autocomplete="username" /></label>
      <label>Contraseña <input type="password" bind:value={clave} required autocomplete="current-password" /></label>
      <div class="botones">
        <button class="principal" disabled={probando}>{probando ? 'Probando…' : 'Conectar'}</button>
        <button type="button" onclick={() => (editando = false)}>Cancelar</button>
      </div>
    </form>
  {/if}
  {#if mensaje}<p class:error={!configurado}>{mensaje}</p>{/if}
</div>

<style>
  h3 { margin: 0 0 8px; }
  form { display: grid; gap: 10px; max-width: 460px; }
  label { display: flex; flex-direction: column; gap: 4px; font-size: 13px; color: var(--muted); }
  input { font: inherit; color: var(--ink); background: var(--bg); border: 1px solid var(--line); border-radius: 6px; padding: 7px 9px; }
  .botones { display: flex; gap: 8px; }
</style>
