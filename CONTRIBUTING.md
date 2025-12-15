# Guide de Contribution - Zelda MonoGame

Merci de votre intérêt pour contribuer au projet Zelda MonoGame! Ce guide vous explique comment bien démarrer.

## 🚀 Setup Développement

### 1. Cloner le Repo
```bash
git clone <repo-url>
cd zeldamonogame
```

### 2. Installer les Dépendances
```bash
cd ZeldaGame
dotnet restore
```

### 3. Build & Test
```bash
dotnet build
dotnet run
```

## 📝 Avant de Contribuer

- Lisez `README.md` pour comprendre le projet
- Consultez `ARCHITECTURE.md` pour la structure
- Regardez `EXTENSIONS.md` pour les patterns
- Vérifiez les issues ouvertes pour les tâches

## 🎯 Types de Contributions

### 🐛 Rapporter un Bug
1. **Vérifiez** qu'il n'existe pas déjà
2. **Créez une issue** avec:
   - Titre clair et concis
   - Description détaillée
   - Étapes pour reproduire
   - OS, version .NET, screenshot si pertinent
3. **Attendez le feedback**

### 🎨 Ajouter une Feature
1. **Créez une issue** pour discuter l'idée
2. **Attendez l'approbation** (fork = ok, mais mieux de demander)
3. **Implémentez** la feature
4. **Testez** correctement
5. **Proposez une PR**

### 📖 Améliorer la Docs
- Corrections de typos
- Clarifications
- Nouveaux exemples
- Traductions

## 💻 Workflow de Code

### Branche Principale
- `main` = version stable, jouable
- Chaque PR doit être testée avant merge

### Créer une Feature
```bash
# 1. Créer une branche
git checkout -b feature/ma-feature

# 2. Coder & commit régulièrement
git commit -m "Description courte"

# 3. Pousser et faire une PR
git push origin feature/ma-feature
```

### Noms de Branches
- `feature/mon-feature` - Nouvelle fonctionnalité
- `fix/mon-bug` - Correction de bug
- `docs/mon-doc` - Documentation
- `perf/optimisation` - Performance

## ✅ Standards de Code

### Style C#
```csharp
// Noms de classes: PascalCase
public class MonClasse { }

// Noms de méthodes: PascalCase
public void MaMethode() { }

// Noms de variables: camelCase
private int maVariable;

// Constantes: UPPER_CASE
private const float MA_CONSTANTE = 1.5f;
```

### Commentaires
```csharp
// Commentaire pour une ligne
/* Multi-ligne 
   commentaire */

// Documentation XML
/// <summary>
/// Description de la méthode
/// </summary>
public void MaMethode() { }
```

### Indentation
- **4 espaces** (pas de tabs)
- Toujours utiliser des accolades `{ }`

### Longueur de Ligne
- Max 100 caractères (soft), 120 (hard)
- Une instruction par ligne

## 🔄 Processus de PR

### Avant de Proposer
1. ✅ Code testé et fonctionnel
2. ✅ Pas de warnings de compilation
3. ✅ Commentaires explicatifs si nécessaire
4. ✅ Documentation mise à jour
5. ✅ Pas de fichiers secrets/personnels

### Message de PR
```
Title: Courte description de ce que change la PR

Description:
- Pourquoi cette PR?
- Quoi a changé?
- Comment l'utiliser?
- Bugs connus?

Fixes #123 (si référence à une issue)
```

### Après la PR
- Répondez aux commentaires dans 48h
- Acceptez et intégrez les suggestions
- Rebasez si nécessaire

## 🧪 Tests

### Comment Tester

```bash
# Build la release
dotnet build -c Release

# Lance le jeu
dotnet run

# Teste les scénarios clés:
```

#### Scénarios de Test

1. **Mouvements**
   - Tester les 4 directions
   - WASD et Flèches
   - Diagonales
   - Collisions avec murs

2. **Combat**
   - Attaquer un ennemi
   - Vérifier les dégâts
   - Cooldown d'attaque
   - Ennemi prend dégâts
   - Ennemi meurt et disparaît

3. **Ennemis**
   - IA de poursuite
   - IA de patrouille
   - Respawn automatique
   - Dégâts au contact

4. **Interface**
   - Score s'affiche
   - Santé diminue
   - Barre de santé visuelle
   - Compteur d'ennemis

5. **Performance**
   - Pas de lag notable
   - Compilation rapide (<5s)

## 📚 Structure pour Contribuer

### Ajouter un Nouvel Ennemi

1. **Créer la classe** (exemple: `DragonEnemy.cs`)
```csharp
public class DragonEnemy : Enemy
{
    public DragonEnemy(Vector2 position) : base(position, EnemyType.Skeleton)
    {
        MaxHealth = 300;
        Health = MaxHealth;
        Speed = 150f;
        Attack = 50;
    }
    
    // Override des méthodes si nécessaire
}
```

2. **Enregistrer** dans `Game1.cs`
```csharp
private void SpawnEnemies(int count)
{
    // Ajouter le nouveau type
}
```

3. **Tester** que le jeu fonctionne

### Ajouter un Nouvel Item

1. **Ajouter l'enum** dans `Inventory.cs`
2. **Implémenter la logique** d'effet
3. **Intégrer** dans le jeu
4. **Tester** la collecte et l'utilisation

### Ajouter un Niveau

1. **Créer une nouvelle classe** `Level2.cs` (hérite de `Map`)
2. **Implémenter** `GenerateMap()`
3. **Enregistrer** dans `Game1.cs`
4. **Tester** la navigation

## 🎓 Ressources

- **C#**: https://learn.microsoft.com/en-us/dotnet/csharp/
- **MonoGame**: https://docs.monogame.net/
- **Patterns**: https://github.com/MonoGame/MonoGame/tree/develop/MonoGame.Framework
- **Game Dev**: https://gamedev.stackexchange.com/

## ❓ Questions?

- Consultez la documentation
- Posez une question sur une issue
- Communiquez sur le forum

## 📋 Checklist Avant de Submit

- [ ] Code compilé sans warnings
- [ ] Jeu testé et fonctionne
- [ ] Pas de fichiers temporaires committos
- [ ] Commentaires en français/anglais cohérents
- [ ] Documentation mise à jour si nécessaire
- [ ] Message de commit clair
- [ ] Feature complètement implémentée

## 🏆 Bonnes Pratiques

✅ **DO:**
- Petit commits focalisés
- Messages de commit explicites
- Tests avant submit
- Communication avec mainteneurs
- Respect du code existant

❌ **DON'T:**
- Gros refactoring sans demander
- Casser les tests existants
- Ajouter des dépendances majeures sans raison
- Ignorer les commentaires de review
- Pousser du code non-testé

## 🎉 Merci!

Chaque contribution compte! Que ce soit du code, de la doc ou des bug reports - merci de rendre Zelda MonoGame meilleur!

---

Besoin d'aide? Posez une question! 🚀
