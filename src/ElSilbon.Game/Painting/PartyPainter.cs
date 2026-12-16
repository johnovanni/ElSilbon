using ElSilbon.Core;
using Godot;

namespace ElSilbon.Game.Painting;

/// <summary>
/// The party in a village: harp, cuatro and maracas, as the music of the plains is played, and couples who dance the joropo. Flat colors and dots.
/// The lower half is quiet, because the choices stand there.
/// </summary>
public static class PartyPainter
{
    public static readonly Vector2I Size = new(1920, 1080);

    private const float Ground = 560;
    private static readonly Color Cream = new("#efe6cc"), Straw = new("#e3c47c"), Ink = new("#141a3c");
    private static readonly Color[] Skins = [new("#8a5636"), new("#a86c44"), new("#6f4229"), new("#bb8058")];

    public static void Paint(Canvas c)
    {
        var random = new SeededRandom(301);
        Sky(c, random);
        // Dark palms behind the houses.
        foreach ((float x, float tall) in new[] { (70f, 330f), (330f, 250f), (690f, 300f), (1010f, 270f), (1290f, 330f), (1600f, 260f), (1850f, 340f) })
            Palm(c, x, 470, tall);
        c.DrawRect(new Rect2(0, 440, Size.X, Size.Y - 440), new Color("#1b2348"));
        Floor(c, random);
        House(c, 0, new Vector2(20, 222), 0.6f);
        House(c, 1, new Vector2(1400, 214), 0.62f);
        House(c, 2, new Vector2(760, 262), 0.46f);
        Lamps(c);

        Harpist(c, new Vector2(660, Ground - 6));
        Player(c, new Vector2(815, Ground + 4), 1, new Color("#c2483a"), Skins[1]);
        Maracas(c, new Vector2(935, Ground), Skins[2]);
        Couple(c, new Vector2(1140, Ground + 26), new Color("#e0558c"), new Color("#f2b63c"), Skins[0], 1);
        Couple(c, new Vector2(1395, Ground + 2), new Color("#2f9a8a"), new Color("#fff0b8"), Skins[3], -1);
        Table(c, new Vector2(330, Ground + 22));
        Watcher(c, new Vector2(505, Ground + 8), new Color("#b0503a"), Skins[3]);
        Watcher(c, new Vector2(1600, Ground + 14), new Color("#3f6fb0"), Skins[1]);
        Watcher(c, new Vector2(1700, Ground + 4), new Color("#d8983a"), Skins[2]);
    }

    private static void Sky(Canvas c, SeededRandom random)
    {
        float Between(double a, double b) => (float)random.Range(a, b);
        c.DrawRect(new Rect2(Vector2.Zero, Size), new Color("#101c50"));
        for (int i = 0; i < 1500; i++)
        {
            float y = Between(-10, 480), x = Between(-60, Size.X), wide = Between(50, 190);
            Color blue = new Color("#0c1642").Lerp(new Color("#3d6cb4"), Mathf.Clamp(y / 620 + Between(-0.22, 0.2), 0, 1));
            c.Line(new Color(blue, 0.7f), Between(5, 15), Canvas.Curve(new(x, y), new(x + wide / 2, y + Between(-12, 12)), new(x + wide, y + Between(-8, 8)), 6));
        }

        for (int i = 0; i < 70; i++)
            c.Dot(Between(0, Size.X), Between(0, 260), Between(1.5, 3.4), new Color("#dfe8ff"));
        for (int i = 7; i > 0; i--)
            c.Dot(1130, 118, 62 + i * 15, new Color(0.75f, 0.83f, 1, 0.05f));
        c.Dot(1130, 118, 62, new Color("#f3f1dc"));
        c.Dot(1108, 100, 12, new Color("#d8d6c0"));
        c.Dot(1152, 136, 9, new Color("#d8d6c0"));
    }

    private static void Palm(Canvas c, float x, float foot, float tall)
    {
        var dark = new Color("#14305a");
        c.Limb(dark, 22, 13, new(x, foot), new(x + 14, foot - tall / 2), new(x + 4, foot - tall));
        for (int i = 0; i < 9; i++)
        {
            float a = Mathf.Pi * (0.02f + i * 0.12f);
            Vector2 top = new(x + 4, foot - tall), tip = top + new Vector2(-Mathf.Cos(a) * 130, -Mathf.Sin(a) * 60 + 46);
            c.Limb(i % 2 == 0 ? new Color("#1d4a78") : dark, 20, 4, top, top.Lerp(tip, 0.5f) + new Vector2(0, -46), tip);
        }
    }

