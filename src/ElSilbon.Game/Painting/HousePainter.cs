using ElSilbon.Core;
using Godot;

namespace ElSilbon.Game.Painting;

/// <summary>Village houses: whitewash, a painted band, a palm roof with dots, and lamplight inside.</summary>
public static class HousePainter
{
    public static readonly Vector2I Size = new(1024, 768);
    public const int Count = 4;

    /// <summary>The last picture is Juan's own house.</summary>
    public const int Home = 3;

    private static readonly (string Wall, string Band, string Door)[] Colors =
        [("#c9cfe0", "#2b6fa0", "#7a3b2e"), ("#d8c9a8", "#b0503a", "#2f5f58"), ("#b9d0c4", "#c98a2c", "#34406f"), ("#dcd6c4", "#c2483a", "#1f6a6a")];

    public static void Paint(Canvas c, int which)
    {
        (string wall, string band, string door) = Colors[which];
        var random = new SeededRandom((ulong)(70 + which));
        float Between(double a, double b) => (float)random.Range(a, b);
        var light = new Color("#ffd884");
        c.DrawRect(new Rect2(110, 330, 804, 434), new Color(wall).Darkened(0.28f));
        c.DrawRect(new Rect2(110, 640, 804, 124), new Color(band).Darkened(0.25f));
        for (int i = 0; i < 26; i++)
            c.Dot(128 + i * 31, 655, 5, new Color(wall));
        c.DrawRect(new Rect2(434, 440, 156, 324), new Color(door));
        c.DrawRect(new Rect2(450, 456, 124, 308), which == Home ? light : light.Darkened(0.25f));
        foreach (float x in new[] { 200f, 680f })
        {
            c.DrawRect(new Rect2(x - 10, 450, 150, 130), new Color(door));
            c.DrawRect(new Rect2(x, 460, 130, 110), light);
            c.DrawRect(new Rect2(x + 61, 460, 8, 110), new Color(door));
        }

        // The roof: rows of palm leaf strokes over a dark shape.
        c.Shape(new Color("#3a2c2a"), new(20, 372), new(230, 70), new(794, 70), new(1004, 372));
        for (int row = 0; row < 9; row++)
            for (int i = 0; i < 60; i++)
            {
                float t = row / 9f, half = Mathf.Lerp(290, 480, t), x = 512 + Between(-half, half), y = 80 + t * 250;
                c.Line(new Color("#8a7350").Darkened(Between(0.1, 0.5)), 6, new Vector2(x, y), new Vector2(x + (x - 512) * 0.06f + Between(-6, 6), y + Between(34, 52)));
            }

        for (int i = 0; i < 22; i++)
            c.Dot(250 + i * 25, 84, 5, new Color("#e0c27c"));
        if (which != Home)
            return;
        for (int i = 0; i < 16; i++)
        {
            float x = 140 + i * 50;
            if (x is > 410 and < 610)
                continue;
            c.Line(new Color("#2f9a6a"), 5, new Vector2(x, 762), new Vector2(x + Between(-8, 8), 700));
            for (int k = 0; k < 6; k++)
                c.Dot(x + 10 * Mathf.Cos(k * 1.047f), 692 + 10 * Mathf.Sin(k * 1.047f), 7, new Color(i % 2 == 0 ? "#f2b63c" : "#e0558c"));
            c.Dot(x, 692, 5, new Color("#3a1c38"));
        }
    }
}
