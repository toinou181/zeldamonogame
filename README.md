# Pokémon MonoGame

Un jeu Pokémon complet créé avec MonoGame en C#.

## Description

Ce projet est une implémentation fonctionnelle d'un jeu de style Pokémon avec :
- Un système de combat au tour par tour
- Des rencontres aléatoires dans les hautes herbes
- Un système de types de Pokémon avec des forces et faiblesses
- Une gestion de l'équipe de Pokémon
- Des barres de vie, PP (points de pouvoir) et animations de combat

## Fonctionnalités

### Système de Jeu
- **Monde ouvert** : Déplacez-vous librement dans le monde avec WASD ou les flèches directionnelles
- **Rencontres sauvages** : Marchez dans les hautes herbes pour rencontrer des Pokémon sauvages
- **Combat au tour par tour** : Combattez les Pokémon sauvages avec vos attaques
- **Système de types** : Les types de Pokémon (Feu, Eau, Plante, etc.) affectent l'efficacité des attaques
- **Gestion de l'équipe** : Collectionnez jusqu'à 6 Pokémon dans votre équipe

### Pokémon Disponibles
- **Pokémon de départ** : Salamèche (Charmander) - Type Feu
- **Pokémon sauvages** : Rattata, Roucool (Pidgey), Chenipan (Caterpie), Aspicot (Weedle), Nosferapti (Zubat)

### Système de Combat
- 4 attaques par Pokémon maximum
- Système de PP (Points de Pouvoir) pour chaque attaque
- Calcul de dégâts basé sur :
  - Niveau du Pokémon
  - Statistiques d'attaque et de défense
  - Puissance de l'attaque
  - Efficacité du type
  - Facteur aléatoire
- Messages d'efficacité ("C'est super efficace!", "C'est pas très efficace...")

## Contrôles

### Mode Monde
- **WASD** ou **Flèches directionnelles** : Déplacer le personnage
- **ESC** : Quitter le jeu

### Mode Combat
- **Flèche Haut/Bas** ou **W/S** : Sélectionner une attaque
- **Espace** ou **Entrée** : Confirmer la sélection d'une attaque
- **ESC** : Quitter le jeu

## Structure du Projet

```
PokemonGame/
├── Models/              # Modèles de données
│   ├── Pokemon.cs      # Classe Pokémon avec stats et HP
│   ├── Move.cs         # Classe Attaque avec PP et puissance
│   ├── PokemonType.cs  # Énumération des types
│   └── MoveType.cs     # Types d'attaques (Physique/Spécial/Statut)
├── GameStates/         # États du jeu
│   ├── GameState.cs    # Classe abstraite de base
│   ├── GameStateManager.cs  # Gestionnaire d'états
│   ├── OverworldState.cs    # État du monde ouvert
│   └── BattleState.cs       # État de combat
├── Systems/            # Systèmes de jeu
│   ├── Player.cs       # Données du joueur
│   ├── BattleSystem.cs # Logique de combat
│   └── PokemonDatabase.cs  # Base de données de Pokémon
└── Content/           # Assets du jeu
    └── DefaultFont.spritefont  # Police de caractères
```

## Compilation et Exécution

### Prérequis
- .NET SDK 9.0 ou supérieur
- MonoGame Framework 3.8+

### Installation
```bash
# Cloner le dépôt
git clone https://github.com/toinou181/zeldamonogame.git
cd zeldamonogame

# Note: Le nom du dépôt est "zeldamonogame" mais contient un jeu Pokémon

# Restaurer les dépendances
dotnet restore

# Compiler le projet
dotnet build

# Exécuter le jeu
cd PokemonGame
dotnet run
```

### Tests
Le projet inclut des tests pour valider la logique du jeu :
```bash
# Exécuter les tests
cd PokemonGameTests
dotnet run
```

Les tests couvrent :
- Création de Pokémon
- Système de combat et calcul de dégâts
- Efficacité des types
- Système de joueur et gestion de l'équipe
- Base de données de Pokémon

## Technologies Utilisées

- **MonoGame 3.8** - Framework de jeu multiplateforme
- **.NET 9.0** - Plateforme de développement
- **C#** - Langage de programmation

## Améliorations Futures

Voici quelques idées pour étendre le jeu :
- Ajouter plus de Pokémon avec des sprites personnalisés
- Implémenter un système de capture de Pokémon
- Ajouter des objets (Potions, Pokéballs)
- Créer un système de sauvegarde
- Ajouter de la musique et des effets sonores
- Implémenter l'évolution des Pokémon
- Créer plusieurs zones avec différents Pokémon
- Ajouter des dresseurs PNJ
- Implémenter un système de niveaux et d'expérience

## Licence

Ce projet est à but éducatif et démo. Les concepts Pokémon appartiennent à Nintendo/Game Freak/The Pokémon Company.

## Auteur

Créé avec MonoGame pour démonstration de développement de jeu.
