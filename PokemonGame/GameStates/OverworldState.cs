using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using PokemonGame.Systems;

namespace PokemonGame.GameStates;

public class OverworldState : GameState
{
    public override GameStateType Type => GameStateType.Overworld;
    
    private Player _player;
    private Random _random = new Random();
    private float _moveSpeed = 2f;
    private int _stepCounter = 0;
    private Action<GameState> _onStateChange;
    private SpriteFont _font;
    
    private KeyboardState _previousKeyboardState;
    
    public OverworldState(Player player, Action<GameState> onStateChange, SpriteFont font)
    {
        _player = player;
        _onStateChange = onStateChange;
        _font = font;
    }
    
    public override void Update(GameTime gameTime)
    {
        var keyboardState = Keyboard.GetState();
        Vector2 movement = Vector2.Zero;
        
        if (keyboardState.IsKeyDown(Keys.Up) || keyboardState.IsKeyDown(Keys.W))
            movement.Y -= 1;
        if (keyboardState.IsKeyDown(Keys.Down) || keyboardState.IsKeyDown(Keys.S))
            movement.Y += 1;
        if (keyboardState.IsKeyDown(Keys.Left) || keyboardState.IsKeyDown(Keys.A))
            movement.X -= 1;
        if (keyboardState.IsKeyDown(Keys.Right) || keyboardState.IsKeyDown(Keys.D))
            movement.X += 1;
        
        if (movement != Vector2.Zero)
        {
            movement.Normalize();
            _player.Position += movement * _moveSpeed;
            
            // Keep player in bounds
            _player.Position = new Vector2(
                Math.Clamp(_player.Position.X, 0, 800 - 32),
                Math.Clamp(_player.Position.Y, 0, 600 - 32)
            );
            
            // Random encounter check (on grass)
            if (IsInGrass(_player.Position))
            {
                _stepCounter++;
                if (_stepCounter > 30 && _random.Next(100) < 10) // 10% chance after 30 steps
                {
                    _stepCounter = 0;
                    TriggerBattle();
                }
            }
        }
        
        _previousKeyboardState = keyboardState;
    }
    
    private bool IsInGrass(Vector2 position)
    {
        // Simple grass area: center of the screen
        return position.X > 200 && position.X < 600 && position.Y > 150 && position.Y < 450;
    }
    
    private void TriggerBattle()
    {
        var wildPokemon = PokemonDatabase.GetRandomWildPokemon();
        var battleState = new BattleState(_player, wildPokemon, () => {
            _onStateChange(this);
        }, _font);
        _onStateChange(battleState);
    }
    
    public override void Draw(SpriteBatch spriteBatch, GraphicsDevice graphicsDevice)
    {
        graphicsDevice.Clear(new Color(100, 180, 100)); // Green background
        
        spriteBatch.Begin();
        
        // Draw grass area
        var grassRect = new Rectangle(200, 150, 400, 300);
        spriteBatch.Draw(CreateTexture(graphicsDevice, 1, 1, new Color(60, 120, 60)), grassRect, Color.White);
        
        // Draw player
        var playerRect = new Rectangle((int)_player.Position.X, (int)_player.Position.Y, 32, 32);
        spriteBatch.Draw(CreateTexture(graphicsDevice, 1, 1, Color.Red), playerRect, Color.White);
        
        // Draw UI
        string instruction = "Use WASD or Arrow Keys to move\nWalk in the grass to find wild Pokemon!";
        spriteBatch.DrawString(_font, instruction, new Vector2(10, 10), Color.White);
        
        // Draw party info
        int y = 500;
        spriteBatch.DrawString(_font, "Your Party:", new Vector2(10, y), Color.White);
        y += 20;
        foreach (var pokemon in _player.Party)
        {
            string info = $"{pokemon.Name} Lv.{pokemon.Level} HP:{pokemon.CurrentHP}/{pokemon.MaxHP}";
            Color color = pokemon.IsFainted ? Color.Gray : Color.White;
            spriteBatch.DrawString(_font, info, new Vector2(10, y), color);
            y += 20;
        }
        
        spriteBatch.End();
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
