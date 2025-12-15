using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;

namespace ZeldaGame
{
    public class Map
    {
        public int TileSize { get; private set; } = 32;
        public int Width { get; private set; } = 20;
        public int Height { get; private set; } = 15;
        
        private int[,] _tilemap;
        private Texture2D _tileTexture;
        private List<Rectangle> _collisionRectangles;

        public Map()
        {
            GenerateMap();
            GenerateCollisions();
        }

        private void GenerateMap()
        {
            _tilemap = new int[Height, Width];
            
            // Initialiser avec de l'herbe (tuile 0)
            for (int y = 0; y < Height; y++)
            {
                for (int x = 0; x < Width; x++)
                {
                    _tilemap[y, x] = 0; // Herbe
                }
            }
            
            // Ajouter des bordures (murs)
            for (int x = 0; x < Width; x++)
            {
                _tilemap[0, x] = 1; // Mur en haut
                _tilemap[Height - 1, x] = 1; // Mur en bas
            }
            
            for (int y = 0; y < Height; y++)
            {
                _tilemap[y, 0] = 1; // Mur à gauche
                _tilemap[y, Width - 1] = 1; // Mur à droite
            }
            
            // Ajouter quelques obstacles internes
            for (int y = 4; y < 7; y++)
            {
                _tilemap[y, 5] = 1;
                _tilemap[y, 15] = 1;
            }
            
            for (int x = 8; x < 12; x++)
            {
                _tilemap[7, x] = 1;
            }
        }

        private void GenerateCollisions()
        {
            _collisionRectangles = new List<Rectangle>();
            
            for (int y = 0; y < Height; y++)
            {
                for (int x = 0; x < Width; x++)
                {
                    if (_tilemap[y, x] == 1)
                    {
                        _collisionRectangles.Add(new Rectangle(
                            x * TileSize,
                            y * TileSize,
                            TileSize,
                            TileSize
                        ));
                    }
                }
            }
        }

        public void LoadContent(Texture2D tileTexture)
        {
            _tileTexture = tileTexture;
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            if (_tileTexture == null) return;
            
            for (int y = 0; y < Height; y++)
            {
                for (int x = 0; x < Width; x++)
                {
                    int tileType = _tilemap[y, x];
                    Rectangle sourceRect = new Rectangle(
                        tileType * TileSize,
                        0,
                        TileSize,
                        TileSize
                    );
                    
                    spriteBatch.Draw(_tileTexture,
                        new Rectangle(x * TileSize, y * TileSize, TileSize, TileSize),
                        sourceRect,
                        Color.White);
                }
            }
        }

        public bool IsColliding(Rectangle rect)
        {
            foreach (var collision in _collisionRectangles)
            {
                if (rect.Intersects(collision))
                    return true;
            }
            return false;
        }

        public Rectangle GetRandomSpawnPoint()
        {
            int x, y;
            do
            {
                x = (int)(GameUtils.Random.NextDouble() * (Width - 4) + 2);
                y = (int)(GameUtils.Random.NextDouble() * (Height - 4) + 2);
            } while (_tilemap[y, x] == 1);
            
            return new Rectangle(x * TileSize, y * TileSize, TileSize, TileSize);
        }
    }
}
