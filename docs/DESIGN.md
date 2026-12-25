# NSUI-Exp — 设计

> 译自上游设计文档（2026 年 12 月 17 日）；部分内容可能已滞后于代码。

决策摘要：

- 使用 Rust 完整重写；C# "exp" 版本作为对照基准（oráculo）。
- 一个引擎（`nsui-core`），编译到 WebAssembly（网页）和原生（Tauri 2）。
- 唯一界面基于 Svelte 5，使用 Vite+ 构建。
- 没有保存数据的服务器：一切都在设备上完成。
- 不删除原版的任何功能；25 个 CIA 基底（已解密）和全部数据库都包含在私有构建中，绝不进入 Git。
- 新项目格式为 `.nsuiproj`。
- 发布：Vercel（Hobby）+ Vercel Authentication。
- 每个主机在 Old 3DS 上测试通过后才算完成。

阶段：R0 参考 → R1 GBA 引擎 → R2 CLI → R3 网页 → R4 Tauri → R5 其他主机 → R6 发布。
