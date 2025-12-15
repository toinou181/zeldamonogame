# Guide de Démarrage Rapide - Zelda MonoGame

## 🎮 Bienvenue!

Vous avez maintenant un jeu Zelda complet et jouable avec MonoGame! Voici comment l'utiliser.

## 📋 Pré-requis

- **.NET 8.0** ou supérieur (SDK)
- **Linux, Windows, ou macOS**
- Une fenêtre graphique (X11 sur Linux)

Vérifiez votre version:
```bash
dotnet --version
```

## 🚀 Lancer le Jeu

### Option 1: Script automatique (Linux)
```bash
chmod +x build_and_run.sh
./build_and_run.sh
```

### Option 2: Script automatique (Windows)
```cmd
build_and_run.bat
```

### Option 3: Manuel
```bash
cd ZeldaGame
dotnet restore
dotnet build
dotnet run
```

## 🎯 Objectif du Jeu

- **Combattre** les ennemis (Slimes, Goblins, Skeletons)
- **Survivre** le plus longtemps possible
- **Accumuler** le maximum de points
- **Progresser** dans la difficulté croissante

## 🕹️ Contrôles

| Touche | Action |
|--------|--------|
| **↑ Haut** | Monter |
| **↓ Bas** | Descendre |
| **← Gauche** | Aller à gauche |
| **→ Droite** | Aller à droite |
| **W, A, S, D** | Alternative pour se déplacer |
| **Espace** ou **Z** | Attaquer dans la direction regardée |
| **ESC** | Quitter le jeu |

## 💻 Structure des Fichiers

```
ZeldaGame/
│
├── Player.cs              # Logique du joueur
├── Enemy.cs               # Logique des ennemis et IA
├── Map.cs                 # Génération et gestion des niveaux
├── Inventory.cs           # Système d'inventaire
├── PowerUp.cs             # Pouvoirs temporaires
├── SoundManager.cs        # Gestion des sons
├── GameConfig.cs          # Configuration centralisée
├── GameUtils.cs           # Utilitaires et génération de textures
├── Game1.cs               # Boucle principale du jeu
├── Program.cs             # Point d'entrée
│
├── Content/
│   ├── Content.mgcb       # Configuration du contenu
│   └── Arial.spritefont   # Ressource de police
│
└── ZeldaGame.csproj       # Configuration du projet
```

## 🎨 Éléments du Jeu

### Personnage Joueur
- **PV**: 100
- **Attaque**: 25 dégâts
- **Vitesse**: 200 pixels/sec
- **Animation**: 4 directions, 4 frames chacun

### Ennemis

#### Slime 🟥
- PV: 20
- Attaque: 10
- Vitesse: 80 px/sec
- Points: 100

#### Goblin 🟩
- PV: 35
- Attaque: 15
- Vitesse: 120 px/sec
- Points: 150

#### Skeleton 🟨
- PV: 50
- Attaque: 20
- Vitesse: 100 px/sec
- Points: 200

### Système de Combat

```
Appuyez Espace
    ↓
Zone d'attaque créée
    ↓
Ennemis dans la zone prennent dégâts
    ↓
Cooldown de 0.5 sec avant prochaine attaque
```

## 🏆 Système de Points

Chaque ennemi vaincu récompense:
- Slime: 100 points
- Goblin: 150 points
- Skeleton: 200 points

Votre score total s'affiche en haut à gauche.

## 🐛 Dépannage

### Le jeu ne se lance pas
```
❌ Erreur: Pas de fenêtre graphique
✅ Solution: Assurez-vous que X11 ou une autre interface graphique est disponible
```

### Compilation échoue
```
❌ Erreur: MonoGame non trouvé
✅ Solution: Exécutez `dotnet restore` dans ZeldaGame/
```

### Le jeu crash au lancement
```
❌ Erreur: ALSA/Audio
✅ Solution: Les erreurs audio sur Linux peuvent être ignorées
Le jeu doit fonctionner sans son
```

## 📚 Développement Futur

Voir `EXTENSIONS.md` pour des exemples de:
- Ajouter de nouveaux ennemis et boss
- Implémenter un système de quêtes
- Ajouter un menu principal
- Créer plusieurs niveaux/donjons
- Système de sauvegarde
- Dialogues et NPCs

## 🔧 Architecture Détaillée

Voir `ARCHITECTURE.md` pour:
- Diagrammes de dépendances
- Flux du jeu
- Système d'IA
- Points d'extension

## 📝 Code Source

Tous les fichiers source sont bien commentés. Visitez:
- `ZeldaGame.csproj` pour les dépendances
- `Game1.cs` pour la boucle principale
- Chaque classe pour son domaine spécifique

## 🎓 Apprentissage

Ce projet démontre:
- ✅ Architecture orientée objet (OOP)
- ✅ Gestion d'état et animati on
- ✅ Système de collision
- ✅ Boucle de jeu (Update/Draw)
- ✅ Gestion d'IA basique
- ✅ Gestion des textures et rendu
- ✅ Entrées utilisateur (Keyboard)

## 📞 Support

Pour plus d'aide sur MonoGame:
- Documentation: https://docs.monogame.net/
- Forum: https://community.monogame.net/
- GitHub: https://github.com/MonoGame/MonoGame

## 📄 License

Ce projet est sous licence MIT. Utilisez-le librement!

---

**Bon jeu! 🎮** Amusez-vous bien et n'hésitez pas à étendre le jeu avec vos propres idées!
