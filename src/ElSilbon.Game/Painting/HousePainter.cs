using ElSilbon.Core;
using Godot;

namespace ElSilbon.Game.Painting;

/// <summary>
/// Village houses as travelers of the 1800s described them: cane filled with clay, some of them whitewashed once, under a steep roof of palm leaves. No glass: a door, and
/// small openings with a shutter, with the light of a clay lamp inside. Each wall and the roof are painted by themselves.
/// </summary>
public static class HousePainter
{
    public const int WallHeight = 434;
    public const int Count = 5;
    public static readonly Vector2I FrontSize = new(804, WallHeight), SideSize = new(564, WallHeight), RoofSize = new(1024, 480);

    private static readonly Color Light = new("#ffc878");

    /// <summary>Clay in three colors, and the last is Juan's house, whitewashed.</summary>
    private static readonly (string Wall, string Door, bool IsWhite)[] Colors =
        [("#8d6b50", "#4a3426", false), ("#a88c6c", "#54402e", false), ("#b7b3a8", "#4a3426", true), ("#c4c0b2", "#4d5f62", true), ("#6e5a4c", "#2c221d", false)];

    /// <summary>Nobody lives in the empty hut, and no lamp burns in it.</summary>
    private static Color LightOf(int which) => which == House.EmptyLook ? new Color("#16110f") : Light;

    public static void Front(Canvas c, int which)
    {
        Wall(c, which, FrontSize.X, 100, 600);
        var door = new Color(Colors[which].Door);
        c.DrawRect(new Rect2(318, 112, 168, 322), door);
        c.DrawRect(new Rect2(334, 126, 136, 308), which == House.HomeLook ? Light : LightOf(which).Darkened(0.28f));
        // The door stands open to the inside.
        c.Shape(door.Darkened(0.2f), new(334, 126), new(372, 140), new(372, 434), new(334, 434));
        for (int i = 1; i < 4; i++)
            c.Line(door.Darkened(0.5f), 3, new Vector2(334 + i * 9, 130 + i * 3), new Vector2(334 + i * 9, 434));
        if (which != House.HomeLook)
            return;
        // Juan's mother has flowers by the door.
        var random = new SeededRandom(73);
        for (int i = 0; i < 16; i++)
        {
            float x = 30 + i * 50;
            if (x is > 300 and < 500)
                continue;
            float tall = (float)random.Range(44, 78);
            c.Line(new Color("#2f6a4a"), 5, new Vector2(x, 432), new Vector2(x + (float)random.Range(-8, 8), 432 - tall));
            for (int k = 0; k < 5; k++)
                c.Ellipse(x + (float)random.Range(-15, 15), 428 - tall * (float)random.Range(0.2, 0.8), 11, 5, (float)random.Range(-1, 1), new Color("#2f7a52"));
            for (int k = 0; k < 5; k++)
                c.Dot(x + 8 * Mathf.Cos(k * 1.257f), 430 - tall + 8 * Mathf.Sin(k * 1.257f), 6, new Color(i % 2 == 0 ? "#d9a53e" : "#c2587e"));
        }
    }

    public static void Side(Canvas c, int which) => Wall(c, which, SideSize.X, 232);

    public static void Back(Canvas c, int which) => Wall(c, which, FrontSize.X, 520);

    /// <param name="openings">Where each small window begins.</param>
    private static void Wall(Canvas c, int which, int wide, params float[] openings)
    {
        (string wall, string door, bool isWhite) = Colors[which];
        var random = new SeededRandom((ulong)(170 + which * 7 + wide));
        float Between(double a, double b) => (float)random.Range(a, b);
        Color clay = new Color("#7d5d45").Darkened(0.2f), face = new Color(wall).Darkened(0.28f);
        c.DrawRect(new Rect2(0, 0, wide, WallHeight), face);
        // Clay put on by hand.
        for (int i = 0; i < wide * 0.9f; i++)
        {
            float x = Between(-20, wide), y = Between(0, WallHeight);
            c.Line(new Color(Between(0, 1) < 0.5 ? face.Lightened(0.1f) : face.Darkened(0.14f), 0.5f), Between(4, 11), new Vector2(x, y), new Vector2(x + Between(14, 52), y + Between(-6, 6)));
        }

        // Splashed by the rain below, and where it has come off one sees the canes.
        for (int i = 0; i < wide / 9; i++)
        {
            float x = Between(-10, wide), tall = Between(14, 64);
            c.Ellipse(x, WallHeight, Between(16, 44), tall, 0, new Color(clay.Darkened(isWhite ? 0.1f : 0.25f), 0.5f));
        }

        for (int i = 0; i < 2 + wide / 400; i++)
        {
            float x = Between(30, wide - 90), y = Between(200, 350);
            if (openings.Any(o => Math.Abs(o + 45 - x) < 110) || (wide == FrontSize.X && x is > 230 and < 520))
                continue;
            c.Shape(clay.Darkened(0.35f), Canvas.Smooth(new(x, y), new(x + 34, y - 18), new(x + 74, y + 4), new(x + 66, y + 40), new(x + 22, y + 46)));
            for (int k = 0; k < 4; k++)
                c.Line(new Color("#a08458").Darkened(0.2f), 5, new Vector2(x + 12 + k * 15, y - 4), new Vector2(x + 10 + k * 15, y + 38));
        }

        foreach (float x in openings)
        {
            c.DrawRect(new Rect2(x - 8, 138, 106, 104), new Color(door));
            c.DrawRect(new Rect2(x, 146, 90, 88), LightOf(which).Darkened(0.12f));
            for (int k = 1; k < 4; k++)
                c.DrawRect(new Rect2(x + k * 22 - 2, 146, 6, 88), new Color(door));
            // The shutter, folded back.
            c.DrawRect(new Rect2(x + 100, 138, 46, 104), new Color(door).Lightened(0.08f));
            c.Line(new Color(door).Darkened(0.4f), 4, new Vector2(x + 122, 140), new Vector2(x + 122, 240));
        }
    }

    /// <summary>Rows of dry palm leaves over a dark ground, and a thick roll of them along the ridge.</summary>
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

        for (int x = 0; x < RoofSize.X; x += 9)
            c.Line(new Color("#97805a").Darkened(Between(0.05, 0.35)), 8, new Vector2(x, Between(0, 4)), new Vector2(x + Between(-5, 5), Between(26, 38)));
    }
}
