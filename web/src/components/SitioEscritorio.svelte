<script>
  // Escritorio: de dónde bajar los recursos (tu sitio de Vercel, que pide contraseña).
  import { invocar } from '../lib/escritorio.js';
  import { reiniciarManifiesto, sitioTraeRecursos } from '../lib/motor.svelte.js';
  import { t, trMensaje } from '../lib/i18n.svelte.js';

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
      mensaje = (await sitioTraeRecursos()) ? t('Conectado. Los recursos se bajan solos al crear cada CIA.') : t('Conectado, pero el sitio no tiene recursos.');
      alListo();
    } catch (err) {
      mensaje = trMensaje(err);
    } finally {
      probando = false;
    }
  }
</script>

<div class="card">
  <h3>{t('Recursos de la versión de escritorio')}</h3>
  <p class={locales ? 'ok' : 'error'}>
    {locales ? t('✓ Este programa trae sus recursos (carpeta «recursos» junto a NSUI-Exp.exe). No necesita internet.')
      : t('⚠ No encontré la carpeta «recursos» junto a NSUI-Exp.exe. Descomprime el .zip completo, o conecta tu sitio abajo.')}
  </p>
  {#if !editando}
    <p class="muted">{t('Opcional: tu sitio privado se usa solo si a la carpeta le falta algún recurso.')}
      {#if configurado}{t('Conectado a {url} como {usuario}.', { url, usuario })}{/if}
      <button class="enlace" onclick={() => (editando = true)}>{configurado ? t('Cambiar') : t('Conectar sitio')}</button></p>
  {/if}
  {#if editando}
    <p class="muted">{t('La app de escritorio baja los recursos (bases, bancos de datos, plantillas) de tu sitio privado. Escribe la misma dirección, usuario y contraseña que usas en el navegador. Se guardan solo en esta computadora.')}</p>
    <form onsubmit={guardar}>
      <label>{t('Dirección')} <input bind:value={url} required placeholder="https://nsui-exp-web.vercel.app" /></label>
      <label>{t('Usuario')} <input bind:value={usuario} required autocomplete="username" /></label>
      <label>{t('Contraseña')} <input type="password" bind:value={clave} required autocomplete="current-password" /></label>
      <div class="botones">
        <button class="principal" disabled={probando}>{probando ? t('Probando…') : t('Conectar')}</button>
        <button type="button" onclick={() => (editando = false)}>{t('Cancelar')}</button>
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
