@echo off
setlocal
cd /d "%~dp0"

set "FW=%WINDIR%\Microsoft.NET\Framework64\v4.0.30319"
set "OPTS="
if not exist app.ico (
    echo FALHOU: falta o arquivo app.ico ^(icone do app^) nesta pasta
    exit /b 1
)
set "OPTS=%OPTS% /win32icon:app.ico"
if exist app.manifest set "OPTS=%OPTS% /win32manifest:app.manifest"
if not exist bin mkdir bin

"%FW%\csc.exe" /nologo /target:winexe /optimize+ /codepage:65001 /resource:logo.png,logo.png /out:"bin\Configurar Dota 2.exe" /lib:"%FW%\WPF" /r:System.Windows.Forms.dll /r:System.Drawing.dll /r:System.Xml.dll /r:System.Core.dll /r:PresentationCore.dll /r:WindowsBase.dll /r:System.Xaml.dll %OPTS% /recurse:*.cs
if errorlevel 1 (
    echo FALHOU
    exit /b 1
)
echo OK: %~dp0bin\Configurar Dota 2.exe
