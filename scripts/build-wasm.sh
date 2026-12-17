#!/usr/bin/env bash
# Compila nsui-wasm a WebAssembly y genera el puente JS en web/src/lib/engine/.
# El resultado se guarda en Git para que Vercel solo tenga que compilar la interfaz.
set -euo pipefail
ROOT="$(cd "$(dirname "$0")/.." && pwd)"
CARGO="${CARGO:-cargo}"
"$CARGO" build --release --target wasm32-unknown-unknown -p nsui-wasm --manifest-path "$ROOT/Cargo.toml"
OUT="$ROOT/web/src/lib/engine"
mkdir -p "$OUT"
wasm-bindgen --target web --out-dir "$OUT" --out-name nsui_engine \
  "$ROOT/target/wasm32-unknown-unknown/release/nsui_wasm.wasm"
ls -la "$OUT"
