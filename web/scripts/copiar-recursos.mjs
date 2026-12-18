// Copia ../recursos al sitio publicado (dist/recursos) después de compilar.
import fs from 'node:fs';
import path from 'node:path';
import { fileURLToPath } from 'node:url';

const raiz = path.resolve(path.dirname(fileURLToPath(import.meta.url)), '..');
const origen = path.join(raiz, '..', 'recursos');
const destino = path.join(raiz, 'dist', 'recursos');

if (!fs.existsSync(path.join(origen, 'manifest.json'))) {
  console.log('Sin carpeta recursos/: el sitio pedirá elegirla a mano.');
  process.exit(0);
}
fs.mkdirSync(destino, { recursive: true });
let n = 0, bytes = 0;
for (const f of fs.readdirSync(origen)) {
  if (f === 'LEEME.txt') continue;
  fs.copyFileSync(path.join(origen, f), path.join(destino, f));
  n++;
  bytes += fs.statSync(path.join(origen, f)).size;
}
console.log(`Recursos copiados al sitio: ${n} archivos, ${(bytes / 1048576).toFixed(1)} MB`);