    private static void Floor(Canvas c, SeededRandom random)
    {
        float Between(double a, double b) => (float)random.Range(a, b);
        // Trodden earth in the light of the lamps.
        for (int i = 16; i > 0; i--)
            c.Ellipse(960, 590, 560 + i * 34, 60 + i * 12, 0, new Color(0.62f, 0.38f, 0.22f, 0.075f));
        for (int i = 0; i < 900; i++)
        {
            float x = Between(0, Size.X), y = Between(470, Size.Y);
            float lit = Mathf.Clamp(1 - new Vector2((x - 960) / 1050, (y - 590) / 250).Length(), 0, 1);
            c.Line(new Color(new Color("#2a3566").Lerp(new Color("#c58a56"), lit), 0.4f), Between(3, 7), new(x, y), new(x + Between(20, 70), y + Between(-4, 4)));
        }
    }

    private static void House(Canvas c, int which, Vector2 at, float scale)
    {
        c.DrawSetTransform(at + new Vector2(0, 60 * scale), 0, new Vector2(scale, scale));
        HousePainter.Front(c, which);
        c.Shape(new Color("#4a3a32"), new(-80, 30), new(884, 30), new(700, -250), new(104, -250));
        for (int row = 0; row < 6; row++)
            for (int i = 0; i < 46; i++)
            {
                float t = row / 6f, x = Mathf.Lerp(Mathf.Lerp(104, -80, t), Mathf.Lerp(700, 884, t), (i + 0.5f) / 46), y = -250 + row * 46;
                c.Line(new Color("#8a7350").Darkened(0.12f + (i * 7 + row * 5) % 9 * 0.04f), 8, new(x, y), new(x + (x - 402) * 0.04f, y + 56));
            }

        for (int x = 112; x < 700; x += 28)
            c.Dot(x, -246, 7, new Color("#e0c27c"));
        c.DrawSetTransform(Vector2.Zero);
    }

    /// <summary>Lamps on two ropes from side to side.</summary>
    private static void Lamps(Canvas c)
    {
        foreach ((Vector2 a, Vector2 b, float sag) in new[] { (new Vector2(0, 170), new Vector2(980, 196), 130f), (new Vector2(980, 196), new Vector2(1920, 160), 120f) })
        {
            Vector2[] rope = Canvas.Curve(a, (a + b) / 2 + new Vector2(0, sag), b, 40);
            c.Line(new Color("#0c1233"), 4, rope);
            for (int i = 3; i < rope.Length; i += 5)
            {
                Vector2 p = rope[i] + new Vector2(0, 20);
                for (int k = 5; k > 0; k--)
                    c.Dot(p.X, p.Y, 12 + k * 13, new Color(1, 0.74f, 0.32f, 0.06f));
                Color paper = (i / 5 % 3) switch { 0 => new("#ffd884"), 1 => new("#ff9a76"), _ => new("#9be0b8") };
                c.Ellipse(p.X, p.Y, 13, 17, 0, paper);
                c.Dot(p.X, p.Y, 6, new Color("#fff8dc"));
            }
        }
    }

    private static void Head(Canvas c, Vector2 at, Color skin, bool hat, float look = 0)
    {
        c.Ellipse(at.X, at.Y, 17, 21, look * 0.1f, skin);
        c.Dot(at.X + look * 9, at.Y - 2, 2.6f, Ink);
        c.Line(new Color("#5a1f22"), 3, Canvas.Curve(at + new Vector2(look * 6 - 6, 7), at + new Vector2(look * 6, 15), at + new Vector2(look * 6 + 6, 7), 6));
        if (hat)
        {
            c.Shape(Straw, Canvas.Smooth(at + new Vector2(-17, -12), at + new Vector2(-13, -38), at + new Vector2(13, -38), at + new Vector2(17, -12)));
            c.Ellipse(at.X, at.Y - 13, 37, 8, 0, Straw);
            c.Line(new Color("#7a3b2e"), 5, at + new Vector2(-16, -18), at + new Vector2(16, -18));
        }
        else
        {
            c.Shape(new Color("#2a1a1c"), Canvas.Smooth(at + new Vector2(-19, 4), at + new Vector2(-17, -20), at + new Vector2(0, -27), at + new Vector2(17, -20), at + new Vector2(16, -8), at + new Vector2(0, -15), at + new Vector2(-11, -4)));
            c.Dot(at.X - 13, at.Y - 19, 8, new Color("#e0558c"));
            c.Dot(at.X - 13, at.Y - 19, 3.5f, new Color("#fff0b8"));
        }
    }

