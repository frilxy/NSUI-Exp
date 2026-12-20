//! `retroarch.cfg` y `retroarch-core-options.cfg` de los forwarders (igual que
//! `frmBaseProject.GetRetroArchConfig` / `GetCoreOptions` de NSUI).

/// Asignación de botones de la 3DS a funciones de RetroArch
/// (`"input_player1_a_"`, ... o `"nul"`).
#[derive(Clone, Debug, PartialEq)]
pub struct Mapping {
    pub b: String,
    pub y: String,
    pub select: String,
    pub start: String,
    pub dpad_up: String,
    pub dpad_down: String,
    pub dpad_left: String,
    pub dpad_right: String,
    pub a: String,
    pub x: String,
    pub l: String,
    pub r: String,
    pub zl: String,
    pub zr: String,
    pub circle_up: String,
    pub circle_down: String,
    pub circle_left: String,
    pub circle_right: String,
    pub cstick_up: String,
    pub cstick_down: String,
    pub cstick_left: String,
    pub cstick_right: String,
}

const NUL: &str = "nul";
const SNES9X_FUNCTIONS: [&str; 2] = ["ButtonMappingOpenEmulatorMenu_0", "ButtonMappingDisableFramelimitHold_0"];
const VIRTUANES_FUNCTIONS: [&str; 4] =
    ["ButtonMappingOpenEmulatorMenu", "ButtonMappingDisableFramelimitHold", "ButtonMappingInsertCoin1", "ButtonMappingInsertCoin2"];

impl Mapping {
    pub fn empty() -> Self {
        let n = || NUL.to_string();
        Self {
            b: n(), y: n(), select: n(), start: n(), dpad_up: n(), dpad_down: n(), dpad_left: n(), dpad_right: n(),
            a: n(), x: n(), l: n(), r: n(), zl: n(), zr: n(), circle_up: n(), circle_down: n(), circle_left: n(),
            circle_right: n(), cstick_up: n(), cstick_down: n(), cstick_left: n(), cstick_right: n(),
        }
    }

    /// Distribución por defecto de NSUI para GBA.
    pub fn default_gba() -> Self {
        let f = |s: &str| format!("input_player1_{s}_");
        Self {
            a: f("a"), b: f("b"), l: f("l"), r: f("r"), select: f("select"), start: f("start"),
            dpad_up: f("up"), dpad_down: f("down"), dpad_left: f("left"), dpad_right: f("right"),
            circle_up: f("up"), circle_down: f("down"), circle_left: f("left"), circle_right: f("right"),
            ..Self::empty()
        }
    }

