/* tslint:disable */
/* eslint-disable */
/**
 * Versión del motor.
 */
export function engine_version(): string;
/**
 * Analiza un CIA y devuelve un JSON con su información.
 */
export function inspect_cia(data: Uint8Array): string;
/**
 * Ícono grande (48x48) en RGBA8, o vacío si el CIA no trae ícono válido.
 */
export function cia_icon_rgba(data: Uint8Array): Uint8Array;
export class Engine {
  free(): void;
  /**
   * Arma el CIA. Devuelve el archivo; los avisos quedan en `last_report()`.
   */
  export_gba(rom: Uint8Array, options: string): Uint8Array;
  last_report(): string;
  /**
   * Recursos obligatorios de GBA que faltan (JSON: lista de nombres).
   */
  missing_gba(): string;
  /**
   * Lo que se sabe de la ROM (JSON).
   */
  gba_rom_info(rom: Uint8Array): string;
  /**
   * Ícono de 48×48 en RGBA.
   */
  preview_icon(options: string): Uint8Array;
  /**
   * Todos los recursos de GBA (JSON: [{nombre, opcional}]).
   */
  static gba_asset_list(): string;
  /**
   * ¿Este nombre de archivo es un recurso que usa NSUI-Exp?
   */
  static is_known_asset(name: string): boolean;
  /**
   * Cara del cartucho (128×128) seguida del pie (256×64), en RGBA.
   */
  preview_banner(options: string): Uint8Array;
  /**
   * Imagen del ícono (PNG/JPEG). Vacío = quitarla.
   */
  set_icon_image(data: Uint8Array): void;
  /**
   * Fuente TTF/OTF para el pie. Vacío = la incluida.
   */
  set_footer_font(data: Uint8Array): void;
  set_banner_image(data: Uint8Array): void;
  constructor();
  /**
   * Agrega un recurso (nombre de archivo tal cual, p. ej. `base_cia_gba_vc` o `icon_48_frame_nintendo.png`).
   */
  add_asset(name: string, data: Uint8Array): void;
  has_asset(name: string): boolean;
}

export type InitInput = RequestInfo | URL | Response | BufferSource | WebAssembly.Module;

export interface InitOutput {
  readonly memory: WebAssembly.Memory;
  readonly __wbg_engine_free: (a: number, b: number) => void;
  readonly cia_icon_rgba: (a: number, b: number, c: number) => void;
  readonly engine_add_asset: (a: number, b: number, c: number, d: number, e: number) => void;
  readonly engine_export_gba: (a: number, b: number, c: number, d: number, e: number, f: number) => void;
  readonly engine_gba_asset_list: (a: number) => void;
  readonly engine_gba_rom_info: (a: number, b: number, c: number, d: number) => void;
  readonly engine_has_asset: (a: number, b: number, c: number) => number;
  readonly engine_is_known_asset: (a: number, b: number) => number;
  readonly engine_last_report: (a: number, b: number) => void;
  readonly engine_missing_gba: (a: number, b: number) => void;
  readonly engine_new: () => number;
  readonly engine_preview_banner: (a: number, b: number, c: number, d: number) => void;
  readonly engine_preview_icon: (a: number, b: number, c: number, d: number) => void;
  readonly engine_set_banner_image: (a: number, b: number, c: number, d: number) => void;
  readonly engine_set_footer_font: (a: number, b: number, c: number) => void;
  readonly engine_set_icon_image: (a: number, b: number, c: number, d: number) => void;
  readonly engine_version: (a: number) => void;
  readonly inspect_cia: (a: number, b: number, c: number) => void;
  readonly __wbindgen_add_to_stack_pointer: (a: number) => number;
  readonly __wbindgen_export_0: (a: number, b: number, c: number) => void;
  readonly __wbindgen_export_1: (a: number, b: number) => number;
  readonly __wbindgen_export_2: (a: number, b: number, c: number, d: number) => number;
}

export type SyncInitInput = BufferSource | WebAssembly.Module;
/**
* Instantiates the given `module`, which can either be bytes or
* a precompiled `WebAssembly.Module`.
*
* @param {{ module: SyncInitInput }} module - Passing `SyncInitInput` directly is deprecated.
*
* @returns {InitOutput}
*/
export function initSync(module: { module: SyncInitInput } | SyncInitInput): InitOutput;

/**
* If `module_or_path` is {RequestInfo} or {URL}, makes a request and
* for everything else, calls `WebAssembly.instantiate` directly.
*
* @param {{ module_or_path: InitInput | Promise<InitInput> }} module_or_path - Passing `InitInput` directly is deprecated.
*
* @returns {Promise<InitOutput>}
*/
export default function __wbg_init (module_or_path?: { module_or_path: InitInput | Promise<InitInput> } | InitInput | Promise<InitInput>): Promise<InitOutput>;
