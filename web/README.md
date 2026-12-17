# web — interfaz NSUI-Exp (Svelte 5 + Vite+)

El motor Rust se compila a WebAssembly con `scripts/build-wasm.sh` y su salida
(`src/lib/engine/`) se guarda en Git, así Vercel solo compila la interfaz.

```bash
npm install
npm run dev      # desarrollo (vp dev)
npm run build    # producción en dist/ (vp build)
```

Vercel: proyecto con **Root Directory = `web`**; la configuración está en `vercel.json`.
