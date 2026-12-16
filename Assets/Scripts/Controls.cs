using UnityEngine.InputSystem;

public class InputFrame
{
    // [0] player 1, [1] player 2
    public readonly bool[] up = new bool[2], down = new bool[2], left = new bool[2], right = new bool[2];
    // tecla confirm y boost
    public readonly bool[] action = new bool[2], actionHeld = new bool[2];
    // back = esc
    public bool back;

    // any player pressed up, down or action
    public bool AnyUp { get { return up[0] || up[1]; }}
    public bool AnyDown { get { return down[0] || down[1]; }}
    public bool AnyAction { get { return action[0] || action[1]; }}

    
    public void Clear(){
        for(int i = 0; i < 2; i++)
            up[i] = down[i] = left[i] = right[i] = action[i] = actionHeld[i] = false;
        back = false;
    }
}

public static class Controls
{
    public static void Read(InputFrame f){
        f.Clear();
        var k = Keyboard.current;
        if (k == null) return;

        // player 1 controls
        f.up[0] = k.wKey.wasPressedThisFrame;
        f.down[0] = k.sKey.wasPressedThisFrame;
        f.left[0] = k.aKey.wasPressedThisFrame;
        f.right[0] = k.dKey.wasPressedThisFrame;
        f.action[0] = k.leftShiftKey.wasPressedThisFrame || k.spaceKey.wasPressedThisFrame;
        f.actionHeld[0] = k.leftShiftKey.isPressed || k.spaceKey.isPressed;

        // player 2 controls
        f.up[1] = k.upArrowKey.wasPressedThisFrame;
        f.down[1] = k.downArrowKey.wasPressedThisFrame;
        f.left[1] = k.leftArrowKey.wasPressedThisFrame;
        f.right[1] = k.rightArrowKey.wasPressedThisFrame;
        f.action[1] = k.rightShiftKey.wasPressedThisFrame || k.enterKey.wasPressedThisFrame || k.numpadEnterKey.wasPressedThisFrame;
        f.actionHeld[1] = k.rightShiftKey.isPressed || k.enterKey.isPressed || k.numpadEnterKey.isPressed;

        f.back = k.escapeKey.wasPressedThisFrame || k.backspaceKey.wasPressedThisFrame;
    }   
}
