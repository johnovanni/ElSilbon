using ElSilbon.Core;
using Godot;

namespace ElSilbon.Game.Painting;

/// <summary>Village houses: whitewash, a painted band, a palm roof with dots, and lamplight inside. Each wall and the roof are painted by themselves.</summary>
public static class HousePainter
{
    public const int WallHeight = 434;
    public const int Count = 4;
    public static readonly Vector2I FrontSize = new(804, WallHeight), SideSize = new(564, WallHeight), RoofSize = new(1024, 480);

    private static readonly Color Light = new("#ffd884");

    private static readonly (string Wall, string Band, string Door)[] Colors =
        [("#c9cfe0", "#2b6fa0", "#7a3b2e"), ("#d8c9a8", "#b0503a", "#2f5f58"), ("#b9d0c4", "#c98a2c", "#34406f"), ("#dcd6c4", "#c2483a", "#1f6a6a")];

    public static void Front(Canvas c, int which)
    {
        Wall(c, which, FrontSize.X, 90, 570);
        var door = new Color(Colors[which].Door);
        c.DrawRect(new Rect2(324, 110, 156, 324), door);
        c.DrawRect(new Rect2(340, 126, 124, 308), which == House.HomeLook ? Light : Light.Darkened(0.25f));
        if (which != House.HomeLook)
            return;
        var random = new SeededRandom(73);
        for (int i = 0; i < 16; i++)
        {
            float x = 30 + i * 50;
            if (x is > 300 and < 500)
                continue;
            c.Line(new Color("#2f9a6a"), 5, new Vector2(x, 432), new Vector2(x + (float)random.Range(-8, 8), 370));
            for (int k = 0; k < 6; k++)
                c.Dot(x + 10 * Mathf.Cos(k * 1.047f), 362 + 10 * Mathf.Sin(k * 1.047f), 7, new Color(i % 2 == 0 ? "#f2b63c" : "#e0558c"));
            c.Dot(x, 362, 5, new Color("#3a1c38"));
        }
    }

    public static void Side(Canvas c, int which) => Wall(c, which, SideSize.X, 217);

    public static void Back(Canvas c, int which) => Wall(c, which, FrontSize.X, 180, 494);

    /// <param name="windows">Where each window begins.</param>
    private static void Wall(Canvas c, int which, int wide, params float[] windows)
    {
        (string wall, string band, string door) = Colors[which];
        c.DrawRect(new Rect2(0, 0, wide, WallHeight), new Color(wall).Darkened(0.28f));
        c.DrawRect(new Rect2(0, 310, wide, 124), new Color(band).Darkened(0.25f));
        for (int x = 18; x < wide; x += 31)
            c.Dot(x, 325, 5, new Color(wall));
        foreach (float x in windows)
        {
            c.DrawRect(new Rect2(x - 10, 120, 150, 130), new Color(door));
            c.DrawRect(new Rect2(x, 130, 130, 110), Light);
            c.DrawRect(new Rect2(x + 61, 130, 8, 110), new Color(door));
        }
    }

    /// <summary>Rows of palm leaf strokes over a dark ground, and a row of dots along the ridge.</summary>
    public static void Roof(Canvas c)
    {
        var random = new SeededRandom(70);
        float Between(double a, double b) => (float)random.Range(a, b);
        c.DrawRect(new Rect2(Vector2.Zero, RoofSize), new Color("#3a2c2a"));
        for (int row = 0; row < 12; row++)
            for (int i = 0; i < 90; i++)
            {
                float x = Between(0, RoofSize.X), y = row * 40 - 10;
                c.Line(new Color("#8a7350").Darkened(Between(0.1, 0.5)), 6, new Vector2(x, y), new Vector2(x + Between(-9, 9), y + Between(44, 66)));
            }

        for (int x = 12; x < RoofSize.X; x += 26)
            c.Dot(x, 16, 5, new Color("#e0c27c"));
    }
}
