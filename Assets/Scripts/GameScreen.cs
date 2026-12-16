using UnityEngine;
using UnityEngine.UI;

public abstract class GameScreen : MonoBehaviour
{
    static readonly InputFrame frame = new InputFrame();
    bool leaving;

    void Start(){
        OnStart();
    }
    
    void Update(){
        if(leaving) return;
        Controls.Read(frame);
        Tick(Mathf.Min(Time.deltaTime, 0.05f), frame);
    }

    protected virtual void OnStart(){}

    protected abstract void Tick(float dt, InputFrame input);

    protected void GoTo(string scene){
        if (leaving) return;
        leaving = true;
        ScreenFlow.Go(scene);
    }
    
    // for fading images and text
    protected static void SetAlpha(Graphic g, float alpha){
        var c = g.color;
        c.a = Mathf.Clamp01(alpha);
        g.color = c;
        g.enabled = c.a > 0f;
    }

}
