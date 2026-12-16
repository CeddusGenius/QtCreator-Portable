@echo off
setlocal

set "CSC=C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe"

if not exist "%CSC%" (
    echo [ERREUR] Compilateur C# introuvable : %CSC%
    pause
    exit /b 1
)

if not exist "launcher.cs" (
    echo [ERREUR] Fichier launcher.cs introuvable.
    pause
    exit /b 1
)

:: Extrait automatiquement l'icone depuis qtcreator.exe si qtcreator.ico est absent
if not exist "qtcreator.ico" (
    if exist "App\bin\qtcreator.exe" (
        powershell -NoProfile -Command "Add-Type -AssemblyName System.Drawing; $ico = [System.Drawing.Icon]::ExtractAssociatedIcon('App\bin\qtcreator.exe'); $fs = New-Object IO.FileStream('qtcreator.ico', 'Create'); $ico.Save($fs); $fs.Close()"
    )
)

if exist "qtcreator.ico" (
    "%CSC%" /target:winexe /out:QtCreator_Portable.exe /win32icon:qtcreator.ico launcher.cs
) else (
    "%CSC%" /target:winexe /out:QtCreator_Portable.exe launcher.cs
)

if %errorlevel% equ 0 (
    echo [OK] QtCreator_Portable.exe genere avec succes !
    if exist "qtcreator.ico" del "qtcreator.ico"
) else (
    echo [ERREUR] Echec de la compilation.
)

pause
endlocal