    /// <summary>A man in the white suit of the plains, or in a shirt of some color.</summary>
    private static void Man(Canvas c, Vector2 foot, Color suit, Color skin, Vector2 leftHand, Vector2 rightHand, float step = 0, bool hat = true, float look = 0)
    {
        c.Limb(suit.Darkened(0.16f), 25, 19, foot + new Vector2(-10, -96), foot + new Vector2(-14 - step, -50), foot + new Vector2(-14 - step * 1.6f, -8));
        c.Limb(suit.Darkened(0.08f), 25, 19, foot + new Vector2(10, -96), foot + new Vector2(16 + step, -52), foot + new Vector2(13 + step * 0.4f, -8));
        c.Ellipse(foot.X - 17 - step * 1.6f, foot.Y - 3, 16, 6, 0, Ink);
        c.Ellipse(foot.X + 17 + step * 0.4f, foot.Y - 3, 16, 6, 0, Ink);
        c.Shape(suit, Canvas.Smooth(foot + new Vector2(-27, -172), foot + new Vector2(0, -180), foot + new Vector2(27, -172), foot + new Vector2(24, -120), foot + new Vector2(23, -88), foot + new Vector2(-23, -88), foot + new Vector2(-24, -120)));
        for (int i = 0; i < 5; i++)
            c.Dot(foot.X, foot.Y - 168 + i * 17, 2.6f, new Color("#b98a3c"));
        foreach ((Vector2 hand, int side) in new[] { (leftHand, -1), (rightHand, 1) })
        {
            Vector2 shoulder = foot + new Vector2(side * 24, -166), to = foot + hand, bend = (shoulder + to) / 2 + new Vector2(side * 16, 14);
            c.Limb(suit.Darkened(0.05f), 18, 13, shoulder, bend, to);
            c.Dot(to.X, to.Y, 8, skin);
        }

        c.Limb(skin, 13, 12, foot + new Vector2(0, -176), foot + new Vector2(0, -186), foot + new Vector2(0, -192));
        Head(c, foot + new Vector2(0, -206), skin, hat, look);
    }

    /// <summary>A woman whose wide flowered skirt flies as she turns.</summary>
    private static void Woman(Canvas c, Vector2 foot, Color skirt, Color flowers, Color skin, Vector2 leftHand, Vector2 rightHand, float look)
    {
        c.Limb(skin, 11, 8, foot + new Vector2(-8, -40), foot + new Vector2(-10, -20), foot + new Vector2(-12, -4));
        c.Limb(skin, 11, 8, foot + new Vector2(10, -40), foot + new Vector2(16, -22), foot + new Vector2(22, -8));
        Vector2[] wide = Canvas.Smooth(foot + new Vector2(-14, -112), foot + new Vector2(14, -112), foot + new Vector2(60, -62), foot + new Vector2(92, -26), foot + new Vector2(40, -20), foot + new Vector2(0, -12), foot + new Vector2(-44, -20), foot + new Vector2(-88, -36), foot + new Vector2(-54, -70));
        c.Shape(skirt, wide);
        c.Line(flowers, 4, [.. wide, wide[0]]);
        foreach ((float x, float y) in new[] { (-58f, -46f), (-30f, -36f), (0f, -30f), (30f, -38f), (60f, -40f), (-28f, -66f), (4f, -60f), (32f, -68f), (-6f, -88f) })
        {
            for (int k = 0; k < 5; k++)
                c.Dot(foot.X + x + 6 * Mathf.Cos(k * 1.257f), foot.Y + y + 6 * Mathf.Sin(k * 1.257f), 4, flowers);
            c.Dot(foot.X + x, foot.Y + y, 3, Ink);
        }

        c.Shape(Cream, Canvas.Smooth(foot + new Vector2(-19, -164), foot + new Vector2(0, -158), foot + new Vector2(19, -164), foot + new Vector2(15, -130), foot + new Vector2(15, -108), foot + new Vector2(-15, -108), foot + new Vector2(-15, -130)));
        c.Line(flowers, 5, foot + new Vector2(-18, -158), foot + new Vector2(0, -148), foot + new Vector2(18, -158));
        foreach ((Vector2 hand, int side) in new[] { (leftHand, -1), (rightHand, 1) })
        {
            Vector2 shoulder = foot + new Vector2(side * 17, -158), to = foot + hand;
            c.Limb(skin, 12, 9, shoulder, (shoulder + to) / 2 + new Vector2(side * 14, 10), to);
        }

        c.Limb(skin, 11, 10, foot + new Vector2(0, -162), foot + new Vector2(0, -172), foot + new Vector2(0, -178));
        Head(c, foot + new Vector2(0, -192), skin, false, look);
    }

