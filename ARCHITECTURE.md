# Architecture du Jeu Zelda MonoGame

## Vue d'ensemble

Le jeu est structuré avec une architecture modulaire basée sur les classes principales suivantes :

### Classes Principales

#### `Game1.cs`
- **Responsabilité** : Classe principale héritant de `Game` (MonoGame)
- **Rôle** : Gère la boucle de jeu principale, Update et Draw
- **Fonctionnalités** :
  - Gestion de l'initialisation du jeu
  - Chargement des ressources
  - Gestion du combat
  - Détection des collisions
  - Rendu de l'interface utilisateur

```csharp
protected override void Update(GameTime gameTime) { }
protected override void Draw(GameTime gameTime) { }
protected override void LoadContent() { }
```

#### `Player.cs`
- **Responsabilité** : Gère le personnage jouable
- **Attributs** :
  - Position, vélocité, santé
  - Vitesse de mouvement, dégâts
  - Direction d'orientation (Up, Down, Left, Right)
- **Méthodes clés** :
  - `HandleInput()` : Traite les entrées clavier
  - `Update()` : Met à jour la position et la collision
  - `Draw()` : Affiche le joueur avec animation
  - `TakeDamage()` : Réduit la santé
  - `Heal()` : Restaure la santé

#### `Enemy.cs`
- **Responsabilité** : Gère les ennemis et leur IA
- **Types** : Slime, Goblin, Skeleton
- **Attributs** :
  - Position, santé, type
  - Vitesse, dégâts
  - Plage de détection (300px)
- **Comportement IA** :
  - Détection du joueur dans la plage
  - Poursuite si détecté
  - Patrouille aléatoire sinon
  - Mouvement avec collision

#### `Map.cs`
- **Responsabilité** : Gère la carte et les collisions
- **Fonctionnalités** :
  - Génération procédurale de la carte
  - Système de tuiles (2 types : herbe, mur)
  - Gestion des collisions
  - Points de spawn aléatoires pour les ennemis

#### `Inventory.cs`
- **Responsabilité** : Gère l'inventaire du joueur
- **Items disponibles** :
  - Sword, Bow, Bomb, Key, Heart, Rupee
- **Limites** : Max 999 rupees, 9 clés

#### `PowerUp.cs`
- **Responsabilité** : Gère les pouvoirs temporaires
- **Types** :
  - HealthBoost, AttackBoost, SpeedBoost, Invincibility

#### `GameUtils.cs`
- **Responsabilité** : Utilitaires et génération de textures
- **Fonctions** :
  - `CreatePlayerTexture()` : Génère le spritesheet du joueur
  - `CreateEnemyTexture()` : Génère le spritesheet des ennemis
  - `CreateTileTexture()` : Génère les tuiles de la carte

#### `GameConfig.cs`
- **Responsabilité** : Configuration centralisée du jeu
- **Contenu** :
  - Paramètres de l'écran
  - Valeurs de difficulté
  - Constantes de jeu (vitesse, dégâts, etc.)

## Diagramme de Dépendances

```
Game1 (Main Loop)
├── Player
├── Enemy (List)
├── Map
├── Inventory
├── PowerUp (List)
├── SoundManager
└── GameUtils
```

## Flux de Jeu

### Boucle Principale

```
Initialize()
    ↓
LoadContent()
    ↓
Update() - Chaque frame
    ├── Input du joueur
    ├── Mise à jour ennemis
    ├── Gestion combat
    ├── Vérification collisions
    ├── Respawn ennemis
    └── Update UI
    ↓
Draw() - Chaque frame
    ├── Map
    ├── Ennemis
    ├── Joueur
    └── UI
```

### Système de Combat

1. Le joueur appuie sur Espace/Z
2. Une zone d'attaque est créée devant le joueur
3. Les ennemis dans la zone subissent des dégâts
4. Un cooldown d'attaque empêche les attaques rapides

```
Attack Input
    ↓
Create Attack Area (based on direction)
    ↓
Check Enemies in Area
    ↓
Apply Damage
    ↓
Start Cooldown
```

### Système d'IA des Ennemis

```
Per Frame:
    ├── Calculate distance to player
    ├── If distance < detection range
    │   └── Move towards player
    └── Else
        └── Random patrol
    
    └── Check collision with tiles
        └── Update position if valid
```

## States et Énumérations

### Player.Direction
```csharp
enum Direction { Up, Down, Left, Right }
```

### Enemy.EnemyType
```csharp
enum EnemyType { Slime, Goblin, Skeleton }
```

### PowerUp.PowerType
```csharp
enum PowerType { HealthBoost, AttackBoost, SpeedBoost, Invincibility }
```

### Inventory.ItemType
```csharp
enum ItemType { Sword, Bow, Bomb, Key, Heart, Rupee }
```

## Gestion de la Mémoire

- Les textures sont chargées une fois dans `LoadContent()`
- Les ennemis vaincus sont supprimés de la liste
- Les projectiles/effets temporaires sont supprimés quand leur durée expire
- Pas de fuites mémoire identifiées avec le garbage collector .NET

## Performance

- **FPS cible** : 60 FPS (fixe dans MonoGame par défaut)
- **Optimisations** :
  - Pas de shadow casting complexe
  - Collisions basées sur les rectangles (rapide)
  - Sprite batching pour le rendu

## Points d'Extension

Pour ajouter de nouvelles fonctionnalités, voir le fichier `EXTENSIONS.md` avec des exemples de code pour :
- Nouveaux types d'ennemis et boss
- Système de quêtes
- Sauvegarde et chargement
- Menu principal
- Nouveaux niveaux/donjons
