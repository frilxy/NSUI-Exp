# NSUI-Exp

> Documentación original en español del proyecto upstream. La versión en chino
> (fork con soporte de chino simplificado) está en [`README.md`](README.md).

Reescritura privada del **New Super Ultimate Injector for 3DS** (NSUI beta 27, de Asdolo) en Rust,
con versión web (WebAssembly) y de escritorio (Tauri 2). Uso personal.

Documento de diseño: ver [`docs/DESIGN.md`](docs/DESIGN.md).

## Estructura

| Carpeta | Contenido | Fase |
| --- | --- | --- |
| `reference/csharp/` | NSUI beta 27 descompilado + arreglos "exp" (C#, .NET 4.8). Es el **oráculo**. | R0 |
| `oracle/` | Casos de prueba y hashes esperados generados con la referencia | R0 |
| `crates/nsui-formats` | Formatos de 3DS: CIA, NCCH, ExeFS, RomFS, SMDH, LZ11, texturas, banner | R1 |
| `crates/nsui-core` | Motor: bases, VC de todas las consolas, RetroArch, VirtuaNES, Snes9x, ícono, banners | R1–R5 |
| `crates/nsui-neo3ds` | Convertidor de Neo Geo para el motor neo3ds (port de [zzcx88/neo3ds](https://github.com/zzcx88/neo3ds), **GPL-2.0, solo uso no comercial**) | R5 |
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

- GBA (Virtual Console, mGBA, gpSP): los 7 casos del oráculo salen **idénticos** a NSUI beta 27
  (`cargo run --release -p nsui-core --example oracle_gba`). Probado en Old 3DS.
- GB, GBC, NES, FDS y SNES: Virtual Console (todas sus variantes), VirtuaNES, Snes9x para Old 3DS y
  forwarders de RetroArch, con las opciones de NSUI (paletas, bordes, botones, opciones del emulador,
  recorte, pantalla inferior, parches IPS/VC, BIOS). Mega Drive: PicoDrive y Genesis Plus GX.
  `cargo run --release -p nsui-core --example todas` arma los 30 métodos.
- Descarga Simple (Download Play) de la VC de NES/FDS y vista previa 3D del banner como NSUI.
- Parches de suspensión/reinicio de GBA: port de [gba-sleephack](https://github.com/asdolo/gba-sleephack)
  de Asdolo, idéntico byte por byte a su herramienta (15/15 casos).
- Game Gear y TurboGrafx-16 / PC Engine con Virtual Console (bases de los inyectores de Asdolo de 2016, convertidas a CIA sin ExInjector). En prueba.
- Biblioteca de proyectos (diseño de Figma): proyectos guardados en el navegador, generar CIAs en lote, exportar/importar `.nsuiproj`.
- Arcade: CPS1, CPS2 y Neo Geo con FB Alpha, y Neo Geo con **neo3ds** 1.5.0 (adicional, recomendado en Old 3DS). La base `base_cia_arcade_neo3ds`
  lleva el `engine.elf` oficial sin cambios; `db_neo3ds` es su lista de romsets. En prueba.
- Pendiente: instalar por red (versión de escritorio), Sitio web, Video y PS1.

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
