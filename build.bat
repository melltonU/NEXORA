@echo off
cd /d "%~dp0"
set "CSC=%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
"%CSC%" /nologo /target:winexe /platform:x64 /codepage:65001 /win32icon:assets\app.ico /resource:assets\icon.png,logo.png /r:System.Windows.Forms.dll /r:System.Drawing.dll /out:NEXORA.exe src\*.cs
if errorlevel 1 (echo BUILD FAILED) else (echo OK: NEXORA.exe)
pause
