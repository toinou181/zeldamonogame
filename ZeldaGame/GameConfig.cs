namespace ZeldaGame
{
    public static class GameConfig
    {
        // Dimensions de l'écran
        public const int SCREEN_WIDTH = 640;
        public const int SCREEN_HEIGHT = 480;

        // Paramètres du joueur
        public const int PLAYER_MAX_HEALTH = 100;
        public const float PLAYER_SPEED = 200f;
        public const int PLAYER_ATTACK = 25;

        // Paramètres des ennemis
        public const int INITIAL_ENEMY_COUNT = 5;
        public const int MIN_ENEMY_COUNT = 3;
        public const float ENEMY_DETECTION_RANGE = 300f;

        // Paramètres de la carte
        public const int MAP_TILE_SIZE = 32;
        public const int MAP_WIDTH = 20;
        public const int MAP_HEIGHT = 15;

        // Timing
        public const float ATTACK_COOLDOWN = 0.5f;
        public const float ENEMY_ATTACK_COOLDOWN = 1f;

        // Points/récompenses
        public const int SLIME_POINTS = 100;
        public const int GOBLIN_POINTS = 150;
        public const int SKELETON_POINTS = 200;

        // Niveaux de difficulté
        public enum Difficulty { Easy, Normal, Hard }
        public static Difficulty CurrentDifficulty = Difficulty.Normal;

        public static void SetDifficulty(Difficulty difficulty)
        {
            CurrentDifficulty = difficulty;
        }
    }
}
