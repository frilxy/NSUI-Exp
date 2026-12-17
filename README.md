# NSUI-Exp

Reescritura privada del **New Super Ultimate Injector for 3DS** (NSUI beta 27, de Asdolo) en Rust,
con versión web (WebAssembly) y de escritorio (Tauri 2). Uso personal.

Documento de diseño: ver [`docs/DESIGN.md`](docs/DESIGN.md).

## Estructura

| Carpeta | Contenido | Fase |
| --- | --- | --- |
| `reference/csharp/` | NSUI beta 27 descompilado + arreglos "exp" (C#, .NET 4.8). Es el **oráculo**. | R0 |
| `oracle/` | Casos de prueba y hashes esperados generados con la referencia | R0 |
| `crates/` | `nsui-core` en Rust: formats, image, inject, db, project | R1 |
| `web/` | Interfaz Svelte 5 + Vite+, motor en WebAssembly | R3 |
| `desktop/` | App Tauri 2 con la misma interfaz | R4 |
| `tools/` | Utilidades: extractor de recursos del .exe, descompilador | R0 |
| `scripts/` | Scripts de compilación | R0 |

## Reglas del repositorio

- **Nunca** se suben ROMs, BIOS, CIAs, bases de CIA, recursos `.resx`/`.resources` ni ejecutables (ver `.gitignore`).
- Las bases de CIA y las bases de datos se extraen al compilar desde el `.exe` original de la beta 27.
- Ningún dato personal (rutas, nombre de equipo, usuario) entra en binarios ni en CIAs.

## Compilar la referencia C#

```bash
scripts/build-reference.sh "/ruta/New Super Ultimate Injector for 3DS.exe"   # el .exe original beta 27
```

Requiere dotnet SDK 8 y mono-devel (ensamblados de referencia .NET 4.8). La compilación es reproducible.
