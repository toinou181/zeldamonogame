using Microsoft.Xna.Framework;

namespace ZeldaGame
{
    public class PowerUp
    {
        public enum PowerType { HealthBoost, AttackBoost, SpeedBoost, Invincibility }

        public Vector2 Position { get; set; }
        public PowerType Type { get; set; }
        public float Duration { get; set; }
        public Rectangle CollisionBox { get; set; }
        private int _size = 16;

        public PowerUp(Vector2 position, PowerType type, float duration = 10f)
        {
            Position = position;
            Type = type;
            Duration = duration;
            CollisionBox = new Rectangle((int)position.X, (int)position.Y, _size, _size);
        }

        public void Update(GameTime gameTime)
        {
            Duration -= (float)gameTime.ElapsedGameTime.TotalSeconds;
            CollisionBox = new Rectangle((int)Position.X, (int)Position.Y, _size, _size);
        }

        public bool IsActive => Duration > 0;

        public void ApplyEffect(Player player)
        {
            switch (Type)
            {
                case PowerType.HealthBoost:
                    player.Heal(50);
                    break;
                case PowerType.AttackBoost:
                    player.Attack = (int)(player.Attack * 1.5f);
                    break;
                case PowerType.SpeedBoost:
                    player.Speed = player.Speed * 1.5f;
                    break;
                case PowerType.Invincibility:
                    // À implémenter avec un système de buff/debuff
                    break;
            }
        }
    }
}