    /// <param name="side">1 if he is on the left.</param>
    private static void Couple(Canvas c, Vector2 at, Color skirt, Color flowers, Color skin, int side)
    {
        Shadow(c, at, 150);
        Vector2 his = at + new Vector2(-44 * side, 0), hers = at + new Vector2(44 * side, 4);
        Vector2 high = at + new Vector2(0, -196), low = at + new Vector2(0, -120);
        Man(c, his, Cream, skin, (side > 0 ? low + new Vector2(-70, 6) : high) - his, (side > 0 ? high : low + new Vector2(70, 6)) - his, 10, true, side);
        Woman(c, hers, skirt, flowers, skin.Lightened(0.06f), (side > 0 ? high : low + new Vector2(-96, 30)) - hers, (side > 0 ? low + new Vector2(96, 30) : high) - hers, -side);
    }

    private static void Harpist(Canvas c, Vector2 at)
    {
        Shadow(c, at, 130);
        Man(c, at + new Vector2(-34, 0), Cream, Skins[0], new(34, -126), new(58, -150), 4, true, 1);
        // The harp of the plains: a deep box, a curved neck and many strings.
        Vector2 foot = at + new Vector2(22, -2), top = at + new Vector2(10, -236), front = at + new Vector2(98, -262);
        c.Shape(new Color("#7a3b2e"), foot + new Vector2(-14, 0), foot + new Vector2(34, 0), top + new Vector2(16, 0), top + new Vector2(-6, 2));
        c.Line(new Color("#f2b63c"), 4, foot + new Vector2(-12, -2), top + new Vector2(-4, 4));
        c.Limb(new Color("#b0703a"), 17, 14, foot + new Vector2(30, -6), at + new Vector2(88, -120), front);
        c.Limb(new Color("#b0703a"), 18, 15, top, at + new Vector2(52, -222), front);
        for (int i = 1; i < 15; i++)
        {
            float t = i / 15f;
            Vector2 from = (foot + new Vector2(26, -6)).Lerp(top + new Vector2(10, 0), t * 0.94f);
            Vector2 to = front.Lerp(top, 1 - (1 - t) * 0.9f) + new Vector2(0, 12 + 22 * Mathf.Sin(t * Mathf.Pi));
            c.Line(new Color("#fff0c8"), 1.6f, from, to);
        }

        c.Dot(front.X, front.Y, 10, new Color("#f2b63c"));
    }

    /// <summary>With the cuatro, a small guitar of four strings.</summary>
    private static void Player(Canvas c, Vector2 at, int side, Color shirt, Color skin)
    {
        Shadow(c, at, 70);
        Man(c, at, shirt, skin, new(-14, -118), new(60, -154), 5, true, side);
        var wood = new Color("#d8983a");
        c.Limb(new Color("#6f4229"), 10, 8, at + new Vector2(10, -124), at + new Vector2(40, -143), at + new Vector2(74, -164));
        c.Ellipse(at.X - 12, at.Y - 112, 27, 22, -0.5f, wood);
        c.Ellipse(at.X + 10, at.Y - 124, 20, 17, -0.5f, wood);
        c.Dot(at.X + 1, at.Y - 119, 8, Ink);
        c.Line(new Color("#fff0c8"), 2, at + new Vector2(-24, -104), at + new Vector2(72, -162));
        c.Dot(at.X - 16, at.Y - 108, 7, skin);
    }

