public static class GameSession
{
    public static readonly string[] DifficultyNames = { "EASY", "MEDIUM", "HARD" };

    public static readonly int[] EnemyColours = { Palette.Red, Palette.Orange, Palette.Yellow };

    public static bool TwoPlayer;
    public static int Difficulty = 1;
    public static readonly int[] Colours = { Palette.Blue, Palette.Red };

    public static bool FadeMenuIn;
}

