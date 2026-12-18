@echo off
setlocal
cd /d "%~dp0"
set "CSC=%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
if not exist "%CSC%" set "CSC=%WINDIR%\Microsoft.NET\Framework\v4.0.30319\csc.exe"
"%CSC%" /nologo /target:exe /r:System.Web.Extensions.dll /out:host.exe Sync.cs
if errorlevel 1 goto fail
"%CSC%" /nologo /target:winexe /r:System.Web.Extensions.dll /r:System.Windows.Forms.dll /resource:host.exe,host.exe /out:NexBoard-Sync-Setup.exe Setup.cs
if errorlevel 1 goto fail
del host.exe
echo Build successful.
pause
exit /b 0
:fail
echo Build failed.
pause
exit /b 1
