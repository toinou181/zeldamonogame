"""
EXEMPLES D'UTILISATION ET EXTENSION DU JEU
"""

# ===== AJOUTER UN NOUVEL ENNEMI =====
/*
public class BossEnemy : Enemy
{
    private float _phaseChangeCooldown = 0f;
    private int _currentPhase = 1;

    public BossEnemy(Vector2 position) : base(position, EnemyType.Skeleton)
    {
        MaxHealth = 200;
        Health = MaxHealth;
        Speed = 150f;
        Attack = 40;
    }

    public override void Update(GameTime gameTime, Player player, Map map)
    {
        base.Update(gameTime, player, map);
        
        // Changer de phase quand le boss perd la moitié de sa santé
        if (Health < MaxHealth / 2 && _currentPhase == 1)
        {
            _currentPhase = 2;
            Speed *= 1.5f;
            Attack += 10;
        }
    }
}
*/

# ===== IMPLÉMENTER DES POUVOIRS TEMPORAIRES =====
/*
public class PlayerBuffs
{
    public bool IsInvincible { get; set; }
    public bool HasSpeedBoost { get; set; }
    public float InvincibilityTimer { get; set; }
    public float SpeedBoostTimer { get; set; }

    public void Update(GameTime gameTime, Player player)
    {
        if (HasSpeedBoost)
        {
            SpeedBoostTimer -= (float)gameTime.ElapsedGameTime.TotalSeconds;
            if (SpeedBoostTimer <= 0)
            {
                HasSpeedBoost = false;
                player.Speed = 200f; // Vitesse normale
            }
        }

        if (IsInvincible)
        {
            InvincibilityTimer -= (float)gameTime.ElapsedGameTime.TotalSeconds;
            if (InvincibilityTimer <= 0)
            {
                IsInvincible = false;
            }
        }
    }
}
*/

# ===== AJOUTER UN SYSTÈME DE QUÊTES =====
/*
public class Quest
{
    public string Name { get; set; }
    public string Description { get; set; }
    public bool IsCompleted { get; set; }
    public int RewardPoints { get; set; }
    public int RewardGold { get; set; }

    public virtual void OnObjectiveCompleted(Player player)
    {
        IsCompleted = true;
        player.Score += RewardPoints;
    }
}

public class KillEnemyQuest : Quest
{
    public int EnemiesKilled { get; set; }
    public int EnemiesRequired { get; set; }

    public override void OnObjectiveCompleted(Player player)
    {
        EnemiesKilled++;
        if (EnemiesKilled >= EnemiesRequired)
        {
            base.OnObjectiveCompleted(player);
        }
    }
}
*/

# ===== AJOUTER UN SYSTÈME DE SAUVEGARDE =====
/*
using System.IO;
using System.Text.Json;

public class SaveSystem
{
    public class GameSave
    {
        public int PlayerHealth { get; set; }
        public int PlayerScore { get; set; }
        public float PlayerX { get; set; }
        public float PlayerY { get; set; }
        public int EnemiesDefeated { get; set; }
    }

    public static void SaveGame(Player player, int score, int defeated)
    {
        var save = new GameSave
        {
            PlayerHealth = player.Health,
            PlayerScore = score,
            PlayerX = player.Position.X,
            PlayerY = player.Position.Y,
            EnemiesDefeated = defeated
        };

        string json = JsonSerializer.Serialize(save);
        File.WriteAllText("savegame.json", json);
    }

    public static GameSave LoadGame()
    {
        if (!File.Exists("savegame.json"))
            return null;

        string json = File.ReadAllText("savegame.json");
        return JsonSerializer.Deserialize<GameSave>(json);
    }
}
*/

# ===== AJOUTER UN MENU PRINCIPAL =====
/*
public enum GameState { Menu, Playing, Paused, GameOver }

public class MenuScreen
{
    private GameState _currentState = GameState.Menu;
    
    public void HandleMenuInput(KeyboardState state)
    {
        if (state.IsKeyDown(Keys.Return))
        {
            _currentState = GameState.Playing;
        }
    }

    public void DrawMenu(SpriteBatch spriteBatch, SpriteFont font)
    {
        spriteBatch.DrawString(font, "ZELDA MONOGAME", 
            new Vector2(200, 150), Color.White);
        spriteBatch.DrawString(font, "Appuyez sur ENTRÉE pour jouer", 
            new Vector2(150, 250), Color.Gray);
    }
}
*/

# ===== AJOUTER DES PORTAILS VERS D'AUTRES NIVEAUX =====
/*
public class Dungeon
{
    public List<Map> Levels { get; set; }
    public int CurrentLevelIndex { get; set; }

    public void NextLevel()
    {
        CurrentLevelIndex++;
        if (CurrentLevelIndex >= Levels.Count)
        {
            // Gagné!
        }
    }

    public Map GetCurrentLevel()
    {
        return Levels[CurrentLevelIndex];
    }
}
*/

# ===== AJOUTER UN MINI-JEU =====
/*
public class MiniGame
{
    public enum GameType { CoinFlip, RollingDice }
    
    private Random _random = new Random();
    
    public bool PlayCoinFlip(int playerBet)
    {
        int result = _random.Next(2);
        return playerBet == result;
    }

    public int RollDice(int numDice)
    {
        int total = 0;
        for (int i = 0; i < numDice; i++)
        {
            total += _random.Next(1, 7);
        }
        return total;
    }
}
*/
