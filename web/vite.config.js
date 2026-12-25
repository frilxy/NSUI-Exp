import { defineConfig } from 'vite';
import { svelte } from '@sveltejs/vite-plugin-svelte';

export default defineConfig({
  plugins: [svelte()],
  build: { target: 'es2022', sourcemap: false },
  // La fuente CJK para el pie del banner vive en ../assets/fonts.
  server: { fs: { allow: ['..'] } },
});