    private static void Maracas(Canvas c, Vector2 at, Color skin)
    {
        Shadow(c, at, 70);
        Man(c, at, new Color("#2f7f9a"), skin, new(-44, -186), new(50, -150), 6, true, -1);
        foreach ((Vector2 hand, Vector2 up) in new[] { (new Vector2(-44, -186), new Vector2(-8, -30)), (new Vector2(50, -150), new Vector2(16, -28)) })
        {
            c.Limb(new Color("#8a6a50"), 6, 6, at + hand, at + hand + up * 0.5f, at + hand + up);
            Vector2 gourd = at + hand + up * 1.3f;
            c.Ellipse(gourd.X, gourd.Y, 15, 18, 0.2f, new Color("#e4572e"));
            for (int i = 0; i < 6; i++)
                c.Dot(gourd.X + 9 * Mathf.Cos(i * 1.05f), gourd.Y + 11 * Mathf.Sin(i * 1.05f), 2.6f, new Color("#fff0b8"));
        }
    }

    private static void Watcher(Canvas c, Vector2 at, Color shirt, Color skin)
    {
        Shadow(c, at, 60);
        bool left = at.X < 960;
        Man(c, at, shirt, skin, new(-12, -132), new(12, -130), 2, left, left ? 1 : -1);
        // Clapping.
        c.Dot(at.X, at.Y - 134, 10, skin);
    }

    /// <summary>Bottles, glasses, corn cakes and coffee.</summary>
    private static void Table(Canvas c, Vector2 at)
    {
        Shadow(c, at, 170);
        foreach (int side in new[] { -1, 1 })
            c.Limb(new Color("#4a3028"), 13, 11, at + new Vector2(side * 118, -78), at + new Vector2(side * 122, -40), at + new Vector2(side * 126, 0));
        c.Shape(new Color("#c2483a"), at + new Vector2(-150, -92), at + new Vector2(150, -92), at + new Vector2(162, -44), at + new Vector2(-162, -44));
        for (int i = 0; i < 12; i++)
            c.Dot(at.X - 140 + i * 25.5f, at.Y - 56, 6, new Color("#fff0b8"));
        c.Line(new Color("#fff0b8"), 5, at + new Vector2(-152, -91), at + new Vector2(152, -91));
        foreach ((float x, Color glass) in new[] { (-118f, new Color("#3f9a6a")), (-88f, new Color("#8a5a2c")), (-58f, new Color("#3f9a6a")) })
        {
            c.Limb(glass, 21, 21, at + new Vector2(x, -96), at + new Vector2(x, -116), at + new Vector2(x, -132));
            c.Limb(glass, 9, 8, at + new Vector2(x, -136), at + new Vector2(x, -150), at + new Vector2(x, -162));
            c.Line(new Color("#e8fff0"), 3, at + new Vector2(x - 5, -104), at + new Vector2(x - 5, -130));
        }

        foreach (float x in new[] { -18f, 14f })
            c.Shape(new Color("#ffe9a8"), at + new Vector2(x - 8, -118), at + new Vector2(x + 8, -118), at + new Vector2(x + 6, -93), at + new Vector2(x - 6, -93));
        c.Ellipse(at.X + 92, at.Y - 98, 46, 10, 0, Cream);
        foreach ((float x, float y) in new[] { (70f, -106f), (96f, -106f), (118f, -105f), (84f, -118f), (106f, -118f) })
        {
            c.Ellipse(at.X + x, at.Y + y, 17, 9, 0, new Color("#e8b860"));
            c.Ellipse(at.X + x, at.Y + y - 3, 12, 5, 0, new Color("#fff0c0"));
        }
    }

    private static void Shadow(Canvas c, Vector2 at, float wide) => c.Ellipse(at.X, at.Y, wide / 2 + 14, 9, 0, new Color(0.03f, 0.04f, 0.12f, 0.5f));
}
