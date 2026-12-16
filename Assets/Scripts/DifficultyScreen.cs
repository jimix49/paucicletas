using UnityEngine;
using TMPro;

public class DifficultyScreen : GameScreen
{
    public MenuList menu;
    public TMP_Text versusText;

    protected override void OnStart(){
        menu.Select(GameSession.Difficulty);
        UpdateVersus();
    }

    protected override void Tick(float dt, InputFrame input){
        menu.Tick(dt);
        if (input.back) { GoTo(ScreenFlow.MainMenu); return; }
        if (menu.Navigate(input)) { UpdateVersus(); }
        if (!input.AnyAction) return;

        GameSession.Difficulty = menu.Index;
        GameSession.Colours[0] = Palette.Blue;
        GoTo(ScreenFlow.Match);
    }

    void UpdateVersus(){
        int n = menu.Index + 1;
        versusText.text= "VERSUS " + n + (n ==1 ? " MACHINE BIKER" : " MACHINE BIKERS");
    }
}
