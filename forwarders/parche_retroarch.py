#!/usr/bin/env python3
"""Convierte RetroArch para 3DS en un «forwarder» de NSUI (idea de Asdolo, 2017):
al arrancar lee del RomFS del CIA `rom_path.txt` e `internal_name.txt`, usa
`romfs:/retroarch.cfg` y abre el juego directo. Los datos del juego van en
`sdmc:/nsui_forwarders_data/<internal_name>/`, la misma carpeta que los forwarders
originales de NSUI, así las partidas guardadas se conservan.
Uso: parche_retroarch.py <carpeta de RetroArch>"""
import pathlib, sys

ra = pathlib.Path(sys.argv[1])
p = ra / "frontend/drivers/platform_ctr.c"
s = p.read_text()
ancla = '#ifndef IS_SALAMANDER\n   dir_check_defaults("custom.ini");\n#endif\n}'
assert ancla in s, "no se encontró el final de frontend_ctr_get_env"
bloque = r'''
#ifndef IS_SALAMANDER
   /* NSUI-Exp: forwarder con el juego dentro del RomFS del CIA. */
   {
      static char nsui_name[256];
      static char nsui_rom[PATH_MAX_LENGTH];
      static char nsui_dir[PATH_MAX_LENGTH];
      struct rarch_main_wrap *params = (struct rarch_main_wrap*)params_data;
      FILE *f;
      nsui_name[0] = nsui_rom[0] = '\0';
      if (romfsInit() == 0)
      {
         if ((f = fopen("romfs:/internal_name.txt", "r")))
         {
            if (!fgets(nsui_name, sizeof(nsui_name), f))
               nsui_name[0] = '\0';
            fclose(f);
         }
         if ((f = fopen("romfs:/rom_path.txt", "r")))
         {
            if (!fgets(nsui_rom, sizeof(nsui_rom), f))
               nsui_rom[0] = '\0';
            fclose(f);
         }
         nsui_name[strcspn(nsui_name, "\r\n")] = '\0';
         nsui_rom[strcspn(nsui_rom, "\r\n")]   = '\0';
      }
      if (nsui_name[0] && nsui_rom[0])
      {
         mkdir("sdmc:/nsui_forwarders_data", 0777);
         snprintf(nsui_dir, sizeof(nsui_dir), "sdmc:/nsui_forwarders_data/%s", nsui_name);
         mkdir(nsui_dir, 0777);
         fill_pathname_join(g_defaults.dirs[DEFAULT_DIR_SAVESTATE], nsui_dir,
               "savestates", sizeof(g_defaults.dirs[DEFAULT_DIR_SAVESTATE]));
         fill_pathname_join(g_defaults.dirs[DEFAULT_DIR_SRAM], nsui_dir,
               "savefiles", sizeof(g_defaults.dirs[DEFAULT_DIR_SRAM]));
         fill_pathname_join(g_defaults.dirs[DEFAULT_DIR_SCREENSHOT], nsui_dir,
               "screenshots", sizeof(g_defaults.dirs[DEFAULT_DIR_SCREENSHOT]));
         path_mkdir(g_defaults.dirs[DEFAULT_DIR_SAVESTATE]);
         path_mkdir(g_defaults.dirs[DEFAULT_DIR_SRAM]);
         path_mkdir(g_defaults.dirs[DEFAULT_DIR_SCREENSHOT]);
         strlcpy(g_defaults.dirs[DEFAULT_DIR_SYSTEM], "romfs:",
               sizeof(g_defaults.dirs[DEFAULT_DIR_SYSTEM]));
         strlcpy(g_defaults.path_config, "romfs:/retroarch.cfg",
               sizeof(g_defaults.path_config));
         if (params)
         {
            params->content_path  = nsui_rom;
            params->sram_path     = NULL;
            params->state_path    = NULL;
            params->config_path   = g_defaults.path_config;
            params->libretro_path = NULL;
            params->flags        &= ~(RARCH_MAIN_WRAP_FLAG_VERBOSE | RARCH_MAIN_WRAP_FLAG_NO_CONTENT);
            params->flags        |=   RARCH_MAIN_WRAP_FLAG_TOUCHED;
         }
         return;
      }
   }
#endif
'''
s = s.replace(ancla, bloque + ancla, 1)
p.write_text(s)

# Old 3DS: si no queda memoria lineal, la imagen del menú inferior se lee pero la
# textura no se crea (NULL) y RetroArch truena al abrir el menú (ctr_frame, lectura en
# 0x14). Se trata como si faltara la imagen: el menú inferior queda "no disponible".
g = ra / "gfx/drivers/ctr_gfx.c"
t = g.read_text()
viejo = """         &ctr->bottom_textures[i].texture,
         TEXTURE_FILTER_MIPMAP_LINEAR, NULL, NULL))"""
assert t.count(viejo) == 1, "no se encontró la carga de texturas inferiores en ctr_gfx.c"
t = t.replace(viejo, """         &ctr->bottom_textures[i].texture,
         TEXTURE_FILTER_MIPMAP_LINEAR, NULL, NULL)
         && ctr->bottom_textures[i].texture)""")
g.write_text(t)

# RomFS con un archivo de relleno: NSUI-Exp pone ahí la ROM y la configuración.
rsf = ra / "pkg/ctr/tools/template.rsf"
r = rsf.read_text()
if "RomFs:" not in r:
    r += "\nRomFs:\n  RootPath: nsui_romfs\n"
rsf.write_text(r)
(ra / "nsui_romfs").mkdir(exist_ok=True)
(ra / "nsui_romfs/dummy").write_text("NSUI-Exp\n")
print("RetroArch parchado como forwarder de NSUI")
