# ❄️ Antigravity 窗口飘雪插件 (Snow Overlay)

为 **Google Antigravity**（Windows 10 / 11）提供专属的全窗口透明飘雪特效，并在 Antigravity 内置界面中提供**雪花样式交互开关按钮**。

## ✨ 功能亮点

- **精准贴合 Antigravity 窗口**：自动识别并跟随 Antigravity 窗口的移动、缩放与 Windows 11 圆角裁剪；窗口最小化自动隐藏，被其他窗口遮挡时雪花自动退到后方，绝不干扰其他应用。
- **100% 鼠标穿透 + 微风拂雪**：完全不影响打字、点击与快捷键；鼠标快速划过窗口时，周围雪花会随微风轻轻飘散。
- **多层次冬日质感**：远景微雪、中景柔光雪粒、六角旋转冰晶雪花 + 顶部冰霜微光。
- **Antigravity 内置雪花开关按钮**：支持在左侧导航栏、右侧辅助面板（`+` 菜单）以及聊天对话流内一键开关与调参（微雪 / 冬日 / 飞雪、顶部冰霜、鼠标微风、仅前台显示）。
- **零外部依赖**：基于 Windows 原生 `.NET Framework 4.x` 与预打包前端界面，无需安装 Node.js 或 Python。

---

## 🚀 安装方法（任选其一）

### 方法一：一行 `git clone` 直接安装（推荐）

打开 **CMD** 执行：

```bat
git clone https://github.com/ddayUPF8FQ/antigravity-snow-overlay.git "%USERPROFILE%\.gemini\config\plugins\snow-overlay"
```

或在 **PowerShell** 执行：

```powershell
git clone https://github.com/ddayUPF8FQ/antigravity-snow-overlay.git "$env:USERPROFILE\.gemini\config\plugins\snow-overlay"
```

克隆完成后，**打开（或重启一次）Antigravity** 即可自动识别加载！

### 方法二：下载 ZIP 一键脚本安装

1. 点击本仓库右上角绿色的 **`Code` → `Download ZIP`** 并完整解压；
2. 双击运行解压目录中的 **`Install-SnowPlugin.bat`**（会自动复制到插件目录并解除 Windows 网络文件锁定）；
3. 打开或重启一次 Antigravity 即可生效。

---

## 🎮 如何使用

1. **左侧边栏 / 右上角辅助面板 `+` 号**：点击 **「❄️ 窗口飘雪」** 打开控制面板，点击大雪花按钮即可一键开启或关闭全窗口飘雪；
2. **对话内嵌交互**：随时在聊天框输入 *“显示雪花开关按钮”* 或 *“开启窗口漫天飞雪”*；
3. **系统托盘快捷控制**：开启飘雪后，Windows 右下角托盘会出现蓝色雪花图标，左键单击可快速暂停/恢复，右键可调参或退出。

## 🗑️ 卸载

- 可在 Antigravity 的 **Customizations → Plugins** 页面随时关闭该插件；
- 或双击运行 **`Uninstall-SnowPlugin.bat`** 一键停止并清理插件目录。
