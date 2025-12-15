@echo off
REM Script de compilation et lancement du jeu Zelda MonoGame pour Windows

setlocal enabledelayedexpansion

echo ===================================
echo Zelda MonoGame - Build ^& Run
echo ===================================
echo.

REM Vérifier si .NET SDK est installé
dotnet --version > nul 2>&1
if errorlevel 1 (
    echo ❌ .NET SDK n'est pas installé!
    echo Veuillez installer .NET 6.0 ou supérieur
    pause
    exit /b 1
)

cd ZeldaGame

echo 📦 Restauration des dépendances...
call dotnet restore
if errorlevel 1 goto :error

echo 🔨 Compilation du projet...
call dotnet build -c Release
if errorlevel 1 goto :error

echo.
echo ===================================
echo ✅ Compilation réussie!
echo ===================================
echo.
echo 🎮 Lancement du jeu...
echo.

call dotnet run -c Release
goto :end

:error
echo.
echo ❌ Erreur lors de la compilation!
pause
exit /b 1

:end
pause
