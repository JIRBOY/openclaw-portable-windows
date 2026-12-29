@echo off
cd /d "%~dp0"
"%~dp0OpenClaw.exe" gateway run --bind loopback
pause
