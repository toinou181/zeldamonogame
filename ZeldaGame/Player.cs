using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace ZeldaGame
{
    public class Player
    {
        public Vector2 Position { get; set; }
        public Vector2 Velocity { get; set; }
        public int Health { get; set; }
        public int MaxHealth { get; set; }
        public float Speed { get; set; }
        public int Attack { get; set; }
        public Rectangle CollisionBox { get; set; }
        public Direction FacingDirection { get; set; }
        
        // Animation
        private Texture2D _texture;
        private int _spriteSize = 32;
        private int _frameIndex = 0;
        private int _frameCounter = 0;
        private const int FRAME_DELAY = 10;
        
        public enum Direction { Up, Down, Left, Right }

        public Player(Vector2 startPosition)
        {
            Position = startPosition;
            Velocity = Vector2.Zero;
            MaxHealth = 100;
            Health = MaxHealth;
            Speed = 200f;
            Attack = 25;
            FacingDirection = Direction.Down;
        }

        public void LoadContent(Texture2D texture)
        {
            _texture = texture;
        }

        public void Update(GameTime gameTime, Map map)
        {
            HandleInput();
            
            // Appliquer la vitesse
            Position += Velocity * (float)gameTime.ElapsedGameTime.TotalSeconds;
            
            // Vérifier les collisions
            CollisionBox = new Rectangle((int)Position.X, (int)Position.Y, _spriteSize, _spriteSize);
            if (map != null && map.IsColliding(CollisionBox))
            {
                Position -= Velocity * (float)gameTime.ElapsedGameTime.TotalSeconds;
                CollisionBox = new Rectangle((int)Position.X, (int)Position.Y, _spriteSize, _spriteSize);
            }
            
            // Réinitialiser la vélocité si aucune entrée
            if (Keyboard.GetState().GetPressedKeys().Length == 0)
            {
                Velocity = Vector2.Zero;
            }
            
            // Mettre à jour l'animation
            _frameCounter++;
            if (_frameCounter >= FRAME_DELAY)
            {
                _frameCounter = 0;
                _frameIndex = (_frameIndex + 1) % 4;
            }
        }

        private void HandleInput()
        {
            KeyboardState state = Keyboard.GetState();
            Vector2 newVelocity = Vector2.Zero;
            
            if (state.IsKeyDown(Keys.Up) || state.IsKeyDown(Keys.W))
            {
                newVelocity.Y = -Speed;
                FacingDirection = Direction.Up;
            }
            if (state.IsKeyDown(Keys.Down) || state.IsKeyDown(Keys.S))
            {
                newVelocity.Y = Speed;
                FacingDirection = Direction.Down;
            }
            if (state.IsKeyDown(Keys.Left) || state.IsKeyDown(Keys.A))
            {
                newVelocity.X = -Speed;
                FacingDirection = Direction.Left;
            }
            if (state.IsKeyDown(Keys.Right) || state.IsKeyDown(Keys.D))
            {
                newVelocity.X = Speed;
                FacingDirection = Direction.Right;
            }
            
            Velocity = newVelocity;
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            if (_texture == null) return;
            
            int frameY = (int)FacingDirection;
            Rectangle sourceRect = new Rectangle(
                _frameIndex * _spriteSize,
                frameY * _spriteSize,
                _spriteSize,
                _spriteSize
            );
            
            spriteBatch.Draw(_texture, Position, sourceRect, Color.White);
        }

        public void TakeDamage(int damage)
        {
            Health -= damage;
            if (Health < 0) Health = 0;
        }

        public void Heal(int amount)
        {
            Health += amount;
            if (Health > MaxHealth) Health = MaxHealth;
        }
    }
}
