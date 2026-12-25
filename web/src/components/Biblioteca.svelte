<script>
  // Pantalla principal: «Biblioteca de proyectos» (diseño de Figma).
  import { lista, contar } from '../lib/proyectos.svelte.js';
  import { PLATAFORMAS, logo, metodoPredeterminado, fijarMetodoPredeterminado } from '../lib/plataformas.js';
  import { consola } from '../lib/motor.svelte.js';
  import { t } from '../lib/i18n.svelte.js';
  import BarraAcciones from './BarraAcciones.svelte';
  import TablaProyectos from './TablaProyectos.svelte';

  let { ir, nuevoDesdeRom } = $props();

  let busqueda = $state('');
  let opciones = $state(null); // id de la consola con el menú de opciones abierto
  let pronto = $state('');
  let arrastrando = $state(false);

  const plano = (texto) => (texto || '').toLowerCase().normalize('NFD').replace(/[\u0300-\u036f]/g, '');
  const resultados = $derived(
    busqueda.trim()
      ? lista.proyectos.filter((p) => plano(p.nombre + ' ' + p.romNombre).includes(plano(busqueda.trim())))
      : [],
  );
  const idsVisibles = $derived(busqueda.trim() ? resultados.map((p) => p.id) : lista.proyectos.map((p) => p.id));

  function entrar(p) {
    if (p.pronto) {
      pronto = p.nombre;
      setTimeout(() => (pronto = ''), 2500);
      return;
    }
    ir(`#/consola/${p.id}`);
  }
</script>

<svelte:window onclick={() => (opciones = null)} />

