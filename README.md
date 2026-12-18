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

- **Nunca** se suben ROMs, BIOS, CIAs, bases de CIA, recursos `.resx`/`.resources` ni ejecutables (ver `.gitignore`).
- Las bases de CIA y las bases de datos se extraen al compilar desde el `.exe` original de la beta 27.
- Ningún dato personal (rutas, nombre de equipo, usuario) entra en binarios ni en CIAs.

## Estado

- GBA (Virtual Console, mGBA, gpSP): el motor Rust arma los 7 casos del oráculo **idénticos** a NSUI beta 27
  (`cargo run --release -p nsui-core --example oracle_gba`). Probado en Old 3DS: VC funciona; los forwarders
  de RetroArch con ROMs grandes fallan en Old 3DS (pendiente para R5).
- Sin ctrtool, 3dstool ni makerom: todo se arma en memoria. El ticket es determinista y sin datos de quien lo crea.

## Recursos privados

Las bases de CIA, bases de datos y plantillas salen del `.exe` original y **no van en Git ni en Vercel**.
Viven en una carpeta local (por ejemplo `C:\NSUI-exp\recursos`):

- **Web:** pestaña *Recursos* → elegir la carpeta. Se guarda solo en el navegador (IndexedDB).
- **Línea de comandos:** `--recursos C:\NSUI-exp\recursos`.

## Línea de comandos

```text
nsui-exp gba --rom JUEGO.gba --recursos CARPETA [--metodo vc|mgba|gpsp] [--icono img] [--banner img] ...
nsui-exp info ARCHIVO.cia
nsui-exp vista ARCHIVO.cia CARPETA
```

El `.exe` de Windows lo compila GitHub Actions (`.github/workflows/windows-cli.yml`).

## Compilar la referencia C#

```bash
scripts/build-reference.sh "/ruta/New Super Ultimate Injector for 3DS.exe"   # el .exe original beta 27
```

Requiere dotnet SDK 8 y mono-devel (ensamblados de referencia .NET 4.8). La compilación es reproducible.
