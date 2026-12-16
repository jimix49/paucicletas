using UnityEngine.SceneManagement;

public static class ScreenFlow
{
    // different scenes in the game
    public const string Splash = "Splash";
    public const string MainMenu = "MainMenu";
    public const string Difficulty = "Difficulty";
    public const string ColourSelect = "ColourSelect";
    public const string Match = "Match";

    // go to the scene with the given name
    public static void Go(string scene){
        SceneManager.LoadScene(scene);
    }
}
