using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;

namespace ZeldaGame
{
    public class Projectile
    {
        public Vector2 Position { get; set; }
        public Vector2 Velocity { get; set; }
        public float Lifetime { get; set; }
        public float MaxLifetime { get; set; }
        public int Damage { get; set; }
        public Rectangle CollisionBox { get; set; }

        public Projectile(Vector2 position, Vector2 direction, int damage, float lifetime = 2f)
        {
            Position = position;
            Vector2 direction_norm = direction;
            if (direction_norm.Length() > 0)
                direction_norm.Normalize();
            Velocity = direction_norm * 300f;
            Damage = damage;
            MaxLifetime = lifetime;
            Lifetime = lifetime;
        }

        public void Update(GameTime gameTime)
        {
            Lifetime -= (float)gameTime.ElapsedGameTime.TotalSeconds;
            Position += Velocity * (float)gameTime.ElapsedGameTime.TotalSeconds;
            CollisionBox = new Rectangle((int)Position.X, (int)Position.Y, 8, 8);
        }

        public void Draw(SpriteBatch spriteBatch, Texture2D texture)
        {
            if (texture != null)
            {
                spriteBatch.Draw(texture, Position, Color.Yellow);
            }
        }

        public bool IsAlive => Lifetime > 0;
    }
}
