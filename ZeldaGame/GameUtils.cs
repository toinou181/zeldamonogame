using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;

namespace ZeldaGame
{
    public class GameUtils
    {
        private static Random _random = new Random();
        public static Random Random => _random;

        public static Texture2D CreatePlayerTexture(GraphicsDevice graphicsDevice)
        {
            Texture2D texture = new Texture2D(graphicsDevice, 128, 128);
            Color[] data = new Color[128 * 128];
            
            // Player sprites simples (4 directions x 4 frames)
            for (int y = 0; y < 128; y++)
            {
                for (int x = 0; x < 128; x++)
                {
                    int tileY = y / 32;
                    int tileX = x / 32;
                    int localX = x % 32;
                    int localY = y % 32;
                    
                    // Créer un personnage simple
                    bool isSkin = localX >= 8 && localX < 24 && localY >= 4 && localY < 28;
                    
                    data[y * 128 + x] = isSkin ? Color.SkyBlue : Color.Transparent;
                }
            }
            
            texture.SetData(data);
            return texture;
        }

        public static Texture2D CreateEnemyTexture(GraphicsDevice graphicsDevice)
        {
            Texture2D texture = new Texture2D(graphicsDevice, 96, 128);
            Color[] data = new Color[96 * 128];
            
            // Enemy sprites simples
            for (int y = 0; y < 128; y++)
            {
                for (int x = 0; x < 96; x++)
                {
                    int tileX = x / 32;
                    int localX = x % 32;
                    int localY = y % 32;
                    
                    bool isSkin = localX >= 8 && localX < 24 && localY >= 4 && localY < 28;
                    
                    Color color = Color.Transparent;
                    if (isSkin)
                    {
                        if (tileX == 0) color = new Color(200, 100, 100); // Slime (rouge)
                        else if (tileX == 1) color = new Color(100, 150, 100); // Goblin (vert)
                        else if (tileX == 2) color = new Color(150, 150, 150); // Skeleton (gris)
                    }
                    
                    data[y * 96 + x] = color;
                }
            }
            
            texture.SetData(data);
            return texture;
        }

        public static Texture2D CreateTileTexture(GraphicsDevice graphicsDevice)
        {
            Texture2D texture = new Texture2D(graphicsDevice, 64, 32);
            Color[] data = new Color[64 * 32];
            
            // 2 tuiles : herbe et mur
            for (int y = 0; y < 32; y++)
            {
                for (int x = 0; x < 64; x++)
                {
                    int tileX = x / 32;
                    
                    Color color;
                    if (tileX == 0)
                    {
                        // Herbe verte
                        color = new Color(34, 139, 34);
                    }
                    else
                    {
                        // Mur gris
                        color = new Color(128, 128, 128);
                    }
                    
                    data[y * 64 + x] = color;
                }
            }
            
            texture.SetData(data);
            return texture;
        }

        public static Texture2D CreateUITexture(GraphicsDevice graphicsDevice)
        {
            Texture2D texture = new Texture2D(graphicsDevice, 32, 32);
            Color[] data = new Color[32 * 32];
            
            for (int i = 0; i < data.Length; i++)
                data[i] = Color.White;
            
            texture.SetData(data);
            return texture;
        }
    }
}
