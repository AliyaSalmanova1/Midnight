//keep shared names and tuning values together so they don't drift between scripts
public static class ConfigFile
{
    //scene names are used when loading and checking the active scene
    public static class SceneNames
    {
        public const string MainMenu = "MainMenu";
        public const string FlyingGameplay = "FlyingGameplay";
        public const string Interludes = "Interludes";
    }

    //these keys and starting values are shared by the progression scripts
    public static class Progression
    {
        public const string CurrentLevelKey = "CurrentLevel";
        public const string CurrentInterludeKey = "CurrentInterlude";

        public const int StartingLevel = 0;
        public const int StartingInterlude = 0;
        public const int FinalInterludeIndex = 3;
    }

    //default timings and health values for gameplay
    public static class Gameplay
    {
        public const float LevelDurationSeconds = 5f;
        public const float InitialPlayerHealth = 1f;
        public const float WeatherDamagePerHit = 0.1f;
        public const float DialogueLineDurationSeconds = 2f;
    }

    //short delays used by transitions and weather effects
    public static class Timing
    {
        public const float WeatherSpawnerActivationDelaySeconds = 1f;
        public const float LightningFlashDelaySeconds = 0.5f;
        public const float LightningStrikeLifetimeSeconds = 0.2f;
    }

    //action map names need to match the input actions asset
    public static class InputActionMaps
    {
        public const string Interlude = "GirlInterludeMovements";
        public const string Flying = "GirlFlying";
        public const string Disabled = "Empty";
    }

    //tags used to identify the player and weather objects
    public static class Tags
    {
        public const string Girl = "Girl";
        public const string WeatherObstacle = "WeatherObstacle";
    }

    //numeric order used by the weather configuration list
    public static class WeatherLevels
    {
        public const int Rain = 0;
        public const int Lightning = 1;
        public const int Wind = 2;
    }
}
