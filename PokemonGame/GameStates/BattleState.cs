using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using PokemonGame.Models;
using PokemonGame.Systems;

namespace PokemonGame.GameStates;

public enum BattlePhase
{
    Start,
    PlayerTurn,
    EnemyTurn,
    Victory,
    Defeat
}

public class BattleState : GameState
{
    public override GameStateType Type => GameStateType.Battle;
    
    private Player _player;
    private Pokemon _enemyPokemon;
    private Action _onBattleEnd;
    private SpriteFont _font;
    private BattleSystem _battleSystem;
    
    private BattlePhase _phase;
    private int _selectedMoveIndex = 0;
    private List<string> _battleLog = new List<string>();
    private float _messageTimer = 0;
    private bool _waitingForInput = true;
    
    private KeyboardState _previousKeyboardState;
    
    public BattleState(Player player, Pokemon enemyPokemon, Action onBattleEnd, SpriteFont font)
    {
        _player = player;
        _enemyPokemon = enemyPokemon;
        _onBattleEnd = onBattleEnd;
        _font = font;
        _battleSystem = new BattleSystem();
        _phase = BattlePhase.Start;
        
        AddLogMessage($"A wild {_enemyPokemon.Name} appeared!");
        AddLogMessage($"Go! {_player.ActivePokemon.Name}!");
        _phase = BattlePhase.PlayerTurn;
    }
    
    public override void Update(GameTime gameTime)
    {
        var keyboardState = Keyboard.GetState();
        
        if (_messageTimer > 0)
        {
            _messageTimer -= (float)gameTime.ElapsedGameTime.TotalSeconds;
            _previousKeyboardState = keyboardState;
            return;
        }
        
        switch (_phase)
        {
            case BattlePhase.PlayerTurn:
                HandlePlayerTurn(keyboardState);
                break;
            case BattlePhase.EnemyTurn:
                if (_waitingForInput)
                    ExecuteEnemyTurn();
                break;
            case BattlePhase.Victory:
            case BattlePhase.Defeat:
                if (WasKeyJustPressed(Keys.Space, keyboardState) || 
                    WasKeyJustPressed(Keys.Enter, keyboardState))
                {
                    _onBattleEnd();
                }
                break;
        }
        
        _previousKeyboardState = keyboardState;
    }
    
    private void HandlePlayerTurn(KeyboardState keyboardState)
    {
        if (!_waitingForInput)
            return;
        
        var activePokemon = _player.ActivePokemon;
        if (activePokemon == null || activePokemon.Moves.Count == 0)
            return;
        
        // Navigate moves
        if (WasKeyJustPressed(Keys.Up, keyboardState) || WasKeyJustPressed(Keys.W, keyboardState))
            _selectedMoveIndex = Math.Max(0, _selectedMoveIndex - 1);
        if (WasKeyJustPressed(Keys.Down, keyboardState) || WasKeyJustPressed(Keys.S, keyboardState))
            _selectedMoveIndex = Math.Min(activePokemon.Moves.Count - 1, _selectedMoveIndex + 1);
        
        // Select move
        if (WasKeyJustPressed(Keys.Space, keyboardState) || WasKeyJustPressed(Keys.Enter, keyboardState))
        {
            var selectedMove = activePokemon.Moves[_selectedMoveIndex];
            if (selectedMove.CurrentPP > 0)
            {
                ExecutePlayerTurn(selectedMove);
            }
            else
            {
                AddLogMessage($"{selectedMove.Name} has no PP left!");
                _messageTimer = 1.0f;
            }
        }
    }
    
