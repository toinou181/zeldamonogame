using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using PokemonGame.GameStates;
using PokemonGame.Systems;
using PokemonGame.Models;

namespace PokemonGame;

public class Game1 : Game
{
    private GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch;
    private SpriteFont _font;
    
    private GameStateManager _stateManager;
    private Player _player;

    public Game1()
    {
        _graphics = new GraphicsDeviceManager(this);
        _graphics.PreferredBackBufferWidth = 800;
        _graphics.PreferredBackBufferHeight = 600;
        Content.RootDirectory = "Content";
        IsMouseVisible = true;
        Window.Title = "Pokemon MonoGame";
    }

    protected override void Initialize()
    {
        _stateManager = new GameStateManager();
        _player = new Player();
        
        // Give player a starter Pokemon
        var starterPokemon = PokemonDatabase.CreateStarterPokemon("Charmander", PokemonType.Fire);
        _player.AddPokemon(starterPokemon);

        base.Initialize();
    }

    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);
        
        // Create a default font
        _font = CreateDefaultFont(GraphicsDevice);
        
        // Start in overworld
        var overworldState = new OverworldState(_player, (newState) => {
            _stateManager.ChangeState(newState);
        }, _font);
        _stateManager.PushState(overworldState);
    }

    protected override void Update(GameTime gameTime)
    {
        if (Keyboard.GetState().IsKeyDown(Keys.Escape))
            Exit();

        _stateManager.CurrentState?.Update(gameTime);

        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.Black);

        _stateManager.CurrentState?.Draw(_spriteBatch, GraphicsDevice);

        base.Draw(gameTime);
    }
    
    private SpriteFont CreateDefaultFont(GraphicsDevice graphicsDevice)
    {
        // Create a simple bitmap font
        var fontTexture = new Texture2D(graphicsDevice, 128, 128);
        var fontData = new Color[128 * 128];
        for (int i = 0; i < fontData.Length; i++)
            fontData[i] = Color.White;
        fontTexture.SetData(fontData);
        
        // For now, we'll create a basic sprite font
        // In a real game, you'd load this from Content
        return Content.Load<SpriteFont>("DefaultFont");
    }
}
