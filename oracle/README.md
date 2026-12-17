# Oráculo (R0)

La referencia C# tiene un modo sin interfaz que exporta CIAs de forma determinista:

```
"New Super Ultimate Injector for 3DS.exe" --oracle casos.txt carpeta_salida
```

`casos.txt`: una línea por caso, separada por `|`:

```
nombre|ruta_rom|metodo|titleid(5 hex)|productcode(4)|[icono.png]|[banner.png]
```

`metodo`: `vc`, `mgba` o `gpsp`. Por cada caso se guardan el CIA, los intermedios (`work/`),
`properties.txt` (todos los valores del proyecto), `export-log.txt` y `hashes.txt`.

Las ROMs y los CIAs se quedan en la PC; en el repositorio solo van `cases/*.template.txt`
y los hashes esperados en `expected/`.
