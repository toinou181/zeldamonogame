using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;

namespace ZeldaGame
{
    public class Enemy
    {
        public Vector2 Position { get; set; }
        public int Health { get; set; }
        public int MaxHealth { get; set; }
        public float Speed { get; set; }
        public int Attack { get; set; }
        public Rectangle CollisionBox { get; set; }
        public EnemyType Type { get; set; }
        
        private Texture2D _texture;
        private int _spriteSize = 32;
        private int _frameIndex = 0;
        private int _frameCounter = 0;
        private const int FRAME_DELAY = 15;
        private float _detectionRange = 300f;
        private Vector2 _direction = Vector2.Zero;
        private Random _random = new Random();
        private float _actionTimer = 0f;

        public enum EnemyType { Slime, Goblin, Skeleton }

        public Enemy(Vector2 position, EnemyType type)
        {
            Position = position;
            Type = type;
            
            switch(type)
            {
                case EnemyType.Slime:
                    MaxHealth = 20;
                    Speed = 80f;
                    Attack = 10;
                    break;
                case EnemyType.Goblin:
                    MaxHealth = 35;
                    Speed = 120f;
                    Attack = 15;
                    break;
                case EnemyType.Skeleton:
                    MaxHealth = 50;
                    Speed = 100f;
                    Attack = 20;
                    break;
            }
            
            Health = MaxHealth;
        }

        public void LoadContent(Texture2D texture)
        {
            _texture = texture;
        }

        public void Update(GameTime gameTime, Player player, Map map)
        {
            Vector2 directionToPlayer = player.Position - Position;
            float distanceToPlayer = directionToPlayer.Length();
            
            // IA de l'ennemi
            if (distanceToPlayer < _detectionRange)
            {
                // Poursuivre le joueur
                if (distanceToPlayer > 0)
                {
                    directionToPlayer.Normalize();
                    _direction = directionToPlayer;
                }
            }
            else
            {
                // Patrouille
                _actionTimer -= (float)gameTime.ElapsedGameTime.TotalSeconds;
                if (_actionTimer <= 0)
                {
                    _direction = new Vector2(
                        (float)((_random.NextDouble() - 0.5) * 2),
                        (float)((_random.NextDouble() - 0.5) * 2)
                    );
                    if (_direction.Length() > 0)
                        _direction.Normalize();
                    _actionTimer = (float)_random.NextDouble() * 3 + 1;
                }
            }
            
            // Mouvement
            Vector2 newPosition = Position + _direction * Speed * (float)gameTime.ElapsedGameTime.TotalSeconds;
            CollisionBox = new Rectangle((int)newPosition.X, (int)newPosition.Y, _spriteSize, _spriteSize);
            
            if (map == null || !map.IsColliding(CollisionBox))
            {
                Position = newPosition;
            }
            
            // Animation
            _frameCounter++;
            if (_frameCounter >= FRAME_DELAY)
            {
                _frameCounter = 0;
                _frameIndex = (_frameIndex + 1) % 4;
            }
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            if (_texture == null) return;
            
            int frameY = (int)Type;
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
        }

        public bool IsAlive => Health > 0;
    }
}