<div class="pantalla" class:arrastrando role="region" aria-label={t('Biblioteca de proyectos')}
  ondragover={(e) => { e.preventDefault(); arrastrando = true; }}
  ondragleave={(e) => { if (e.currentTarget === e.target) arrastrando = false; }}
  ondrop={(e) => { e.preventDefault(); arrastrando = false; const f = e.dataTransfer?.files?.[0]; if (f) nuevoDesdeRom(f); }}>
  <div class="biblioteca-y-acciones">
    <div class="titulo-y-busqueda">
      <h1>{t('Biblioteca de proyectos')}</h1>
      <label class="busqueda">{t('Buscar:')}
        <input type="search" bind:value={busqueda} placeholder={t('Nombre del juego')} />
      </label>
    </div>
    <BarraAcciones ids={idsVisibles} />
  </div>

  {#if busqueda.trim()}
    <div class="resultados">
      <TablaProyectos proyectos={resultados} mostrarConsola abrir={(p) => ir(`#/proyecto/${p.id}`)}>
        {#snippet vacio()}<p class="nada">{t('Ningún proyecto coincide con «{busqueda}».', { busqueda })}</p>{/snippet}
      </TablaProyectos>
    </div>
  {:else}
    <label class="soltar" class:activo={arrastrando}>
      <svg viewBox="0 0 24 24" width="22" height="22" aria-hidden="true"><path d="M12 15V4m0 0L8 8m4-4 4 4M5 15v3a2 2 0 0 0 2 2h10a2 2 0 0 0 2-2v-3" stroke="currentColor" stroke-width="1.6" fill="none" stroke-linecap="round" stroke-linejoin="round"/></svg>
      <span><b>{t('Arrastra una ROM aquí')}</b> {t('o haz clic para elegirla: se crea el proyecto en su consola automáticamente.')}</span>
      <input type="file" hidden onchange={(e) => { const f = e.currentTarget.files?.[0]; e.currentTarget.value = ''; if (f) nuevoDesdeRom(f); }} />
    </label>
    <div class="cuadricula" style:grid-template-rows={`repeat(${Math.ceil(PLATAFORMAS.length / 4)}, minmax(110px, 1fr))`}>
      {#each PLATAFORMAS as p (p.id)}
        {@const n = contar(p.id)}
        {@const nombre = t(p.nombre)}
        <div class="tarjeta" class:pronto={p.pronto} style:background={p.color} role="button" tabindex="0"
          onclick={() => entrar(p)} onkeydown={(e) => e.key === 'Enter' && entrar(p)}>
          <img src={logo(p.id)} alt={t('Logo de {nombre}', { nombre })} />
          <div class="nombre-y-acciones">
            <div class="nombre" class:largo={nombre.length > 20} title={nombre}>{nombre}</div>
            <div class="contador-y-opciones">
              <span class="contador">{p.pronto ? t('Próximamente') : t(n === 1 ? '{n} proyecto' : '{n} proyectos', { n })}</span>
              {#if !p.pronto}
                <button class="engrane" aria-label={t('Opciones de {nombre}', { nombre })} title={t('Opciones')}
                  onclick={(e) => { e.stopPropagation(); opciones = opciones === p.id ? null : p.id; }}>
                  <svg viewBox="0 0 24 20" width="24" height="20" aria-hidden="true"><path d="M17.075 10L18.1192 11.2192L17.7692 12.3858L16.2175 12.8175L15.5875 13.5875L15.465 15.1917L14.3859 15.7692L12.9917 14.9758L12 15.075L10.7809 16.1192L9.61419 15.7692L9.18253 14.2175L8.41253 13.5875L6.80836 13.465L6.23086 12.3858L7.02419 10.9917L6.92503 10L5.88086 8.78083L6.23086 7.61416L7.78253 7.1825L8.41253 6.4125L8.53503 4.80833L9.61419 4.23083L11.0084 5.02416L12 4.925L13.2192 3.88083L14.3859 4.23083L14.8175 5.7825L15.5875 6.4125L17.1917 6.535L17.7692 7.61416L16.9759 9.00833L17.075 10Z" stroke-width="1.02" stroke-linejoin="round" stroke="white" fill="none"/><circle cx="12" cy="10" r="1.95" stroke="white" stroke-width="1.02" fill="none"/></svg>
                </button>
              {/if}
            </div>
          </div>
          {#if opciones === p.id}
            {@const c = consola(p.id)}
            <div class="menu-opciones" role="dialog" aria-label={t('Opciones de {nombre}', { nombre })} tabindex="-1"
              onclick={(e) => e.stopPropagation()} onkeydown={(e) => e.key === 'Escape' && (opciones = null)}>
              <label>{t('Método para proyectos nuevos')}
                <select value={metodoPredeterminado(p.id)} onchange={(e) => fijarMetodoPredeterminado(p.id, e.currentTarget.value)}>
                  <option value="">{t('El recomendado')}</option>
                  {#each c?.methods ?? [] as m (m.id)}<option value={m.id}>{t(m.name)}</option>{/each}
                </select>
              </label>
              <label class="boton-archivo">{t('Nuevo proyecto desde ROM…')}
                <input type="file" hidden accept={(c?.extensions ?? []).map((x) => '.' + x).join(',')}
                  onchange={(e) => { const f = e.currentTarget.files?.[0]; if (f) nuevoDesdeRom(f); }} />
              </label>
            </div>
          {/if}
        </div>
      {/each}
    </div>
  {/if}

  {#if pronto}<div class="toast">{t('{nombre}: próximamente.', { nombre: t(pronto) })}</div>{/if}
</div>

<style>
  .pantalla { height: 100%; overflow: auto; display: flex; flex-direction: column; }

  .biblioteca-y-acciones { padding: 10px 0 8px; background: var(--cabecera); border-bottom: 1px solid #2B2B2F; display: flex; flex-direction: column; gap: 10px; }
  .titulo-y-busqueda { display: flex; justify-content: space-between; align-items: center; padding: 0 18px 0 17px; gap: 16px; flex-wrap: wrap; }
  h1 { margin: 0; font-size: 23px; line-height: 31px; font-weight: 700; }
  .busqueda { display: flex; align-items: center; gap: 11px; color: var(--muted); font-size: 16px; }
  .busqueda input { width: 220px; height: 24px; background: #222224; border-radius: 4px; border: 1px #343437 solid; color: var(--ink);
                    padding: 0 8px; font: inherit; font-size: 13px; }
  .soltar { margin: 14px 18px 0 17px; display: flex; align-items: center; justify-content: center; gap: 12px; padding: 14px;
            border: 2px dashed var(--line2); border-radius: 10px; color: var(--muted); font-size: 13px; cursor: pointer; background: #161618; }
  .soltar b { color: var(--ink); }
  .soltar:hover, .soltar.activo { border-color: var(--accent); color: var(--ink); background: #1d1517; }
  /* Siempre 4 por fila; las filas se reparten el alto de la ventana. */
  .cuadricula { flex: 1; min-height: 0; display: grid; grid-template-columns: repeat(4, minmax(0, 1fr));
                gap: 14px; padding: 14px 18px 16px 17px; }
  .tarjeta { position: relative; min-height: 0; overflow: hidden; padding: 18px 14px 10px; border-radius: 13px; display: flex; flex-direction: column;
             align-items: center; gap: 8px; cursor: pointer; transition: transform 0.12s, filter 0.12s; outline: none; }
  .tarjeta:hover, .tarjeta:focus-visible { transform: translateY(-2px); filter: brightness(1.08); }
  .tarjeta:focus-visible { box-shadow: 0 0 0 2px var(--ink); }
  .tarjeta.pronto { filter: saturate(0.55) brightness(0.8); }
  .tarjeta.pronto:hover { filter: saturate(0.65) brightness(0.88); }
  .tarjeta img { flex: 1; min-height: 0; width: 206px; max-width: 100%; max-height: 108px; object-fit: contain; }
  .nombre-y-acciones { align-self: stretch; display: flex; flex-direction: column; gap: 4px; }
  .nombre { color: white; font-size: 15px; font-weight: 700; line-height: 22px; text-transform: uppercase;
            white-space: nowrap; overflow: hidden; text-overflow: ellipsis; }
  .nombre.largo { font-size: 12.5px; }
  .contador-y-opciones { display: flex; justify-content: space-between; align-items: center; }
  .contador { padding: 3px 7px; background: rgba(18, 13, 32, 0.29); border-radius: 10px; font-size: 11px; line-height: 14px; color: white; }
  .engrane { padding: 0; border: none; border-radius: 4px; background: rgba(18, 10, 33, 0.35); line-height: 0; }
  .engrane:hover:not(:disabled) { background: rgba(18, 10, 33, 0.6); }
  .menu-opciones { position: absolute; right: 8px; bottom: 40px; z-index: 5; width: 250px; padding: 12px; border-radius: 9px;
                   background: var(--panel2); border: 1px solid var(--line); box-shadow: 0 10px 30px #0008; display: flex;
                   flex-direction: column; gap: 10px; cursor: default; font-size: 12px; color: var(--muted); }
  .menu-opciones label { display: flex; flex-direction: column; gap: 4px; }
  .menu-opciones select { font: inherit; color: var(--ink); background: var(--bg); border: 1px solid var(--line); border-radius: 5px; padding: 4px; }
  .boton-archivo { cursor: pointer; text-align: center; padding: 6px; border-radius: 5px; border: 1px solid var(--line); background: var(--boton);
                   color: var(--ink); }
  .resultados { flex: 1; display: flex; padding: 16px 18px 20px 17px; }
  .nada { padding: 40px; text-align: center; color: var(--muted); }
  .toast { position: fixed; bottom: 46px; left: 50%; transform: translateX(-50%); padding: 10px 16px; border-radius: 8px;
           background: var(--panel2); border: 1px solid var(--line); font-size: 13px; }
</style>
