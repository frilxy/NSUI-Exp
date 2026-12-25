<script>
  // «Instalar en 3DS» (escritorio): genera los CIAs, los sirve desde esta PC y FBI los descarga.
  import { lista, leerDatos, marcar } from '../lib/proyectos.svelte.js';
  import { generarCia } from '../lib/generar.js';
  import { invocar } from '../lib/escritorio.js';
  import { tam } from '../lib/util.js';
  import { t, trMensaje } from '../lib/i18n.svelte.js';

  let { ids, cerrar } = $props();

  let modo = $state('ip');
  let ip = $state(leerIp());
  let fase = $state('generando'); // generando | listo | enviando | error
  let mensaje = $state('');
  let inicio = $state(null); // {urls, ip_pc, qr_svg}
  let avance = $state(null);
  let reloj;

  function leerIp() {
    try {
      return localStorage.getItem('nsui-ip-3ds') || '';
    } catch {
      return '';
    }
  }

  async function preparar() {
    try {
      await invocar('envio_nuevo');
      const ps = lista.proyectos.filter((p) => ids.includes(p.id));
      for (const [i, p] of ps.entries()) {
        mensaje = t('Generando {i} de {n}: {nombre}…', { i: i + 1, n: ps.length, nombre: p.nombre });
        const d = await leerDatos(p.id);
        const { cia, nombre } = await generarCia(d);
        await invocar('envio_agregar', cia, { headers: { nombre: encodeURIComponent(nombre) } });
        marcar(p.id, { ciaFecha: Date.now() });
      }
      inicio = await invocar('envio_iniciar', { ip_3ds: ip });
      fase = 'listo';
      mensaje = '';
      reloj = setInterval(async () => (avance = await invocar('envio_estado')), 700);
    } catch (e) {
      fase = 'error';
      mensaje = trMensaje(e?.message ?? e);
    }
  }

  async function enviar(e) {
    e.preventDefault();
    try {
      localStorage.setItem('nsui-ip-3ds', ip.trim());
    } catch {
      // sin localStorage
    }
    try {
      fase = 'enviando';
      mensaje = t('Conectando con FBI…');
      inicio = await invocar('envio_iniciar', { ip_3ds: ip.trim() });
      await invocar('envio_fbi', { ip_3ds: ip.trim(), urls: inicio.urls });
      mensaje = t('La 3DS está descargando e instalando…');
    } catch (err) {
      fase = 'listo';
      mensaje = trMensaje(err);
    }
  }

  function salir() {
    clearInterval(reloj);
    invocar('envio_detener').catch(() => {});
    cerrar();
  }

  $effect(() => {
    preparar();
    return () => clearInterval(reloj);
  });

  const total = $derived(avance?.archivos?.reduce((s, a) => s + a[1], 0) ?? 0);
  const hecho = $derived(avance?.archivos?.reduce((s, a) => s + a[2], 0) ?? 0);
  // Listo solo si la 3DS descargó todo; si FBI cerró antes, es un error.
  const terminado = $derived(!!avance && total > 0 && hecho >= total);
  const fallo = $derived(!!avance && avance.fbi_termino && !terminado && fase === 'enviando');
</script>

<div class="fondo" role="presentation">
  <div class="dialogo" role="dialog" aria-label={t('Instalar en 3DS')}>
    <h2>{t('Instalar en 3DS')}</h2>
    {#if fase === 'generando'}
      <p class="muted">{mensaje || t('Preparando…')}</p>
    {:else if fase === 'error'}
      <p class="error">{mensaje}</p>
    {:else}
      <nav class="modos">
        <button class:activo={modo === 'ip'} onclick={() => (modo = 'ip')}>{t('Por IP')}</button>
        <button class:activo={modo === 'qr'} onclick={() => (modo = 'qr')}>{t('Por código QR')}</button>
      </nav>
      {#if modo === 'ip'}
        <ol>
          <li>{@html t('En la 3DS abre <b>FBI → Remote Install → Receive URLs over the network</b>.')}</li>
          <li>{@html t('Escribe aquí la IP que muestra FBI y dale <b>Enviar</b>.')}</li>
        </ol>
        <form onsubmit={enviar}>
          <input bind:value={ip} placeholder="192.168.1.75" inputmode="decimal" />
          <button class="principal" disabled={!ip.trim() || (fase === 'enviando' && !fallo && !terminado)}>{fallo ? t('Reintentar') : t('Enviar')}</button>
        </form>
      {:else}
        <ol>
          <li>{@html t('En la 3DS abre <b>FBI → Remote Install → Scan QR Code</b>.')}</li>
          <li>{t('Apunta la cámara de la 3DS a este código.')}</li>
        </ol>
        <div class="qr">{@html inicio?.qr_svg}</div>
      {/if}
      {#if mensaje && !terminado && !fallo}<p class:error={fase === 'listo'}>{mensaje}</p>{/if}
      {#if avance}
        <ul class="archivos">
          {#each avance.archivos as [nombre, total, e]}
            <li><span>{nombre}</span><progress max={total} value={e}></progress><small>{tam(e)} / {tam(total)}</small></li>
          {/each}
        </ul>
      {/if}
      {#if terminado}<p class="ok">{t('✓ La 3DS descargó todo. Cuando FBI termine de instalar, el juego aparece en el menú HOME.')}</p>{/if}
      {#if fallo}<p class="error">{t('✗ FBI cortó la conexión antes de terminar la descarga. Revisa el mensaje en la 3DS y vuelve a intentar.')}</p>{/if}
      <p class="muted chico">{t('Esta PC ({ip}) y la 3DS deben estar en el mismo Wi-Fi. Si Windows pregunta por el firewall, permite el acceso en redes privadas.', { ip: inicio?.ip_pc })}</p>
    {/if}
    <div class="pie"><button onclick={salir}>{terminado ? t('Cerrar') : t('Cancelar')}</button></div>
  </div>
</div>

<style>
  .fondo { position: fixed; inset: 0; z-index: 40; background: #000a; display: flex; justify-content: center; align-items: center; }
  .dialogo { width: min(520px, 94vw); max-height: 90vh; overflow: auto; padding: 20px 22px; border-radius: 12px; background: var(--panel2);
             border: 1px solid var(--line); font-size: 13px; }
  h2 { margin: 0 0 12px; font-size: 18px; }
  .modos { display: flex; gap: 6px; margin-bottom: 8px; }
  .modos button.activo { background: #34343a; border-color: var(--line2); font-weight: 700; }
  ol { margin: 6px 0 10px; padding-left: 20px; line-height: 1.6; }
  form { display: flex; gap: 8px; }
  input { flex: 1; font: inherit; font-size: 15px; color: var(--ink); background: var(--bg); border: 1px solid var(--line); border-radius: 6px; padding: 7px 10px; }
  .qr { display: flex; justify-content: center; padding: 10px; background: white; border-radius: 8px; width: fit-content; margin: 0 auto; }
  .archivos { list-style: none; padding: 0; margin: 12px 0 0; display: flex; flex-direction: column; gap: 6px; }
  .archivos li { display: grid; grid-template-columns: 1fr 140px 110px; gap: 8px; align-items: center; font-size: 12px; }
  .archivos span { white-space: nowrap; overflow: hidden; text-overflow: ellipsis; }
  .archivos small { color: var(--muted); text-align: right; }
  .chico { font-size: 11.5px; }
  .pie { display: flex; justify-content: flex-end; margin-top: 12px; }
</style>
