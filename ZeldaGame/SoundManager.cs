using System;
using System.Runtime.InteropServices;

namespace ZeldaGame
{
    public class SoundManager
    {
        public enum SoundType { Attack, Hit, EnemyDeath, ItemCollect, Heal }
        
        private Random _random = new Random();

        public void PlaySound(SoundType soundType)
        {
            // Placeholder pour un vrai système audio
            // Console.Beep ne marche que sur Windows
            // Sur Linux/macOS, on peut rien faire facilement sans dépendances externes
            
            if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
            {
                switch (soundType)
                {
                    case SoundType.Attack:
                        Console.Beep(800, 100);
                        break;
                    case SoundType.Hit:
                        Console.Beep(600, 150);
                        break;
                    case SoundType.EnemyDeath:
                        Console.Beep(400, 200);
                        break;
                    case SoundType.ItemCollect:
                        Console.Beep(1200, 100);
                        break;
                    case SoundType.Heal:
                        Console.Beep(1000, 200);
                        break;
                }
            }
            // Sur Linux/macOS, on ferait appel à des systèmes audio externes
            // comme ALSA, PulseAudio, ou les frameworks audio MonoGame
        }
    }
}
