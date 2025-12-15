using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System.Collections.Generic;
using System;

namespace ZeldaGame
{
    public class Game1 : Game
    {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;
        
        // Game objects
        private Player _player;
        private Map _map;
        private List<Enemy> _enemies;
        private Texture2D _playerTexture;
        private Texture2D _enemyTexture;
        private Texture2D _tileTexture;
        
        // Combat
        private float _attackCooldown = 0f;
        private const float ATTACK_COOLDOWN_TIME = 0.5f;
        private Rectangle _attackArea;
        private bool _isAttacking = false;
        
        // UI
        private SpriteFont _font;
        private int _score = 0;
        private int _enemiesDefeated = 0;

        public Game1()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;
            
            _graphics.PreferredBackBufferWidth = 640;
            _graphics.PreferredBackBufferHeight = 480;
        }

        protected override void Initialize()
        {
            base.Initialize();
            
            _enemies = new List<Enemy>();
            _map = new Map();
            
            // Position initiale du joueur au centre
            Vector2 startPos = new Vector2(300, 220);
            _player = new Player(startPos);
        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);
            
            // Charger ou créer les textures
            _playerTexture = GameUtils.CreatePlayerTexture(GraphicsDevice);
            _enemyTexture = GameUtils.CreateEnemyTexture(GraphicsDevice);
            _tileTexture = GameUtils.CreateTileTexture(GraphicsDevice);
            
            _player.LoadContent(_playerTexture);
            _map.LoadContent(_tileTexture);
            
            // Créer les ennemis initiaux
            SpawnEnemies(5);
            
