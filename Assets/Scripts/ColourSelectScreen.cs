using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class ColourSelectScreen : GameScreen
{
    public Image[] helmets;
    public Image selection;
    public TMP_Text takenLabel;

    public Image p1Helmet;
    public Image p2Helmet;
    public TMP_Text p1Name;
    public TMP_Text p2Name;

    public TMP_Text title;
    public TMP_Text hint;

    public Color takenTint = new Color32(70, 70, 70, 255);

    int player;
    int cursor;


    protected override void OnStart(){
        StartPlayerOne();
    }

    protected override void Tick(float dt, InputFrame input){
        if (input.back){
            if (player == 1) StartPlayerOne();
            else GoTo(ScreenFlow.MainMenu);
            return;            
        }

        if (input.left[player]) Move(-1);
        if (input.right[player]) Move(+1);
        if (!input.action[player]) return;

        GameSession.Colours[player] = cursor;
        if (player == 0) StartPlayerTwo();
        else GoTo(ScreenFlow.Match);
    }

    void StartPlayerOne()
    {
        player = 0;
        cursor = GameSession.Colours[0];
        p2Helmet.gameObject.SetActive(false);
        p2Name.gameObject.SetActive(false);
        takenLabel.gameObject.SetActive(false);
        Refresh();
    }

    void StartPlayerTwo()
    {
        player = 1;
        cursor = GameSession.Colours[1];
        if (cursor == GameSession.Colours[0]) Move(+1); 

        p2Helmet.gameObject.SetActive(true);
        p2Name.gameObject.SetActive(true);
        takenLabel.gameObject.SetActive(true);
        takenLabel.rectTransform.anchoredPosition =
            new Vector2(helmets[GameSession.Colours[0]].rectTransform.anchoredPosition.x,
                        takenLabel.rectTransform.anchoredPosition.y);
        Refresh();
    }

    void Move(int step)
    {
        do
        {
            cursor = (cursor + step + Palette.Count) % Palette.Count;
        }
        while (player == 1 && cursor == GameSession.Colours[0]);  
        Refresh();
    }

    void Refresh()
    {
        Color colour = Palette.Bright[cursor];
        selection.rectTransform.anchoredPosition = helmets[cursor].rectTransform.anchoredPosition;
        selection.color = colour;
        for (int i = 0; i < helmets.Length; i++)
            helmets[i].color = (player == 1 && i == GameSession.Colours[0]) ? takenTint : Color.white;

        Image big = player == 0 ? p1Helmet : p2Helmet;
        TMP_Text name = player == 0 ? p1Name : p2Name;
        big.sprite = helmets[cursor].sprite;
        name.text = Palette.Names[cursor].ToUpper();
        name.color = colour;

        title.text = "PLAYER " + (player + 1);
        title.color = colour;
        hint.text = player == 0
            ? "A / D: CHOOSE   L-SHIFT: CONFIRM"
            : "ARROWS: CHOOSE   R-SHIFT: CONFIRM";
    }
    
    
}