    /// (botón, función) en el orden de las propiedades de `Mapping3DS`.
    pub fn named(&self) -> [(&'static str, &str); 22] {
        [
            ("b", self.b.as_str()), ("y", &self.y), ("select", &self.select), ("start", &self.start),
            ("dpad_up", &self.dpad_up), ("dpad_down", &self.dpad_down), ("dpad_left", &self.dpad_left), ("dpad_right", &self.dpad_right),
            ("a", &self.a), ("x", &self.x), ("l", &self.l), ("r", &self.r), ("zl", &self.zl), ("zr", &self.zr),
            ("circle_up", &self.circle_up), ("circle_down", &self.circle_down), ("circle_left", &self.circle_left), ("circle_right", &self.circle_right),
            ("cstick_up", &self.cstick_up), ("cstick_down", &self.cstick_down), ("cstick_left", &self.cstick_left), ("cstick_right", &self.cstick_right),
        ]
    }

    /// Valor de un botón por nombre (`a`, `dpad_up`, ...).
    pub fn get(&self, name: &str) -> Option<&str> {
        self.named().into_iter().find(|(n, _)| *n == name).map(|(_, v)| v)
    }

    /// Cambia un botón por nombre. Devuelve `false` si el nombre no existe.
    pub fn set(&mut self, name: &str, value: &str) -> bool {
        let f = match name {
            "b" => &mut self.b, "y" => &mut self.y, "select" => &mut self.select, "start" => &mut self.start,
            "dpad_up" => &mut self.dpad_up, "dpad_down" => &mut self.dpad_down, "dpad_left" => &mut self.dpad_left, "dpad_right" => &mut self.dpad_right,
            "a" => &mut self.a, "x" => &mut self.x, "l" => &mut self.l, "r" => &mut self.r, "zl" => &mut self.zl, "zr" => &mut self.zr,
            "circle_up" => &mut self.circle_up, "circle_down" => &mut self.circle_down, "circle_left" => &mut self.circle_left, "circle_right" => &mut self.circle_right,
            "cstick_up" => &mut self.cstick_up, "cstick_down" => &mut self.cstick_down, "cstick_left" => &mut self.cstick_left, "cstick_right" => &mut self.cstick_right,
            _ => return false,
        };
        *f = value.to_string();
        true
    }

    /// `Mapping3DS.RemoveInvalidMappingsForVirtuaNES` / `...ForSnes9x`.
    pub fn keep_only(&self, valid: &[&str]) -> Self {
        let mut m = self.clone();
        for (n, v) in self.named() {
            if v != NUL && !valid.contains(&v) {
                m.set(n, NUL);
            }
        }
        m
    }

    pub fn for_virtuanes(&self) -> Self {
        let mut v: Vec<&str> = vec!["input_player1_a_", "input_player1_b_", "input_player1_select_", "input_player1_start_"];
        v.extend(VIRTUANES_FUNCTIONS);
        self.keep_only(&v)
    }

    pub fn for_snes9x(&self) -> Self {
        let mut v: Vec<&str> = ["a", "b", "x", "y", "l", "r", "select", "start"].iter().map(|b| match *b {
            "a" => "input_player1_a_", "b" => "input_player1_b_", "x" => "input_player1_x_", "y" => "input_player1_y_",
            "l" => "input_player1_l_", "r" => "input_player1_r_", "select" => "input_player1_select_", _ => "input_player1_start_",
        }).collect();
        v.extend(SNES9X_FUNCTIONS);
        self.keep_only(&v)
    }

    /// Botones (sufijo `btn`, valor) y ejes (sufijo `axis`, valor), en el orden de NSUI.
    fn entries(&self) -> [(&str, &str, &str); 22] {
        [
            (&self.b, "btn", "0"), (&self.y, "btn", "1"), (&self.select, "btn", "2"), (&self.start, "btn", "3"),
            (&self.dpad_up, "btn", "4"), (&self.dpad_down, "btn", "5"), (&self.dpad_left, "btn", "6"),
            (&self.dpad_right, "btn", "7"), (&self.a, "btn", "8"), (&self.x, "btn", "9"), (&self.l, "btn", "10"),
            (&self.r, "btn", "11"), (&self.zl, "btn", "12"), (&self.zr, "btn", "13"),
            (&self.circle_up, "axis", "-1"), (&self.circle_down, "axis", "+1"), (&self.circle_left, "axis", "-0"),
            (&self.circle_right, "axis", "+0"), (&self.cstick_up, "axis", "-3"), (&self.cstick_down, "axis", "+3"),
            (&self.cstick_left, "axis", "-2"), (&self.cstick_right, "axis", "+2"),
        ]
        .map(|(f, s, v)| (f.as_str(), s, v))
    }
}

#[derive(Clone, Debug)]
pub struct RetroArchOptions {
    pub screen_width: u32,
    pub screen_height: u32,
    pub bilinear_filter: bool,
    pub rewind: bool,
    pub auto_save_and_load: bool,
    pub mapping: Mapping,
}

/// Recorte del overscan (NES/FDS).
#[derive(Clone, Copy, Debug)]
pub struct Overscan {
    pub enable: bool,
    pub horizontal: bool,
    pub vertical: bool,
    pub stretch_to_fill: bool,
    /// Píxeles que recorta la VC (`ClipUp`/`ClipDown`/`ClipLeft`/`ClipRight`).
    pub clip_up: u32,
    pub clip_down: u32,
    pub clip_left: u32,
    pub clip_right: u32,
}

impl Default for Overscan {
    /// Valores de NSUI (`new OverscanCropInfo()`).
    fn default() -> Self {
        Self { enable: false, horizontal: false, vertical: true, stretch_to_fill: false, clip_up: 8, clip_down: 8, clip_left: 0, clip_right: 0 }
    }
}

/// Genera `retroarch.cfg` a partir de la plantilla de NSUI.
pub fn retroarch_cfg(template: &str, o: &RetroArchOptions, internal_name: &str, pixel_perfect: (u32, u32)) -> String {
    retroarch_cfg_ex(template, o, internal_name, pixel_perfect, None)
}

/// Igual, con la corrección de overscan de NES/FDS (`checkOverscan`).
pub fn retroarch_cfg_ex(
    template: &str,
    o: &RetroArchOptions,
    internal_name: &str,
    pixel_perfect: (u32, u32),
    overscan: Option<(Overscan, (u32, u32))>,
) -> String {
    let mut c = template.to_string();
    let rep = |c: &mut String, a: &str, b: &str| *c = c.replace(a, b);
    rep(&mut c, "libretro_info_path = \"sdmc:/retroarch/forwarders/ABCD\"", &format!("libretro_info_path = \"sdmc:/nsui_formwarders_data/{internal_name}\""));
    rep(&mut c, "savefile_directory = \"sdmc:/retroarch/forwarders/ABCD/savefiles\"", &format!("savefile_directory = \"sdmc:/nsui_formwarders_data/{internal_name}/savefiles\""));
    rep(&mut c, "savestate_directory = \"sdmc:/retroarch/forwarders/ABCD/savestates\"", &format!("savestate_directory = \"sdmc:/nsui_formwarders_data/{internal_name}/savestates\""));
    if (o.screen_width, o.screen_height) == pixel_perfect {
        rep(&mut c, "aspect_ratio_index = \"22\"", "aspect_ratio_index = \"20\"");
    } else {
        let (mut w, mut h) = (o.screen_width as i64, o.screen_height as i64);
        if let Some((ov, recommended)) = overscan {
            let size = (o.screen_width, o.screen_height);
            let flag = size != pixel_perfect && (size == recommended || size == (400, 240));
            if !(flag && ov.stretch_to_fill) {
                if ov.enable && ov.horizontal {
                    w -= (16f32 * (o.screen_width as f32 / pixel_perfect.0 as f32)) as i64;
                }
                if ov.enable && ov.vertical {
                    h -= (16f32 * (o.screen_height as f32 / pixel_perfect.1 as f32)) as i64;
                }
            }
        }
        rep(&mut c, "custom_viewport_width = \"400\"", &format!("custom_viewport_width = \"{w}\""));
        rep(&mut c, "custom_viewport_height = \"240\"", &format!("custom_viewport_height = \"{h}\""));
        rep(&mut c, "custom_viewport_x = \"0\"", &format!("custom_viewport_x = \"{}\"", 200 - w / 2));
        rep(&mut c, "custom_viewport_y = \"0\"", &format!("custom_viewport_y = \"{}\"", 120 - h / 2));
    }
    let tf = |b: bool| if b { "true" } else { "false" };
    rep(&mut c, "video_smooth = \"true\"", &format!("video_smooth = \"{}\"", tf(o.bilinear_filter)));
    rep(&mut c, "rewind_enable = \"true\"", &format!("rewind_enable = \"{}\"", tf(o.rewind)));
    rep(&mut c, "savestate_auto_save = \"false\"", &format!("savestate_auto_save = \"{}\"", tf(o.auto_save_and_load)));
    rep(&mut c, "savestate_auto_load = \"false\"", &format!("savestate_auto_load = \"{}\"", tf(o.auto_save_and_load)));
    for (func, suffix, value) in o.mapping.entries() {
        if func == NUL || SNES9X_FUNCTIONS.contains(&func) || VIRTUANES_FUNCTIONS.contains(&func) {
            continue;
        }
        let key = format!("{func}{suffix}");
        rep(&mut c, &format!("{key} = \"nul\""), &format!("{key} = \"{value}\""));
    }
    c
}

/// `GetCoreOptions`: solo las opciones del núcleo, en orden, con `\n`.
pub fn core_options_cfg(options: &[(String, String)], keys: &[&str]) -> String {
    let mut t = String::new();
    for (k, v) in options {
        if keys.contains(&k.as_str()) {
            t.push_str(&format!("{k} = \"{v}\"\n"));
        }
    }
    format!("{}\n", t.trim())
}

/// Forwarders nuevos (RetroArch 1.22): BIOS desde el RomFS y partidas en
/// `sdmc:/nsui_forwarders_data/<juego>/`, la carpeta que crea el forwarder.
pub fn cfg_forwarder_2026(cfg: &str, internal: &str) -> String {
    let mut out = String::with_capacity(cfg.len());
    for line in cfg.split_inclusive('\n') {
        let key = line.split('=').next().unwrap_or("").trim();
        let nl = if line.ends_with("\r\n") { "\r\n" } else { "\n" };
        match key {
            "system_directory" => out.push_str(&format!("system_directory = \"romfs:\"{nl}")),
            "savefile_directory" => out.push_str(&format!("savefile_directory = \"sdmc:/nsui_forwarders_data/{internal}/savefiles\"{nl}")),
            "savestate_directory" => out.push_str(&format!("savestate_directory = \"sdmc:/nsui_forwarders_data/{internal}/savestates\"{nl}")),
            "log_to_file" | "log_verbosity" | "log_dir" | "log_to_file_timestamp" | "frontend_log_level" | "libretro_log_level"
            | "bottom_assets_directory" | "bottom_font_enable" => {}
            _ => out.push_str(line),
        }
    }
    // Registro de diagnóstico (mientras probamos RetroArch 1.22 en Old 3DS).
    for l in [
        "log_verbosity = \"true\"".to_string(),
        "log_to_file = \"true\"".to_string(),
        "log_to_file_timestamp = \"false\"".to_string(),
        "frontend_log_level = \"0\"".to_string(),
        "libretro_log_level = \"1\"".to_string(),
        format!("log_dir = \"sdmc:/nsui_forwarders_data/{internal}\""),
        // El menú táctil de abajo de RetroArch 1.22 truena en Old 3DS al abrir el menú (sin memoria
        // para sus imágenes). Con una carpeta que no existe, RetroArch lo deja «no disponible».
        "bottom_assets_directory = \"romfs:/nsui_sin_menu_inferior\"".to_string(),
        "bottom_font_enable = \"false\"".to_string(),
    ] {
        out.push_str(&l);
        out.push('\n');
    }
    out
}
