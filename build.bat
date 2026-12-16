@echo off
setlocal
set CSC=C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe

if not exist "%CSC%" (
    echo Error: C# compiler tidak ditemukan di %CSC%
    pause
    exit /b 1
)

echo Mengompilasi AutoClicker.exe...
"%CSC%" /nologo /target:winexe /platform:x64 /optimize+ /out:"%~dp0AutoClicker.exe" /r:System.dll /r:System.Drawing.dll /r:System.Windows.Forms.dll "%~dp0AutoClicker.cs"

if errorlevel 1 (
    echo Kompilasi gagal!
    pause
    exit /b 1
)

echo Berhasil! AutoClicker.exe siap digunakan.
endlocal
