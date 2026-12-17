#!/usr/bin/env bash
# Compila la referencia C# (NSUI beta 27 descompilado + arreglos "exp") para .NET Framework 4.8.
# Los recursos (bases de CIA, bases de datos, formularios) NO están en el repositorio:
# se extraen al vuelo del .exe original de la beta 27 que aporta el usuario.
#
# Uso: scripts/build-reference.sh "/ruta/New Super Ultimate Injector for 3DS.exe" [carpeta_salida]
# Requisitos (Linux): dotnet SDK 8, mono-devel (ensamblados de referencia 4.8).
set -euo pipefail
ORIG="$(realpath "$1")"
ROOT="$(cd "$(dirname "$0")/.." && pwd)"
OUT="$(realpath -m "${2:-$ROOT/build/reference}")"
REFS="${REFS:-/usr/lib/mono/4.8-api}"
CSC="${CSC:-$(ls -d /usr/lib/dotnet/sdk/*/Roslyn/bincore/csc.dll | sort -V | tail -1)}"
SRC="$ROOT/reference/csharp/src"
LIBDIR="$(dirname "$ORIG")"
TMP="$(mktemp -d)"; trap 'rm -rf "$TMP"' EXIT
mkdir -p "$OUT"

export DOTNET_CLI_TELEMETRY_OPTOUT=1 DOTNET_NOLOGO=1
dotnet build "$ROOT/tools/mresdump" -c Release -o "$TMP/mresdump" >/dev/null
mkdir -p "$TMP/res"
dotnet "$TMP/mresdump/mresdump.dll" "$ORIG" "$TMP/res" >/dev/null

{
  echo "/nologo /nostdlib+ /target:winexe /platform:anycpu /optimize+ /debug- /deterministic+ /unsafe+ /langversion:7.3"
  echo "/pathmap:$SRC=src"
  echo "/nowarn:0168,0219,0414,0649,0169,0618,0108,0114,0162,1998,0067,0659,0661,0660,0675"
  echo "/win32icon:\"$SRC/app.ico\" /win32manifest:\"$SRC/app.manifest\""
  echo "/out:\"$OUT/New Super Ultimate Injector for 3DS.exe\""
  for r in mscorlib System System.Core System.Xml System.Xml.Linq System.Windows.Forms System.Drawing System.Web System.Data System.Configuration System.Security System.Runtime.Serialization Microsoft.CSharp; do
    echo "/r:\"$REFS/$r.dll\""
  done
  for d in MdiTabControl Ionic.Zip Tao.OpenGl; do echo "/r:\"$LIBDIR/$d.dll\""; done
  for f in "$TMP"/res/*.resources; do echo "/resource:\"$f\",$(basename "$f")"; done
  (cd "$SRC" && find . -name '*.cs' | sort | sed "s#^\./#\"$SRC/#; s#\$#\"#")
} > "$TMP/csc.rsp"

dotnet "$CSC" "@$TMP/csc.rsp"

cat > "$OUT/New Super Ultimate Injector for 3DS.exe.config" <<'XML'
<?xml version="1.0" encoding="utf-8"?>
<configuration>
  <startup>
    <supportedRuntime version="v4.0" sku=".NETFramework,Version=v4.8" />
  </startup>
</configuration>
XML
for d in MdiTabControl Ionic.Zip Tao.OpenGl; do cp "$LIBDIR/$d.dll" "$OUT/"; done
for l in de es ru uk; do
  if [ -d "$LIBDIR/$l" ]; then mkdir -p "$OUT/$l"; cp "$LIBDIR/$l/"*.dll "$OUT/$l/"; fi
done
[ -f "$LIBDIR/config.ini" ] && [ ! -f "$OUT/config.ini" ] && cp "$LIBDIR/config.ini" "$OUT/"
sha256sum "$OUT/New Super Ultimate Injector for 3DS.exe"