    private void ExecutePlayerTurn(Move move)
    {
        _waitingForInput = false;
        var activePokemon = _player.ActivePokemon;
        
        move.CurrentPP--;
        AddLogMessage($"{activePokemon.Name} used {move.Name}!");
        
        int damage = _battleSystem.CalculateDamage(activePokemon, _enemyPokemon, move);
        
        if (damage > 0)
        {
            _enemyPokemon.TakeDamage(damage);
            float effectiveness = _battleSystem.GetTypeEffectiveness(move.Type, _enemyPokemon.Type);
            string effectivenessMsg = _battleSystem.GetEffectivenessMessage(effectiveness);
            if (!string.IsNullOrEmpty(effectivenessMsg))
                AddLogMessage(effectivenessMsg);
            
            if (_enemyPokemon.IsFainted)
            {
                AddLogMessage($"Wild {_enemyPokemon.Name} fainted!");
                AddLogMessage($"{activePokemon.Name} gained experience!");
                _phase = BattlePhase.Victory;
                AddLogMessage("Press SPACE to continue");
                _messageTimer = 1.0f;
                return;
            }
        }
        else
        {
            AddLogMessage($"{activePokemon.Name}'s attack missed!");
        }
        
        _messageTimer = 1.5f;
        _phase = BattlePhase.EnemyTurn;
    }
    
    private void ExecuteEnemyTurn()
    {
        _waitingForInput = false;
        var activePokemon = _player.ActivePokemon;
        
        // Enemy chooses a random move
        var availableMoves = _enemyPokemon.Moves.FindAll(m => m.CurrentPP > 0);
        if (availableMoves.Count == 0)
        {
            AddLogMessage($"Wild {_enemyPokemon.Name} has no moves left!");
            _phase = BattlePhase.Victory;
            return;
        }
        
        var enemyMove = availableMoves[new Random().Next(availableMoves.Count)];
        enemyMove.CurrentPP--;
        
        AddLogMessage($"Wild {_enemyPokemon.Name} used {enemyMove.Name}!");
        
        int damage = _battleSystem.CalculateDamage(_enemyPokemon, activePokemon, enemyMove);
        
        if (damage > 0)
        {
            activePokemon.TakeDamage(damage);
            float effectiveness = _battleSystem.GetTypeEffectiveness(enemyMove.Type, activePokemon.Type);
            string effectivenessMsg = _battleSystem.GetEffectivenessMessage(effectiveness);
            if (!string.IsNullOrEmpty(effectivenessMsg))
                AddLogMessage(effectivenessMsg);
            
            if (activePokemon.IsFainted)
            {
                AddLogMessage($"{activePokemon.Name} fainted!");
                
                if (!_player.HasAlivePokemon())
                {
                    AddLogMessage("All your Pokemon fainted!");
                    _phase = BattlePhase.Defeat;
                    AddLogMessage("Press SPACE to continue");
                    _messageTimer = 1.0f;
                    return;
                }
                else
                {
                    // In a full implementation, this would switch to the next available Pokemon
                    // For now, we end the battle when the active Pokemon faints
                    AddLogMessage("You fled from battle!");
                    _phase = BattlePhase.Defeat;
                    AddLogMessage("Press SPACE to continue");
                    _messageTimer = 1.0f;
                    return;
                }
            }
        }
        else
        {
            AddLogMessage($"Wild {_enemyPokemon.Name}'s attack missed!");
        }
        
        _messageTimer = 1.5f;
        _phase = BattlePhase.PlayerTurn;
        _waitingForInput = true;
    }
    
    private void AddLogMessage(string message)
    {
        _battleLog.Add(message);
        if (_battleLog.Count > 4)
            _battleLog.RemoveAt(0);
    }
    
    private bool WasKeyJustPressed(Keys key, KeyboardState currentState)
    {
        return currentState.IsKeyDown(key) && !_previousKeyboardState.IsKeyDown(key);
    }
    
