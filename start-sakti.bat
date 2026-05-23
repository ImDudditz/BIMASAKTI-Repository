@echo off
title Sakti Workspace GUI Launcher
color 0D
cls

echo ==========================================================
echo           SAKTI WORKSPACE CONTROL PANEL LAUNCHER          
echo ==========================================================
echo.
echo  [+] Starting Control Panel GUI Server on port 4000...
echo  [+] Launching browser dashboard...
echo.
echo ==========================================================

start http://localhost:4000
node "%~dp0start-sakti.js"
pause
