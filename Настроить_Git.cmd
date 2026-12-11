@echo off
chcp 65001 >nul
cd /d "%~dp0"
git --version >nul 2>&1
if errorlevel 1 (
    echo Git не установлен. Установите Git for Windows.
    pause
    exit /b 1
)
if not exist .git git init
if errorlevel 1 exit /b 1
git add .
if errorlevel 1 exit /b 1
git commit -m "ЛР3: фоторедактор, сохранение проекта и модульные тесты"
if errorlevel 1 (
    echo Возможно, требуется настроить автора: git config --global user.name и git config --global user.email
    pause
    exit /b 1
)
echo Локальный Git-репозиторий создан. Чтобы отправить его на сервер, привяжите remote.
pause
