// Tarjetas de la biblioteca (diseño de Figma): consola del motor, nombre, color y logo.
import { localeFecha, t } from './i18n.svelte.js';

export const PLATAFORMAS = [
  { id: 'nes', nombre: 'NES - Famicom', color: '#EF1022' },
  { id: 'fds', nombre: 'Famicom Disk System', color: '#C1173C' },
  { id: 'snes', nombre: 'SNES - Super Famicom', color: '#5F36C3' },
  { id: 'ps1', nombre: 'PS1 - PlayStation', color: '#4E90A6' },
  { id: 'gb', nombre: 'Game Boy', color: '#6FB401' },
  { id: 'gbc', nombre: 'Game Boy Color', color: '#F2681F' },
  { id: 'gba', nombre: 'Game Boy Advance', color: '#4120AB' },
  { id: 'gen', nombre: 'Sega Genesis - Mega Drive', color: '#124EB0' },
  { id: 'gg', nombre: 'Game Gear', color: '#007F86' },
  { id: 'pce', nombre: 'PC Engine - TurboGrafx-16', color: '#CE110C' },
  { id: 'web', nombre: 'Sitio web', color: '#0CB880' },
  { id: 'arcade', nombre: 'Arcade (CPS1, CPS2, Neo Geo)', color: '#C2610C' },
  { id: 'video', nombre: 'Video', color: '#DE287B', pronto: true },
];

export const plataforma = (id) => PLATAFORMAS.find((p) => p.id === id);
export const logo = (id) => `/plataformas/${id}.png`;

const CLAVE = (id) => `nsui-metodo-${id}`;
export function metodoPredeterminado(id) {
  try {
    return localStorage.getItem(CLAVE(id)) || '';
  } catch {
    return '';
  }
}
export function fijarMetodoPredeterminado(id, metodo) {
  try {
    if (metodo) localStorage.setItem(CLAVE(id), metodo);
    else localStorage.removeItem(CLAVE(id));
  } catch {
    // sin localStorage
  }
}

export function fecha(ms) {
  if (!ms) return '—';
  const d = new Date(ms);
  const hoy = new Date();
  const hora = d.toLocaleTimeString(localeFecha(), { hour: '2-digit', minute: '2-digit' });
  if (d.toDateString() === hoy.toDateString()) return t('Hoy, {hora}', { hora });
  const dia = d.toLocaleDateString(localeFecha(), { day: 'numeric', month: 'short', year: 'numeric' });
  return t('{fecha}, {hora}', { fecha: dia, hora });
}
