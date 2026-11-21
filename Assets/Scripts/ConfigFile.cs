public static class ConfigFile
{
    public static class SceneNames
    {
        public const string MainMenu = "MainMenu";
        public const string FlyingGameplay = "FlyingGameplay";
        public const string Interludes = "Interludes";
    }

    public static class Progression
    {
        public const string CurrentLevelKey = "CurrentLevel";
        public const string CurrentInterludeKey = "CurrentInterlude";

        public const int StartingLevel = 0;
        public const int StartingInterlude = 0;
        public const int FinalInterludeIndex = 3;
    }

    public static class Gameplay
    {
        public const float LevelDurationSeconds = 5f;
        public const float InitialPlayerHealth = 1f;
        public const float WeatherDamagePerHit = 0.1f;
        public const float DialogueLineDurationSeconds = 2f;
    }

    public static class Timing
    {
        public const float WeatherSpawnerActivationDelaySeconds = 1f;
        public const float LightningFlashDelaySeconds = 0.5f;
        public const float LightningStrikeLifetimeSeconds = 0.2f;
    }

    public static class InputActionMaps
    {
        public const string Interlude = "GirlInterludeMovements";
        public const string Flying = "GirlFlying";
        public const string Disabled = "Empty";
    }

    public static class Tags
    {
        public const string Girl = "Girl";
        public const string WeatherObstacle = "WeatherObstacle";
    }

    public static class WeatherLevels
    {
        public const int Rain = 0;
        public const int Lightning = 1;
        public const int Wind = 2;
    }
}
