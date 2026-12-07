@echo off
chcp 65001 >nul
title Antigravity 窗口飘雪插件 - 卸载
echo ========================================================
echo   ❄️ 卸载 Antigravity 窗口飘雪插件 (Snow Overlay)
echo ========================================================
echo.

set "DST_DIR=%USERPROFILE%\.gemini\config\plugins\snow-overlay"

if exist "%DST_DIR%\bin\AntigravitySnow.exe" (
    "%DST_DIR%\bin\AntigravitySnow.exe" --stop >nul 2>&1
)
taskkill /F /IM AntigravitySnow.exe >nul 2>&1
taskkill /F /IM SnowMcpServer.exe >nul 2>&1
timeout /t 1 /nobreak >nul

if exist "%DST_DIR%" (
    rmdir /S /Q "%DST_DIR%"
    echo [已完成] 插件目录已清理：%DST_DIR%
) else (
    echo [提示] 未检测到已安装的 snow-overlay 插件。
)

echo.
pause
