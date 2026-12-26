# NSUI-Exp（简体中文版）

> 本仓库是 [muguiwara23/NSUI-Exp](https://github.com/muguiwara23/NSUI-Exp) 的 fork，
> 增加了简体中文界面和中文文档。上游原版说明保留在
> [`README.es.md`](README.es.md)。

NSUI-Exp 是 **New Super Ultimate Injector for 3DS**（NSUI beta 27，Asdolo）的 Rust 重写版，
提供网页版（WebAssembly）和桌面版（Tauri 2），用于把多款经典主机的游戏做成 3DS 可安装的 CIA。

![中文界面：项目库](docs/zh-home.png)

![中文界面：项目编辑器](docs/zh-editor.png)

## 中文支持

- 界面固定为**简体中文**；应用语言选项暂时隐藏（**Español** 翻译仍保留在代码中，后续可以恢复）。
- 网页版与桌面版共用同一套界面。
- 界面文字、注入方式及其说明、模拟器核心选项的名称与取值、屏幕预设、虚拟按键、
  告警和常见错误提示均已中文化。
- 产品名 **Virtual Console** 在界面、方法和提示中保留英文，不翻译为“虚拟主机”。
- 横幅底部文字（游戏名与年份）检测到中文时，会自动使用内置的思源黑体
  （Source Han Sans SC），避免生成的 3D 横幅底部出现缺字；不含中文时仍使用上游的
  Liberation Sans。字体按需加载，不影响首次打开页面。

  ![中文横幅页脚](docs/zh-footer.png)

- GB、GBC、NES、FDS、SNES 的 **Virtual Console** 项目在「游戏」页可勾选「下屏菜单使用简体中文（需主机中文字库）」。默认不勾选，避免没有中文字库的主机出现缺字；需要时手动勾选。旧项目也要手动勾选并重新生成 CIA。关闭时保留原始菜单。
- VC 菜单的英文→简体中文对照见 [`docs/zh-vc-menu.tsv`](docs/zh-vc-menu.tsv)。
- 下屏沿用主机系统字体。打包器的中文字体只用于界面和横幅，不会进入 VC 菜单；主机需要简体中文字库（例如 SChinese 系统补丁的 Noto Sans CN）。只有英文/日文字库的主机可能缺字。开启时会替换包内各语言的菜单文本，主机语言不会改变菜单语言。游戏正文不变。GBA、Game Gear、PC Engine 和模拟器转发器不适用。
- 中文游戏名可以直接使用：NSUI-Exp 会把标题写入 SMDH 的全部 16 个语言字段，
  在系统语言为中文的 3DS 上可以正常显示。
- 界面文字使用系统自带的中文字体（PingFang SC、Microsoft YaHei、Noto Sans CJK 等），
  不额外打包界面字体。
- 横幅底部两行文字按整体自动居中；第二行年份的默认格式为“19xx年发售”。

## 目录结构

| 文件夹 | 内容 | 阶段 |
| --- | --- | --- |
| `reference/csharp/` | NSUI beta 27 反编译代码 + "exp" 修正（C#，.NET 4.8），是**对照基准** | R0 |
| `oracle/` | 由参考实现生成的测试用例与预期哈希 | R0 |
| `crates/nsui-formats` | 3DS 格式：CIA、NCCH、ExeFS、RomFS、SMDH、LZ11、纹理、banner | R1 |
| `crates/nsui-core` | 引擎：基底、各主机 VC、RetroArch、VirtuaNES、Snes9x、图标、banner | R1–R5 |
| `crates/nsui-neo3ds` | Neo Geo 转换器，面向 neo3ds 引擎（移植自 [zzcx88/neo3ds](https://github.com/zzcx88/neo3ds)，**GPL-2.0，仅限非商业使用**） | R5 |
| `crates/nsui-cli` | 命令行工具 `nsui-exp` | R2 |
| `crates/nsui-wasm` | 供网页使用的 WebAssembly 桥接层 | R3 |
| `web/` | Svelte 5 + Vite+ 界面，引擎以 WebAssembly 运行 | R3 |
| `desktop/` | 同一套界面的 Tauri 2 桌面版 | R4 |
| `tools/` | 工具：从 .exe 提取资源、反编译 | R0 |
| `scripts/` | 构建脚本 | R0 |

## 仓库规则

- **不要**提交 ROM、BIOS、CIA 或可执行文件（见 `.gitignore`）。
- NSUI beta 27 的 CIA 基底、数据库和模板位于 `recursos/`。
- 二进制文件和 CIA 中不得包含任何个人数据（路径、计算机名、用户名等）。

## 状态

> 以下状态译自上游 README，可能滞后于当前代码；以界面和源码为准。

- GBA（Virtual Console、mGBA、gpSP）：7 个基准用例与 NSUI beta 27 **完全一致**
  （`cargo run --release -p nsui-core --example oracle_gba`）。已在 Old 3DS 上测试。
- GB、GBC、NES、FDS、SNES：Virtual Console（全部变体）、VirtuaNES、Snes9x（Old 3DS）
  以及 RetroArch 转发器，包含 NSUI 的调色板、边框、按键、模拟器选项、画面裁切、
  下方屏幕、IPS/VC 补丁、BIOS 等选项。Mega Drive：PicoDrive 与 Genesis Plus GX。
  `cargo run --release -p nsui-core --example todas` 可构建 30 种方式。
- NES/FDS 的 VC 下载游玩（Download Play），以及类似 NSUI 的 3D banner 预览。
- GBA 休眠/重启补丁：移植自 Asdolo 的 gba-sleephack，与其工具逐字节一致（15/15 用例）。
- Game Gear 和 TurboGrafx-16 / PC Engine 的 Virtual Console（使用 Asdolo 2016 年
  注入器的基底，不经 ExInjector 转为 CIA）。测试中。
- 项目库：在浏览器中保存项目，批量生成 CIA，导出/导入 `.nsuiproj`。
- 街机：CPS1、CPS2、Neo Geo 使用 FB Alpha，Neo Geo 另提供 **neo3ds** 1.5.0
  （推荐 Old 3DS 使用）。`base_cia_arcade_neo3ds` 使用官方 `engine.elf`，未作修改；
  `db_neo3ds` 为其 romset 列表。测试中。
- 上游 README 列出的待办：网络安装（桌面版）、网站、视频和 PS1。

## 资源

CIA 基底、数据库和 NSUI 模板位于 `recursos/`（带 `manifest.json`）。

- **网页版：** 站点只下载当前所用主机的资源，并保存在浏览器中。
- **命令行：** `--recursos recursos`（或任意包含这些文件的文件夹）。

## 中文界面开发

界面国际化相关的代码：

- `web/src/lib/i18n.svelte.js`：语言状态（目前固定简体中文，`Español` 文本保留）、`t()` 与
  `trMensaje()`。应用语言选项暂时隐藏；恢复时可再启用 `localStorage` 的语言选择。
- `web/src/lib/traducciones.js`：界面文案的中文词典。
- `web/src/lib/traducciones-motor.js`：引擎返回文案（方式名称与说明、核心选项、
  告警等）及动态消息规则的词典。
- `web/src/lib/fuente-banner.js`：横幅页脚的 CJK 字体检测与按需加载，字体文件位于
  `assets/fonts/SourceHanSansSC-Bold.otf`。

新增界面文案时，请用 `t('西班牙语原文')` 包起来，并在
`web/src/lib/traducciones.js` 中补上对应的中文；跑一遍 `npm run build` 检查构建。

## 命令行

```text
nsui-exp crear --rom JUEGO --recursos recursos [--metodo ID] [--icono img] [--banner img] ...
nsui-exp info ARCHIVO.cia
nsui-exp vista ARCHIVO.cia CARPETA
```

命令行工具源码在 `crates/nsui-cli`，Windows 可执行文件由 GitHub Actions
（`.github/workflows/windows-cli.yml`）构建。命令行自身的帮助与提示仍为上游的西班牙语；
它目前也不会自动加载中文横幅字体，用命令行生成含中文的横幅页脚时可能出现缺字。
需要中文横幅请使用网页版或桌面版。

## 编译 C# 参考实现

```bash
scripts/build-reference.sh "/路径/New Super Ultimate Injector for 3DS.exe"   # 原版 beta 27
```

需要 .NET SDK 8 与 mono-devel（.NET 4.8 参考程序集）。编译结果可复现。

## 构建

### 网页版

```bash
cd web
npm ci
npm run build     # 生成 dist/，并把 ../recursos 复制到 dist/recursos
npm run dev       # 开发模式
```

`npm run build` 会把整个 `recursos/` 复制进 `dist/recursos/`，因此产物较大。
本 fork 未内置在线部署；可自行部署到 Vercel 等静态托管（Root Directory 设为 `web`，
配置见 `web/vercel.json`）。

### 桌面版

桌面版由 GitHub Actions 的 `.github/workflows/escritorio.yml` 构建：

- 推送到 `main` 后自动构建 **Windows** 与 **Linux**（AppImage）；
- 如果 fork 的 Actions 未启用或被 GitHub 限制，请先在仓库的 Actions 页面启用工作流，或手动运行 `NSUI-Exp escritorio`；
- **macOS**（Intel + Apple Silicon）在 Actions 页面手动触发；
- 构建产物上传到本仓库的 [`escritorio` 预发布](https://github.com/frilxy/NSUI-Exp/releases/tag/escritorio)。

桌面版包内自带 `recursos/`，不需要联网即可使用；也可以在界面中连接自己的资源站点。

## 许可与致谢

- 上游项目没有附带独立的 LICENSE 文件；`Cargo.toml` 标注为 `MIT OR Apache-2.0`。
- 横幅页脚的中文字体使用思源黑体（Source Han Sans SC），许可见
  [`assets/fonts/LICENSE-SourceHanSans.txt`](assets/fonts/LICENSE-SourceHanSans.txt)
  （SIL Open Font License 1.1）。
- `crates/nsui-neo3ds` 来自 [zzcx88/neo3ds](https://github.com/zzcx88/neo3ds)，
  为 **GPL-2.0，仅限非商业使用**。
- 其他第三方组件、基底和数据的致谢见界面「帮助 → 关于 NSUI-Exp」以及上游 README。

## 上游

- 上游仓库：<https://github.com/muguiwara23/NSUI-Exp>
- 上游设计文档：[`docs/DESIGN.md`](docs/DESIGN.md)（西班牙语）
