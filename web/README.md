# web — NSUI-Exp 界面（Svelte 5 + Vite+）

Rust 引擎通过 `scripts/build-wasm.sh` 编译为 WebAssembly，其输出
（`src/lib/engine/`）已被提交到 Git，因此 Vercel 只需要编译界面。

```bash
npm install
npm run dev      # 开发（vp dev）
npm run build    # 生产构建，输出到 dist/（vp build），并复制 ../recursos
```

Vercel：Root Directory 设为 **`web`**；配置在 `vercel.json`。

## 中文界面

界面默认简体中文（下拉框显示「简体中文」），右上角可切换为 Español，选择保存在浏览器的
`localStorage`（`nsui-idioma`）。相关文件：

- `src/lib/i18n.svelte.js`：语言状态与 `t()` / `trMensaje()`
- `src/lib/traducciones.js`：界面文案
- `src/lib/traducciones-motor.js`：引擎返回文案与动态消息规则
- `src/lib/fuente-banner.js`：中文横幅页脚使用的字体检测与按需加载

横幅页脚的中文字体（思源黑体 Source Han Sans SC，OFL 1.1）位于
`../assets/fonts/SourceHanSansSC-Bold.otf`，由 Vite 作为静态资源打包，只在页脚
包含中文时加载。该目录通过 `vite.config.js` 的 `server.fs.allow` 加入开发服务器
的访问范围。

`npm run build` 会把仓库根目录的 `recursos/` 一并复制到 `dist/recursos/`，
这是网页版能直接使用引擎资源的必要条件。

## 桌面版预发布

Windows / Linux 桌面版由根目录的 `.github/workflows/escritorio.yml` 构建，
产物在 [fork 的 `escritorio` 预发布](https://github.com/frilxy/NSUI-Exp/releases/tag/escritorio)。
如果 fork 的 Actions 未启用或被 GitHub 限制，可在 Actions 页面启动工作流
（`Run workflow`），或先在同页面启用工作流。
