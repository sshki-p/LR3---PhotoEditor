@echo off
setlocal
cd /d "%~dp0"
if errorlevel 1 (
    echo ERROR: Cannot open project folder.
    pause
    exit /b 1
)

where git >nul 2>nul
if errorlevel 1 (
    echo ERROR: Git is not installed or not found in PATH.
    echo Install Git for Windows, then run this file again.
    pause
    exit /b 1
)

git --version
if not exist ".git" (
    git init
    if errorlevel 1 goto failed
)

git add .
if errorlevel 1 goto failed

git diff --cached --quiet
if errorlevel 1 (
    git commit -m "LR3: Photo editor and unit tests"
    if errorlevel 1 (
        echo ERROR: Commit failed. If Git asks for your identity, run:
        echo git config --global user.name "Your Name"
        echo git config --global user.email "your@email.com"
        pause
        exit /b 1
    )
) else (
    echo No new changes to commit.
)

echo.
echo Git repository is ready.
git status --short
git log -1 --oneline
pause
exit /b 0

:failed
echo ERROR: Git command failed.
pause
exit /b 1
