using UnityEngine;
using System;

[ExecuteAlways]
public class Arena : MonoBehaviour
{
    public const byte Wall = 255;

    public static readonly int[] DX = { 0, 1, 0, -1 };
    public static readonly int[] DY = { 1, 0, -1, 0 };

    [Header("Grid")]
    [Tooltip("Size of one grid cell in pixels. Bikes move one cell at a time.")]
    public int cell = 4;
    [Tooltip("Grid size in cells. Width x cell should be 640 and height x cell 440.")]
    public int width = 160;
    public int height = 110;

    [Header("Look")]
    public Color32 floorColour = new Color32(4, 6, 14, 255);
    public Color32 gridColour = new Color32(14, 24, 48, 255);
    [Tooltip("Pixels between grid lines on the floor.")]
    public int gridSpacing = 16;
    public Color32 wallColour = new Color32(95, 205, 228, 255);
    public Color32 wallEdgeColour = new Color32(40, 90, 130, 255);

    [Header("Renderers")]
    public SpriteRenderer floor;
    public SpriteRenderer trails;

    [NonSerialized] public byte[] cells;

    public int PixelWidth => width * cell;
    public int PixelHeight => height * cell;

    Texture2D floorTex, trailTex;
    Color32[] px;
    bool dirty;

    void OnEnable()
    {
        BuildFloor();
    }

#if UNITY_EDITOR
    void OnValidate()
    {
        UnityEditor.EditorApplication.delayCall += () => { if (this != null && isActiveAndEnabled) BuildFloor(); };
    }
#endif

    void OnDisable()
    {
        Kill(floorTex);
        Kill(trailTex);
    }

    static void Kill(UnityEngine.Object o)
    {
        if (o == null) return;
        if (Application.isPlaying) Destroy(o);
        else DestroyImmediate(o);
    }

    bool IsBorder(int cx, int cy)
    {
        return cx == 0 || cy == 0 || cx == width - 1 || cy == height - 1;
    }

    public void BuildFloor()
    {
        if (floor == null) return;
        int pw = PixelWidth, ph = PixelHeight;
        Kill(floorTex);
        floorTex = new Texture2D(pw, ph, TextureFormat.RGBA32, false)
        {
            filterMode = FilterMode.Point,
            name = "Floor",
            hideFlags = HideFlags.DontSave
        };
        var p = new Color32[pw * ph];
        for (int y = 0; y < ph; y++)
        {
            for (int x = 0; x < pw; x++)
            {
                Color32 c;
                if (IsBorder(x / cell, y / cell))
                {
                    bool core = x >= 1 && x < pw - 1 && y >= 1 && y < ph - 1 &&
                                !(x >= cell - 1 && x < pw - cell + 1 && y >= cell - 1 && y < ph - cell + 1);
                    c = core ? wallColour : wallEdgeColour;
                }
                else
                {
                    c = (x % gridSpacing == 0 || y % gridSpacing == 0) ? gridColour : floorColour;
                }
                p[y * pw + x] = c;
            }
        }
        floorTex.SetPixels32(p);
        floorTex.Apply(false);
        floor.sprite = MakeSprite(floorTex);
    }

    static Sprite MakeSprite(Texture2D tex)
    {
        var s = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), Vector2.zero, 1f, 0, SpriteMeshType.FullRect);
        s.hideFlags = HideFlags.DontSave;
        return s;
    }

    public void Init()
    {
        int pw = PixelWidth, ph = PixelHeight;
        cells = new byte[width * height];
        px = new Color32[pw * ph];
        Kill(trailTex);
        trailTex = new Texture2D(pw, ph, TextureFormat.RGBA32, false)
        {
            filterMode = FilterMode.Point,
            wrapMode = TextureWrapMode.Clamp,
            name = "Trails",
            hideFlags = HideFlags.DontSave
        };
        trails.sprite = MakeSprite(trailTex);
        Clear();
    }

    public void Clear()
    {
        Array.Clear(cells, 0, cells.Length);
        for (int y = 0; y < height; y++)
            for (int x = 0; x < width; x++)
                if (IsBorder(x, y)) cells[y * width + x] = Wall;
        Array.Clear(px, 0, px.Length);
        dirty = true;
    }

    public bool Free(int x, int y)
    {
        return x >= 0 && x < width && y >= 0 && y < height && cells[y * width + x] == 0;
    }

    public void Place(int x, int y, byte id, Color32 bright, Color32 dark)
    {
        cells[y * width + x] = id;
        FillCell(x, y, bright, dark);
        dirty = true;
    }

    public void Enter(int fromX, int fromY, int toX, int toY, int dir, byte id, Color32 bright, Color32 dark)
    {
        cells[toY * width + toX] = id;
        Link(fromX, fromY, dir, bright);
        FillCell(toX, toY, bright, dark);
        Link(toX, toY, (dir + 2) % 4, bright);
        dirty = true;
    }

    public void Erase(byte id)
    {
        int pw = PixelWidth;
        var clear = new Color32(0, 0, 0, 0);
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                if (cells[y * width + x] != id) continue;
                cells[y * width + x] = 0;
                int bx = x * cell, by = y * cell;
                for (int j = 0; j < cell; j++)
                    for (int i = 0; i < cell; i++)
                        px[(by + j) * pw + bx + i] = clear;
            }
        }
        dirty = true;
    }

    public void Flush()
    {
        if (!dirty || trailTex == null) return;
        trailTex.SetPixels32(px);
        trailTex.Apply(false);
        dirty = false;
    }

    void FillCell(int cx, int cy, Color32 bright, Color32 dark)
    {
        int pw = PixelWidth, bx = cx * cell, by = cy * cell;
        for (int j = 0; j < cell; j++)
            for (int i = 0; i < cell; i++)
            {
                bool core = i >= 1 && i <= cell - 2 && j >= 1 && j <= cell - 2;
                px[(by + j) * pw + bx + i] = core ? bright : dark;
            }
    }

    void Link(int cx, int cy, int side, Color32 bright)
    {
        int pw = PixelWidth, bx = cx * cell, by = cy * cell;
        for (int k = 1; k <= cell - 2; k++)
        {
            switch (side)
            {
                case 0: px[(by + cell - 1) * pw + bx + k] = bright; break;
                case 1: px[(by + k) * pw + bx + cell - 1] = bright; break;
                case 2: px[by * pw + bx + k] = bright; break;
                default: px[(by + k) * pw + bx] = bright; break;
            }
        }
    }
}
