# NSUI-Exp — Diseño

Resumen de decisiones (17 de diciembre de 2026):

- Reescritura completa en Rust; la versión C# "exp" queda como oráculo.
- Un motor (`nsui-core`) compilado a WebAssembly (web) y a nativo (Tauri 2).
- Interfaz única en Svelte 5, construida con Vite+.
- Sin servidor que guarde datos: todo ocurre en el dispositivo.
- No se quita ninguna funcionalidad del original; las 25 bases de CIA (descifradas) y todas las bases de datos se incluyen en la compilación privada, nunca en Git.
- Proyectos nuevos en `.nsuiproj`.
- Publicación: Vercel (Hobby) con Vercel Authentication.
- Cada consola se cierra con prueba en Old 3DS.

Fases: R0 Referencia → R1 Motor GBA → R2 CLI → R3 Web → R4 Tauri → R5 Resto de consolas → R6 Publicación.
