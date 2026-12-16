using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MatchHud : MonoBehaviour
{
    [Header("Top strip")]
    public TMP_Text leftName;
    public TMP_Text rightName;
    public TMP_Text roundText;
    [Tooltip("Score squares for the left side, first win first.")]
    public Image[] leftPips;
    public Image[] rightPips;
    public Color emptyPipColour = new Color32(40, 44, 70, 255);

    [Header("Boost bars")]
    public GameObject leftBoostGroup;
    public RectTransform leftBoostFill;
    public GameObject rightBoostGroup;
    public RectTransform rightBoostFill;
    [Tooltip("Width in pixels of a full boost bar.")]
    public float boostWidth = 90f;

    [Header("Banner")]
    public RectTransform banner;
    public Image bannerFrame;
    public TMP_Text bannerBig;
    public TMP_Text bannerSmall;
    [Tooltip("Font size for short banner words like 3, 2, 1, GO!")]
    public float bannerBigSizeShort = 80f;
    [Tooltip("Font size for longer banner words like ROUND WON.")]
    public float bannerBigSizeLong = 32f;

    [Header("Match over box")]
    public GameObject matchOver;
    public Image matchOverFrame;
    public Image matchOverHelmet;
    public TMP_Text matchOverTitle;
    public TMP_Text matchOverScore;
    [Tooltip("Option 0 is PLAY AGAIN / REMATCH, option 1 is MAIN MENU.")]
    public MenuList matchOverMenu;

    Color leftColour, rightColour;

    public void SetSides(string left, Color leftCol, string right, Color rightCol, bool rightHasBoost)
    {
        leftName.text = left;
        leftName.color = leftColour = leftCol;
        rightName.text = right;
        rightName.color = rightColour = rightCol;
        leftBoostFill.GetComponent<Image>().color = leftCol;
        rightBoostFill.GetComponent<Image>().color = rightCol;
        rightBoostGroup.SetActive(rightHasBoost);
    }

    public void SetRound(int round)
    {
        roundText.text = "ROUND " + Mathf.Max(1, round);
    }

    public void SetScores(int left, int right)
    {
        for (int i = 0; i < leftPips.Length; i++) leftPips[i].color = i < left ? leftColour : emptyPipColour;
        for (int i = 0; i < rightPips.Length; i++) rightPips[i].color = i < right ? rightColour : emptyPipColour;
    }

    public void SetBoost(int side, float amount)
    {
        var fill = side == 0 ? leftBoostFill : rightBoostFill;
        float w = Mathf.Round(Mathf.Clamp01(amount) * boostWidth);
        fill.sizeDelta = new Vector2(w, fill.sizeDelta.y);
        fill.gameObject.SetActive(w > 0f);
    }

    public void ShowBanner(string big, Color colour, string small)
    {
        bannerBig.text = big;
        bannerBig.fontSize = big.Length <= 3 ? bannerBigSizeShort : bannerBigSizeLong;
        bannerBig.color = colour;
        bannerFrame.color = colour;
        bool hasSmall = !string.IsNullOrEmpty(small);
        bannerSmall.gameObject.SetActive(hasSmall);
        if (hasSmall) bannerSmall.text = small;

        float textW = bannerBig.GetPreferredValues(big).x;
        float textH = bannerBig.fontSize * 7f / 8f;
        float smallW = hasSmall ? bannerSmall.GetPreferredValues(small).x : 0f;
        banner.sizeDelta = new Vector2(Mathf.Max(textW, smallW) + 48f, textH + (hasSmall ? 62f : 36f));
        bannerBig.rectTransform.anchoredPosition = new Vector2(0f, hasSmall ? 13f : 0f);
        bannerSmall.rectTransform.anchoredPosition = new Vector2(0f, 13f - textH / 2f - 18f);
        banner.gameObject.SetActive(true);
    }

    public void HideBanner()
    {
        banner.gameObject.SetActive(false);
    }

    public void ShowMatchOver(string title, Color colour, Sprite helmet, string score, string firstOption)
    {
        matchOverTitle.text = title;
        matchOverTitle.color = colour;
        matchOverFrame.color = colour;
        matchOverHelmet.sprite = helmet;
        matchOverScore.text = score;
        matchOverMenu.options[0].text = firstOption;
        matchOver.SetActive(true);
        matchOverMenu.Select(0);
    }

    public void HideMatchOver()
    {
        matchOver.SetActive(false);
    }
}