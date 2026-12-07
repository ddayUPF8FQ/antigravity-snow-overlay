@echo off
chcp 65001 >nul
title Antigravity 窗口飘雪插件 - 一键安装
echo ========================================================
echo   ❄️ Antigravity 窗口飘雪插件 (Snow Overlay) 安装向导
echo ========================================================
echo.

set "SRC_DIR=%~dp0"
if "%SRC_DIR:~-1%"=="\" set "SRC_DIR=%SRC_DIR:~0,-1%"
set "DST_DIR=%USERPROFILE%\.gemini\config\plugins\snow-overlay"

if not exist "%SRC_DIR%\plugin.json" (
    echo [错误] 未找到 plugin.json，请先将压缩包完整解压后再双击运行本脚本！
    echo.
    pause
    exit /b 1
)

if exist "%DST_DIR%\bin\AntigravitySnow.exe" (
    "%DST_DIR%\bin\AntigravitySnow.exe" --stop >nul 2>&1
    timeout /t 1 /nobreak >nul
)

echo 正在复制插件文件到:
echo   %DST_DIR%
echo.

if not exist "%DST_DIR%" mkdir "%DST_DIR%"

robocopy "%SRC_DIR%" "%DST_DIR%" /E /XD ".git" /XF "*.log" "*.tmp" >nul
if %ERRORLEVEL% GEQ 8 (
    echo [提示] 部分文件可能正在被 Antigravity 占用，请先关闭 Antigravity 后重新运行本脚本。
    echo.
    pause
    exit /b 1
)

powershell -NoProfile -ExecutionPolicy Bypass -Command "Get-ChildItem -LiteralPath '%DST_DIR%' -Recurse | Unblock-File -ErrorAction SilentlyContinue" >nul 2>&1

echo [成功] ❄️ 窗口飘雪插件已安装完成！
echo.
echo 使用方法：
echo   1. 打开（或重启一次）Antigravity；
echo   2. 在左侧主导航栏或右上角辅助面板 "+" 菜单中点击「❄️ 窗口飘雪」；
echo   3. 或者直接在对话中对 AI 说：“显示雪花开关按钮”！
echo.
pause
