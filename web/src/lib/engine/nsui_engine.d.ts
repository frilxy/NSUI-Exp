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
   * Recursos de una consola (JSON: [{name, required, ok}]).
   */
  asset_list(platform_id: string): string;
  /**
   * Nombre oficial adivinado por el nombre del archivo (PS1), o "" si no hay.
   */
  guess_name(platform_id: string, file_name: string): string;
  last_report(): string;
  /**
   * Ícono de 48×48 en RGBA.
   */
  preview_icon(options: string): Uint8Array;
  /**
   * Año de lanzamiento, editor y nombre según libretro-database (JSON {year, publisher, name}).
   * Cartuchos: por CRC32; PS1: por el nombre oficial (el que da `guess_name`).
   */
  release_info(platform_id: string, crc: string, name: string): string;
  /**
   * ¿Este nombre de archivo es un recurso que usa NSUI-Exp?
   */
  static is_known_asset(name: string): boolean;
  /**
   * Todo lo que se puede configurar de un método (JSON).
   */
  static method_options(platform_id: string, method_id: string): string;
  /**
   * Obligatorios que faltan para un método (JSON: lista de nombres).
   */
  missing_method(platform_id: string, method_id: string): string;
  /**
   * [ancho u32][alto u32][textura RGBA][pie 256×64 RGBA].
   */
  preview_banner(options: string): Uint8Array;
  /**
   * Vista previa de un borde de NSUI o del propio (RGBA de 400×240).
   */
  preview_border(options: string): Uint8Array;
  set_icon_image(data: Uint8Array): void;
  set_footer_font(data: Uint8Array): void;
  set_banner_image(data: Uint8Array): void;
  /**
   * Recursos de un método (JSON: [{name, required, ok}]).
   */
  asset_list_method(platform_id: string, method_id: string): string;
  /**
   * Vista previa 3D del cartucho como en NSUI: [ancho u32][alto u32][RGBA].
   * Vacío si faltan las imágenes de vista previa.
   */
  preview_banner_3d(options: string): Uint8Array;
  static platform_for_extension(ext: string): string;
  constructor();
  /**
   * Arma el CIA; los avisos quedan en `last_report()`.
   */
  export(rom: Uint8Array, options: string): Uint8Array;
  /**
   * Parches IPS, en orden.
   */
  add_ips(data: Uint8Array): void;
  /**
   * Recursos obligatorios que faltan (JSON: lista de nombres).
   */
  missing(platform_id: string): string;
  has_file(kind: string): boolean;
  /**
   * Lo que se sabe de la ROM (JSON).
   */
  rom_info(platform_id: string, rom: Uint8Array): string;
  /**
   * Guarda (o borra, con datos vacíos) un archivo del usuario: `border`, `bottom`,
   * `vc_patch`, `gba_bios`, `fds_bios`, `neogeo_bios`, `icon_bin` (SMDH) o `banner_bin`.
   */
  set_file(kind: string, data: Uint8Array): void;
  /**
   * Agrega un recurso (nombre de archivo tal cual; `.png` opcional).
   */
  add_asset(name: string, data: Uint8Array): void;
  clear_ips(): void;
  has_asset(name: string): boolean;
  ips_count(): number;
  /**
   * Consolas, métodos y estilos (JSON).
   */
  static platforms(): string;
}

export type InitInput = RequestInfo | URL | Response | BufferSource | WebAssembly.Module;

export interface InitOutput {
  readonly memory: WebAssembly.Memory;
  readonly __wbg_engine_free: (a: number, b: number) => void;
  readonly cia_icon_rgba: (a: number, b: number, c: number) => void;
  readonly engine_add_asset: (a: number, b: number, c: number, d: number, e: number) => void;
  readonly engine_add_ips: (a: number, b: number, c: number, d: number) => void;
  readonly engine_asset_list: (a: number, b: number, c: number, d: number) => void;
  readonly engine_asset_list_method: (a: number, b: number, c: number, d: number, e: number, f: number) => void;
  readonly engine_clear_ips: (a: number) => void;
  readonly engine_export: (a: number, b: number, c: number, d: number, e: number, f: number) => void;
  readonly engine_guess_name: (a: number, b: number, c: number, d: number, e: number, f: number) => void;
  readonly engine_has_asset: (a: number, b: number, c: number) => number;
  readonly engine_has_file: (a: number, b: number, c: number) => number;
  readonly engine_ips_count: (a: number) => number;
  readonly engine_is_known_asset: (a: number, b: number) => number;
  readonly engine_last_report: (a: number, b: number) => void;
  readonly engine_method_options: (a: number, b: number, c: number, d: number, e: number) => void;
  readonly engine_missing: (a: number, b: number, c: number, d: number) => void;
  readonly engine_missing_method: (a: number, b: number, c: number, d: number, e: number, f: number) => void;
  readonly engine_new: () => number;
  readonly engine_platform_for_extension: (a: number, b: number, c: number) => void;
  readonly engine_platforms: (a: number) => void;
  readonly engine_preview_banner: (a: number, b: number, c: number, d: number) => void;
  readonly engine_preview_banner_3d: (a: number, b: number, c: number, d: number) => void;
  readonly engine_preview_border: (a: number, b: number, c: number, d: number) => void;
  readonly engine_preview_icon: (a: number, b: number, c: number, d: number) => void;
  readonly engine_release_info: (a: number, b: number, c: number, d: number, e: number, f: number, g: number, h: number) => void;
  readonly engine_rom_info: (a: number, b: number, c: number, d: number, e: number, f: number) => void;
  readonly engine_set_banner_image: (a: number, b: number, c: number, d: number) => void;
  readonly engine_set_file: (a: number, b: number, c: number, d: number, e: number, f: number) => void;
  readonly engine_set_footer_font: (a: number, b: number, c: number) => void;
  readonly engine_set_icon_image: (a: number, b: number, c: number, d: number) => void;
  readonly engine_version: (a: number) => void;
  readonly inspect_cia: (a: number, b: number, c: number) => void;
  readonly rust_zstd_wasm_shim_calloc: (a: number, b: number) => number;
  readonly rust_zstd_wasm_shim_free: (a: number) => void;
  readonly rust_zstd_wasm_shim_malloc: (a: number) => number;
  readonly rust_zstd_wasm_shim_memcmp: (a: number, b: number, c: number) => number;
  readonly rust_zstd_wasm_shim_memcpy: (a: number, b: number, c: number) => number;
  readonly rust_zstd_wasm_shim_memmove: (a: number, b: number, c: number) => number;
  readonly rust_zstd_wasm_shim_memset: (a: number, b: number, c: number) => number;
  readonly rust_zstd_wasm_shim_qsort: (a: number, b: number, c: number, d: number) => void;
  readonly rust_zstd_wasm_shim_realloc: (a: number, b: number) => number;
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
