using UnityEngine;
using TMPro;

// Reusable for any menu with a list of options.
public class MenuList : MonoBehaviour
{
    public TMP_Text[] options;
    public RectTransform cursor;
    public float cursorGap = 22.5f;
    public Color selectedColour = new Color32(240, 244, 255, 255);
    public Color normalColour = new Color32(90, 100, 140, 255);
    public float blinkRate = 3f;


    public int Index { get; private set; }
    float clock;

    public void Select(int index){
        int n = options.Length;
        Index = ((index % n) + n) % n;
        Refresh();
    }

    public bool Navigate(InputFrame input){
        int before = Index;
        if (input.AnyUp) Select(Index - 1);
        if (input.AnyDown) Select(Index + 1);
        return Index != before;
    }

    public void Refresh(){
        for (int i = 0; i < options.Length; i++)
            options[i].color = i == Index ? selectedColour : normalColour;
        
        var target = options[Index];
        cursor.SetParent(target.rectTransform, false);
        float width = target.GetPreferredValues(target.text).x;
        cursor.anchoredPosition = new Vector2(-width / 2f - cursorGap, 0f);
    }

    public void Tick(float dt){
        clock += dt;
        cursor.gameObject.SetActive((int)(clock * blinkRate) % 2 == 0);
    }
}
