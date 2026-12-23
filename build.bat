@echo off
setlocal

set "CSC=C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe"

if not exist "%CSC%" (
    echo [ERREUR] csc.exe introuvable.
    pause
    exit /b 1
)

if not exist "launcher.cs" (
    echo [ERREUR] launcher.cs introuvable.
    pause
    exit /b 1
)

if exist "App\bin\qtcreator.exe" (
    if exist "extract.cs" (
        "%CSC%" /nologo /out:extract.exe extract.cs
        extract.exe "App\bin\qtcreator.exe" "qtcreator.ico"
        del extract.exe
    ) else (
        echo [ATTENTION] extract.cs introuvable.
    )
) else (
    echo [ATTENTION] App\bin\qtcreator.exe introuvable.
)

if exist "qtcreator.ico" (
    echo [OK] Icone extraite. Compilation avec icone...
    "%CSC%" /nologo /target:winexe /out:QtCreator_Portable.exe /win32icon:qtcreator.ico launcher.cs
    del "qtcreator.ico"
) else (
    echo [INFO] Icone non extraite. Compilation standard...
    "%CSC%" /nologo /target:winexe /out:QtCreator_Portable.exe launcher.cs
)

if %errorlevel% equ 0 (
    echo [SUCCES] QtCreator_Portable.exe cree !
) else (
    echo [ERREUR] Echec de compilation.
)

pause
endlocal
