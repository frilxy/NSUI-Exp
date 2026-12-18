# NSUI-Exp

Reescritura privada del **New Super Ultimate Injector for 3DS** (NSUI beta 27, de Asdolo) en Rust,
con versión web (WebAssembly) y de escritorio (Tauri 2). Uso personal.

Documento de diseño: ver [`docs/DESIGN.md`](docs/DESIGN.md).

## Estructura

| Carpeta | Contenido | Fase |
| --- | --- | --- |
| `reference/csharp/` | NSUI beta 27 descompilado + arreglos "exp" (C#, .NET 4.8). Es el **oráculo**. | R0 |
| `oracle/` | Casos de prueba y hashes esperados generados con la referencia | R0 |
| `crates/nsui-formats` | Formatos de 3DS: CIA, NCCH, ExeFS, RomFS, SMDH, LZ11, texturas, banner | R1 |
| `crates/nsui-core` | Motor: bases, GBA (VC/mGBA/gpSP), ícono, banner 3D, guardado, RetroArch | R1 |
| `crates/nsui-cli` | `nsui-exp`, línea de comandos | R2 |
| `crates/nsui-wasm` | Puente WebAssembly para la web | R3 |
| `web/` | Interfaz Svelte 5 + Vite+, motor en WebAssembly | R3 |
| `desktop/` | App Tauri 2 con la misma interfaz | R4 |
| `tools/` | Utilidades: extractor de recursos del .exe, descompilador | R0 |
| `scripts/` | Scripts de compilación | R0 |

## Reglas del repositorio

- **Nunca** se suben ROMs, BIOS, CIAs ni ejecutables (ver `.gitignore`).
- Las bases de CIA, bases de datos y plantillas de NSUI beta 27 están en `recursos/` (repositorio privado).
- Ningún dato personal (rutas, nombre de equipo, usuario) entra en binarios ni en CIAs.

## Estado

- GBA (Virtual Console, mGBA, gpSP): el motor Rust arma los 7 casos del oráculo **idénticos** a NSUI beta 27
  (`cargo run --release -p nsui-core --example oracle_gba`). Probado en Old 3DS: VC funciona; los forwarders
  de RetroArch con ROMs grandes fallan en Old 3DS (pendiente para R5).
- Sin ctrtool, 3dstool ni makerom: todo se arma en memoria. El ticket es determinista y sin datos de quien lo crea.

## Recursos

Las bases de CIA, bases de datos y plantillas de NSUI están en `recursos/` (con `manifest.json`).

- **Web:** el sitio descarga solo los recursos de la consola que se usa y los guarda en el navegador.
- **Línea de comandos:** `--recursos recursos` (o cualquier carpeta con esos archivos).

## Línea de comandos

```text
nsui-exp crear --rom JUEGO --recursos recursos [--metodo ID] [--icono img] [--banner img] ...
nsui-exp info ARCHIVO.cia
nsui-exp vista ARCHIVO.cia CARPETA
```

El `.exe` de Windows lo compila GitHub Actions (`.github/workflows/windows-cli.yml`).

## Compilar la referencia C#

```bash
scripts/build-reference.sh "/ruta/New Super Ultimate Injector for 3DS.exe"   # el .exe original beta 27
```

Requiere dotnet SDK 8 y mono-devel (ensamblados de referencia .NET 4.8). La compilación es reproducible.
