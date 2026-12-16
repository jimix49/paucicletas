using UnityEngine;

public static class Palette
{
    public const int Count = 6;
    public const int Blue = 0, Green = 1, Orange = 2, Pink = 3, Red = 4, Yellow = 5;

    public static readonly string[] Names = { "blue", "green", "orange", "pink", "red", "yellow" };

    public static readonly Color32[] Bright = {
        new Color32(91, 110, 225, 255),
        new Color32(32, 202, 9, 255),
        new Color32(238, 156, 18, 255),
        new Color32(230, 103, 255, 255),
        new Color32(220, 50, 50, 255),
        new Color32(249, 247, 78, 255),
    };

    public static readonly Color32[] Dark = {
        new Color32(63, 63, 116, 255),
        new Color32(17, 128, 2, 255),
        new Color32(172, 92, 0, 255),
        new Color32(105, 56, 131, 255),
        new Color32(116, 5, 15, 255),
        new Color32(139, 137, 8, 255),
    };

    public static readonly Color32 White = new Color32(240, 244, 255, 255);
    public static readonly Color32 Cyan = new Color32(95, 205, 228, 255);
    public static readonly Color32 Dim = new Color32(90, 100, 140, 255);
    public static readonly Color32 Faint = new Color32(40, 44, 70, 255);
    
}
