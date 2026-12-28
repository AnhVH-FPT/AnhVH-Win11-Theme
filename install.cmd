@echo off
rem Double-click to install. Options may follow, as: install.cmd -City "Da Nang" -Icons
powershell.exe -NoProfile -ExecutionPolicy Bypass -File "%~dp0install.ps1" %*
pause