    public override void Draw(SpriteBatch spriteBatch, GraphicsDevice graphicsDevice)
    {
        graphicsDevice.Clear(new Color(200, 200, 255)); // Light blue background
        
        spriteBatch.Begin();
        
        var activePokemon = _player.ActivePokemon;
        
        // Draw battle scene
        // Enemy Pokemon (top right)
        DrawPokemonDisplay(spriteBatch, graphicsDevice, _enemyPokemon, new Vector2(550, 100), false);
        
        // Player Pokemon (bottom left)
        if (activePokemon != null)
            DrawPokemonDisplay(spriteBatch, graphicsDevice, activePokemon, new Vector2(150, 300), true);
        
        // Draw battle UI background
        var uiRect = new Rectangle(0, 400, 800, 200);
        spriteBatch.Draw(CreateTexture(graphicsDevice, 1, 1, new Color(50, 50, 50, 220)), uiRect, Color.White);
        
        // Draw battle log
        int logY = 410;
        foreach (var message in _battleLog)
        {
            spriteBatch.DrawString(_font, message, new Vector2(20, logY), Color.White);
            logY += 20;
        }
        
        // Draw move selection in player turn
        if (_phase == BattlePhase.PlayerTurn && _waitingForInput && activePokemon != null)
        {
            int moveY = 500;
            spriteBatch.DrawString(_font, "Select a move:", new Vector2(20, moveY), Color.Yellow);
            moveY += 25;
            
            for (int i = 0; i < activePokemon.Moves.Count; i++)
            {
                var move = activePokemon.Moves[i];
                string moveText = $"{move.Name} (PP: {move.CurrentPP}/{move.PP})";
                Color moveColor = i == _selectedMoveIndex ? Color.Yellow : Color.White;
                string prefix = i == _selectedMoveIndex ? "> " : "  ";
                spriteBatch.DrawString(_font, prefix + moveText, new Vector2(20, moveY), moveColor);
                moveY += 20;
            }
        }
        
        spriteBatch.End();
    }
    
    private void DrawPokemonDisplay(SpriteBatch spriteBatch, GraphicsDevice graphicsDevice, 
        Pokemon pokemon, Vector2 position, bool isPlayer)
    {
        // Draw Pokemon sprite (simple colored box)
        Color spriteColor = GetTypeColor(pokemon.Type);
        var spriteRect = new Rectangle((int)position.X, (int)position.Y, 64, 64);
        spriteBatch.Draw(CreateTexture(graphicsDevice, 1, 1, spriteColor), spriteRect, Color.White);
        
        // Draw info box
        Vector2 infoPos = isPlayer ? 
            new Vector2(position.X - 50, position.Y + 80) : 
            new Vector2(position.X - 50, position.Y - 60);
        
        string name = $"{pokemon.Name} Lv.{pokemon.Level}";
        spriteBatch.DrawString(_font, name, infoPos, Color.White);
        
        // Draw HP bar
        Vector2 hpBarPos = new Vector2(infoPos.X, infoPos.Y + 20);
        int barWidth = 100;
        int barHeight = 10;
        
        // Background
        var hpBgRect = new Rectangle((int)hpBarPos.X, (int)hpBarPos.Y, barWidth, barHeight);
        spriteBatch.Draw(CreateTexture(graphicsDevice, 1, 1, Color.Gray), hpBgRect, Color.White);
        
        // HP fill
        float hpPercent = (float)pokemon.CurrentHP / pokemon.MaxHP;
        int fillWidth = (int)(barWidth * hpPercent);
        Color hpColor = hpPercent > 0.5f ? Color.Green : hpPercent > 0.2f ? Color.Yellow : Color.Red;
        var hpFillRect = new Rectangle((int)hpBarPos.X, (int)hpBarPos.Y, fillWidth, barHeight);
        spriteBatch.Draw(CreateTexture(graphicsDevice, 1, 1, hpColor), hpFillRect, Color.White);
        
        // HP text
        string hpText = $"HP: {pokemon.CurrentHP}/{pokemon.MaxHP}";
        spriteBatch.DrawString(_font, hpText, new Vector2(hpBarPos.X, hpBarPos.Y + 12), Color.White);
    }
    
    private Color GetTypeColor(PokemonType type)
    {
        return type switch
        {
            PokemonType.Fire => new Color(255, 100, 50),
            PokemonType.Water => new Color(50, 150, 255),
            PokemonType.Grass => new Color(100, 200, 100),
            PokemonType.Electric => new Color(255, 220, 50),
            PokemonType.Normal => new Color(180, 180, 150),
            PokemonType.Flying => new Color(150, 180, 255),
            PokemonType.Bug => new Color(160, 180, 50),
            _ => Color.Gray
        };
    }
    
    private Texture2D CreateTexture(GraphicsDevice device, int width, int height, Color color)
    {
        Texture2D texture = new Texture2D(device, width, height);
        Color[] data = new Color[width * height];
        for (int i = 0; i < data.Length; i++)
            data[i] = color;
        texture.SetData(data);
        return texture;
    }
}
