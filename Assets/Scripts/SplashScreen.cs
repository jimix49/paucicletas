using UnityEngine;
using UnityEngine.UI;

public class SplashScreen : GameScreen
{
    public Image fader;
    public float fadeInSeconds = 1f;
    public float holdSeconds = 2.5f;
    public float fadeOutSeconds = 1f;
    public float skipAfterSeconds = 0.2f;

    float time;

    protected override void OnStart(){
        SetAlpha(fader, 1f);
    }

    protected override void Tick(float dt, InputFrame input){
        time += dt;

        float alpha = 0f;
        if (time < fadeInSeconds) alpha = 1f - time / fadeInSeconds;
        else if (time > fadeInSeconds + holdSeconds) alpha = (time - fadeInSeconds - holdSeconds) / fadeOutSeconds;
        SetAlpha(fader, alpha);

        bool finished = time > fadeInSeconds + holdSeconds + fadeOutSeconds;
        bool skipped = input.AnyAction && time > skipAfterSeconds;
        if (finished || skipped) {
            GameSession.FadeMenuIn = true;
            GoTo(ScreenFlow.MainMenu);
        }
    }
}
