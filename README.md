# Zelda MonoGame

Un jeu d'action-aventure complet inspiré par The Legend of Zelda, développé avec **MonoGame**.

## Fonctionnalités

✅ **Joueur contrôlable** avec mouvements fluides et 4 directions  
✅ **Système de combat** avec attaques directes et zone de dégâts  
✅ **Ennemis intelligents** avec IA de poursuite et patrouille  
✅ **3 types d'ennemis** : Slimes, Goblins, Skeletons  
✅ **Système de santé** avec barre visuelle  
✅ **Carte avec collisions** et obstacles  
✅ **Spawn aléatoire** d'ennemis  
✅ **Système de score** et compteur d'ennemis vaincus  
✅ **Interface utilisateur** complète avec contrôles affichés  

## Contrôles

| Touche | Action |
|--------|--------|
| **Flèches** ou **WASD** | Déplacement |
| **Espace** ou **Z** | Attaquer |
| **ESC** | Quitter le jeu |

## Installation et Lancement

### Prérequis
- .NET 6.0 SDK ou supérieur
- MonoGame Framework 3.8.1

### Compilation
```bash
cd ZeldaGame
dotnet restore
dotnet build
```

### Exécution
```bash
dotnet run
```

## Structure du Projet

```
ZeldaGame/
├── Game1.cs              # Classe principale du jeu
├── Player.cs             # Classe du joueur avec mouvements et combat
├── Enemy.cs              # Classe des ennemis avec IA
├── Map.cs                # Classe de la carte avec collisions
├── GameUtils.cs          # Utilitaires et génération de textures
├── Program.cs            # Point d'entrée
├── ZeldaGame.csproj      # Fichier projet C#
└── Content/
    ├── Content.mgcb      # Pipeline MonoGame
    └── Arial.spritefont  # Police de caractères
```

## Mécanique du Jeu

### Joueur
- 100 PV au départ
- Vitesse de déplacement : 200 pixels/sec
- Dégâts par attaque : 25
- Zone d'attaque directionnelle devant le joueur

### Ennemis
- **Slimes** : 20 PV, 80 px/s, 10 dégâts
- **Goblins** : 35 PV, 120 px/s, 15 dégâts
- **Skeletons** : 50 PV, 100 px/s, 20 dégâts

### Comportement IA
- Poursuite du joueur si détecté (300 px de portée)
- Patrouille aléatoire sinon
- Dégâts au contact avec le joueur

## Développement Futur

- [ ] Système d'inventaire avec armes/items
- [ ] Dialogues et NPCs
- [ ] Musique et effets sonores
- [ ] Plusieurs niveaux/donjons
- [ ] Boss de fin
- [ ] Pouvoirs spéciaux
- [ ] Sauvegarde de progression
- [ ] Menu principal

## Auteur

Développé comme démonstration complète d'un jeu 2D avec MonoGame.

## License

MIT
