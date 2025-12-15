using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace PokemonGame.GameStates;

public enum GameStateType
{
    Overworld,
    Battle,
    Menu
}

public abstract class GameState
{
    public abstract GameStateType Type { get; }
    
    public abstract void Update(GameTime gameTime);
    public abstract void Draw(SpriteBatch spriteBatch, GraphicsDevice graphicsDevice);
}
