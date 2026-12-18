<script>
  import { estado, obtenerMotor } from './lib/motor.svelte.js';
  import CrearGba from './components/CrearGba.svelte';
  import Recursos from './components/Recursos.svelte';
  import Inspector from './components/Inspector.svelte';

  let pestaña = $state('gba');
  obtenerMotor().then(() => {
    if (estado.faltan.length) pestaña = 'recursos';
  });
</script>

<main>
  <header>
    <h1>NSUI-Exp</h1>
    <p class="sub">Inyector de 3DS · motor Rust {estado.version ? 'v' + estado.version : ''} en WebAssembly</p>
  </header>

  <nav>
    <button class:activa={pestaña === 'gba'} onclick={() => (pestaña = 'gba')}>Crear CIA (GBA)</button>
    <button class:activa={pestaña === 'recursos'} onclick={() => (pestaña = 'recursos')}>
      Recursos {estado.listo ? (estado.faltan.length ? '⚠' : '✓') : ''}
    </button>
    <button class:activa={pestaña === 'inspector'} onclick={() => (pestaña = 'inspector')}>Inspeccionar CIA</button>
  </nav>

  {#if estado.error}
    <p class="error">No se pudo cargar el motor: {estado.error}</p>
  {:else if !estado.listo}
    <p class="muted">Cargando el motor…</p>
  {/if}

  <div hidden={pestaña !== 'gba'}><CrearGba irARecursos={() => (pestaña = 'recursos')} /></div>
  <div hidden={pestaña !== 'recursos'}><Recursos /></div>
  <div hidden={pestaña !== 'inspector'}><Inspector /></div>

  <footer>Todo se procesa en tu navegador: las ROMs, los recursos y los CIAs no se suben a ningún servidor.</footer>
</main>

<style>
  main { max-width: 980px; margin: 0 auto; padding: 32px 20px 48px; }
  h1 { margin: 0; font-size: 28px; letter-spacing: -0.02em; }
  h1::first-letter { color: var(--accent); }
  .sub { margin: 4px 0 20px; color: var(--muted); }
  nav { display: flex; gap: 6px; margin-bottom: 20px; border-bottom: 1px solid var(--line); }
  nav button { background: none; border: none; border-bottom: 2px solid transparent; border-radius: 0; color: var(--muted);
               padding: 10px 14px; font-size: 15px; }
  nav button.activa { color: var(--ink); border-bottom-color: var(--accent); }
  footer { margin-top: 32px; color: var(--muted); font-size: 13px; text-align: center; }
</style>
