# nsui-neo3ds

Port a Rust del convertidor de **[neo3ds](https://github.com/zzcx88/neo3ds)** (versión 1.5.0), de
zzcx88 / rootmyself, sbkim y colaboradores. Lee un romset `.zip` de MAME, descifra el cartucho,
convierte y comprime los gráficos, y deja los archivos que lee el motor de neo3ds en `romfs:/game/`.

- Licencia: **GPL-2.0** (`LICENSE`), igual que neo3ds. El motor (`recursos/base_cia_arcade_neo3ds`)
  es el `engine.elf` oficial de la versión 1.5.0, sin cambios; su código está en
  <https://github.com/zzcx88/neo3ds/tree/v1.5.0>.
- **Solo uso no comercial**: los núcleos de CPU del motor (Cyclone 68000 y DrZ80) no permiten otro uso.
- Terceros: `THIRD_PARTY_NOTICES.md`. La lista de romsets (`recursos/db_neo3ds`) y el descifrado
  vienen de MAME (BSD-3-Clause).
- No incluye ROMs. Los CIA que genera contienen la ROM: no se comparten.
