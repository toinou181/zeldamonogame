#!/bin/bash

# Script de compilation et lancement du jeu Zelda MonoGame

set -e

echo "==================================="
echo "Zelda MonoGame - Build & Run"
echo "==================================="
echo ""

# Vérifier si .NET SDK est installé
if ! command -v dotnet &> /dev/null; then
    echo "❌ .NET SDK n'est pas installé!"
    echo "Veuillez installer .NET 6.0 ou supérieur"
    exit 1
fi

cd ZeldaGame

echo "📦 Restauration des dépendances..."
dotnet restore

echo "🔨 Compilation du projet..."
dotnet build -c Release

echo ""
echo "==================================="
echo "✅ Compilation réussie!"
echo "==================================="
echo ""
echo "🎮 Lancement du jeu..."
echo ""

dotnet run -c Release