            // Créer une police simple
            _font = Content.Load<SpriteFont>("Arial");
        }

        private void SpawnEnemies(int count)
        {
            _enemies.Clear();
            for (int i = 0; i < count; i++)
            {
                Rectangle spawn = _map.GetRandomSpawnPoint();
                Enemy.EnemyType type = (Enemy.EnemyType)(i % 3);
                Enemy enemy = new Enemy(new Vector2(spawn.X, spawn.Y), type);
                enemy.LoadContent(_enemyTexture);
                _enemies.Add(enemy);
            }
        }

        protected override void Update(GameTime gameTime)
        {
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed ||
                Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();
            
            _player.Update(gameTime, _map);
            
            // Mise à jour des ennemis
            foreach (Enemy enemy in _enemies)
            {
                enemy.Update(gameTime, _player, _map);
            }
            
            // Gestion du combat
            HandleCombat(gameTime);
            
            // Vérifier les collisions avec les ennemis
            CheckEnemyCollisions();
            
            // Respawner les ennemis vaincus
            RemoveDefeatedEnemies();
            
            // Réapparaître les ennemis s'il n'en reste plus
            if (_enemies.Count < 3)
            {
                SpawnEnemies(3);
            }
            
            base.Update(gameTime);
        }

        private void HandleCombat(GameTime gameTime)
        {
            _attackCooldown -= (float)gameTime.ElapsedGameTime.TotalSeconds;
            
            KeyboardState state = Keyboard.GetState();
            
            if ((state.IsKeyDown(Keys.Space) || state.IsKeyDown(Keys.Z)) && _attackCooldown <= 0)
            {
                _isAttacking = true;
                _attackCooldown = ATTACK_COOLDOWN_TIME;
                
                // Créer une zone d'attaque devant le joueur
                int offset = 40;
                switch (_player.FacingDirection)
                {
                    case Player.Direction.Up:
                        _attackArea = new Rectangle(
                            (int)_player.Position.X - 16,
                            (int)_player.Position.Y - offset,
                            64,
                            offset
                        );
                        break;
                    case Player.Direction.Down:
                        _attackArea = new Rectangle(
                            (int)_player.Position.X - 16,
                            (int)_player.Position.Y + 32,
                            64,
                            offset
                        );
                        break;
                    case Player.Direction.Left:
                        _attackArea = new Rectangle(
                            (int)_player.Position.X - offset,
                            (int)_player.Position.Y - 16,
                            offset,
                            64
                        );
                        break;
                    case Player.Direction.Right:
                        _attackArea = new Rectangle(
                            (int)_player.Position.X + 32,
                            (int)_player.Position.Y - 16,
                            offset,
                            64
                        );
                        break;
                }
                
                // Attaquer les ennemis dans la zone
                foreach (Enemy enemy in _enemies)
                {
                    if (new Rectangle((int)enemy.Position.X, (int)enemy.Position.Y, 32, 32).Intersects(_attackArea))
                    {
                        enemy.TakeDamage(_player.Attack);
                    }
                }
            }
        }

        private void CheckEnemyCollisions()
        {
            Rectangle playerRect = new Rectangle((int)_player.Position.X, (int)_player.Position.Y, 32, 32);
            
            foreach (Enemy enemy in _enemies)
            {
                Rectangle enemyRect = new Rectangle((int)enemy.Position.X, (int)enemy.Position.Y, 32, 32);
                
                if (playerRect.Intersects(enemyRect))
                {
                    // Le joueur prend des dégâts
                    _player.TakeDamage(1);
                    
                    // Repousser le joueur
                    Vector2 knockback = (_player.Position - enemy.Position);
                    if (knockback.Length() > 0)
                    {
                        knockback.Normalize();
                        _player.Position += knockback * 5;
                    }
                }
            }
        }

        private void RemoveDefeatedEnemies()
        {
            for (int i = _enemies.Count - 1; i >= 0; i--)
            {
                if (!_enemies[i].IsAlive)
                {
                    _enemies.RemoveAt(i);
                    _enemiesDefeated++;
                    _score += 100;
                }
            }
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.Black);
            
            _spriteBatch.Begin();
            
            // Dessiner la carte
            _map.Draw(_spriteBatch);
            
            // Dessiner les ennemis
            foreach (Enemy enemy in _enemies)
            {
                enemy.Draw(_spriteBatch);
            }
            
            // Dessiner le joueur
            _player.Draw(_spriteBatch);
            
            // Dessiner la zone d'attaque (debug)
            if (_isAttacking && _attackCooldown > ATTACK_COOLDOWN_TIME - 0.1f)
            {
                _spriteBatch.Draw(
                    GameUtils.CreateUITexture(GraphicsDevice),
                    _attackArea,
                    Color.Red * 0.3f
                );
                _isAttacking = false;
            }
            
            // Dessiner l'UI
            DrawUI();
            
            _spriteBatch.End();
            
            base.Draw(gameTime);
        }

        private void DrawUI()
        {
            string healthText = $"PV: {_player.Health}/{_player.MaxHealth}";
            string scoreText = $"Score: {_score}";
            string enemiesText = $"Vaincus: {_enemiesDefeated}";
            string controlsText = "Flèches/WASD: Bouger | Espace/Z: Attaquer | ESC: Quitter";
            
            try
            {
                _spriteBatch.DrawString(_font, healthText, new Vector2(10, 10), Color.Red);
                _spriteBatch.DrawString(_font, scoreText, new Vector2(10, 35), Color.White);
                _spriteBatch.DrawString(_font, enemiesText, new Vector2(10, 60), Color.White);
                _spriteBatch.DrawString(_font, controlsText, new Vector2(10, 430), Color.Gray);
            }
            catch
            {
                // Si la police n'est pas chargée, afficher à vide
            }
            
            // Barre de santé visuelle
            int healthBarWidth = 200;
            int healthBarHeight = 20;
            float healthPercent = (float)_player.Health / _player.MaxHealth;
            
            // Cadre
            _spriteBatch.Draw(
                GameUtils.CreateUITexture(GraphicsDevice),
                new Rectangle(10, 85, healthBarWidth, healthBarHeight),
                Color.Black
            );
            
            // Barre
            _spriteBatch.Draw(
                GameUtils.CreateUITexture(GraphicsDevice),
                new Rectangle(10, 85, (int)(healthBarWidth * healthPercent), healthBarHeight),
                Color.Green
            );
            
            // Bordure
            _spriteBatch.Draw(
                GameUtils.CreateUITexture(GraphicsDevice),
                new Rectangle(10, 85, healthBarWidth, healthBarHeight),
                Color.White
            );
        }
    }
}
