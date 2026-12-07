---
name: snow-overlay
description: 控制 Antigravity 全窗口透明飘雪特效，并在对话或侧边面板中渲染雪花样式的开关按钮。当用户提到飘雪开关、雪花按钮、开启/关闭全窗口雪花特效、调节雪量时使用。
---

# Antigravity 窗口飘雪控制 (Snow Overlay)

该插件通过 `snow-overlay_snow-control` MCP 服务提供全窗口飘雪特效的开关与交互面板：

- **在对话内展示雪花开关按钮**：调用 `snow_inline_button` 工具，即可在当前消息中直接嵌入可点击的雪花开关组件。
- **在右侧辅助面板打开雪花控制面板**：调用 `snow_panel` 工具（或引导用户点击左侧边栏 / 右上角辅助面板 `+` 菜单中的 **❄️ 窗口飘雪**）。
- **直接通过指令开关或调参**：调用 `snow_action`，支持 `action: "on" | "off" | "toggle" | "set" | "status" | "quit"`，以及 `density: "light" | "medium" | "heavy"`、`topFrost`、`cursorBreeze`、`onlyWhenFocused`。
