using UnityEngine;
using UnityEngine.UI;

public class MainMenuScreen : GameScreen
{
    public MenuList menu;
    public Image fader;
    public float fadeInSeconds = 0.6f;

    float time;
    bool fading;

    protected override void OnStart(){
        menu.Select(0);
        ShowMusicOption();
        fading = GameSession.FadeMenuIn;
        GameSession.FadeMenuIn = false;
        SetAlpha(fader, fading ? 1f : 0f);
    }

    protected override void Tick(float dt, InputFrame input){
        menu.Tick(dt);

        if (fading){
            time += dt;
            SetAlpha(fader, 1f - time / fadeInSeconds);
            if (time >= fadeInSeconds) fading = false;
        }

        menu.Navigate(input);
        if (!input.AnyAction) return;

        if (menu.Index == 2){
            MusicPlayer.Muted = !MusicPlayer.Muted;
            ShowMusicOption();
            return;
        }

        GameSession.TwoPlayer = menu.Index == 1;
        GoTo(GameSession.TwoPlayer ? ScreenFlow.ColourSelect : ScreenFlow.Difficulty);
    }

    void ShowMusicOption(){
        if (menu.options.Length < 3) return;
        menu.options[2].text = MusicPlayer.Muted ? "MUSIC: OFF" : "MUSIC: ON";
        menu.Refresh();
    }
}
