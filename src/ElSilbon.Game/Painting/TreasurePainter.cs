using Godot;

namespace ElSilbon.Game.Painting;

/// <summary>What lies under a bluish light among the trees. The shape of the jar is a guess: the stories only say that it is one of clay.</summary>
public static class TreasurePainter
{
    private static readonly Color Gold = new("#f2b632"), Bright = new("#ffe08a"), Old = new("#b97f1e"), Silver = new("#d5dcf0"), Shine = new("#ffffff"), Tarnish = new("#8590b4"), Earth = new("#4a3b48"), Loose = new("#66525c");

    private static void Coin(Canvas c, float x, float y, float turn = 0)
    {
        c.Ellipse(x, y + 6, 31, 17, turn, Old);
        c.Ellipse(x, y, 31, 17, turn, Bright);
        c.Ellipse(x, y, 21, 10, turn, Gold);
    }

    /// <summary>A clay jar, half out of the earth and lying on its side, with gold coins running out of its mouth.</summary>
    public static void Jar(Canvas c)
    {
        c.Ellipse(256, 462, 226, 44, 0, Earth);
        c.Ellipse(300, 446, 170, 34, 0, Loose);
        Color clay = new("#b5623c"), dark = new("#7c3c2c"), light = new("#dc9164");
        c.Shape(clay, Canvas.Smooth(new(214, 262), new(300, 214), new(396, 246), new(446, 334), new(420, 430), new(318, 458), new(226, 430)));
        c.Shape(light, Canvas.Smooth(new(256, 262), new(310, 236), new(380, 258), new(404, 300), new(330, 272), new(270, 290)));
        c.Shape(dark, Canvas.Smooth(new(286, 440), new(380, 420), new(434, 352), new(436, 400), new(400, 444), new(320, 458)));
        // The neck and the rim, toward the left and a little down.
        c.Shape(clay, new(222, 264), new(152, 304), new(170, 430), new(236, 436));
        c.Ellipse(150, 368, 34, 72, -0.12f, light);
        c.Ellipse(146, 368, 24, 58, -0.12f, new Color("#3a1f1f"));
        // A painted band of dots, as on everything here.
        for (int i = 0; i < 7; i++)
            c.Dot(262 + i * 6, 268 + i * 26, 8, new Color("#ffe3b0"));
        foreach ((float x, float y, float turn) in new[] { (150f, 392f, 0.2f), (118f, 416f, -0.1f), (164f, 424f, 0f), (84f, 440f, 0.1f), (136f, 446f, 0f), (190f, 452f, -0.1f), (52f, 460f, 0f), (104f, 468f, 0f), (160f, 474f, 0.1f), (226f, 474f, 0f) })
            Coin(c, x, y, turn);
    }

    /// <summary>A silver spur with a large star.</summary>
    public static void Spur(Canvas c)
    {
        c.Ellipse(256, 416, 200, 34, 0, Earth);
        c.Line(Tarnish, 40, Canvas.Curve(new(70, 300), new(250, 470), new(300, 330), 18));
        c.Line(Silver, 26, Canvas.Curve(new(70, 296), new(250, 462), new(300, 326), 18));
        c.Line(Tarnish, 40, Canvas.Curve(new(120, 220), new(290, 210), new(300, 330), 18));
        c.Line(Silver, 26, Canvas.Curve(new(120, 216), new(286, 208), new(298, 326), 18));
        c.Dot(70, 298, 26, Silver);
        c.Dot(120, 218, 26, Silver);
        c.Dot(70, 298, 11, Earth);
        c.Dot(120, 218, 11, Earth);
        c.Line(Tarnish, 34, new(300, 326), new(372, 300));
        c.Line(Silver, 20, new(300, 324), new(372, 298));
        var star = new Vector2[16];
        for (int i = 0; i < star.Length; i++)
            star[i] = new Vector2(396, 292) + Vector2.FromAngle(i * Mathf.Pi / 8) * (i % 2 == 0 ? 92 : 42);
        c.Shape(Silver, star);
        c.Dot(396, 292, 24, Tarnish);
        c.Dot(396, 292, 10, Shine);
        c.Line(Shine, 7, Canvas.Curve(new(150, 212), new(250, 210), new(284, 262)));
    }

    /// <summary>A silver medal of a saint on a red cord.</summary>
    public static void Medal(Canvas c)
    {
        c.Ellipse(256, 474, 150, 28, 0, Earth);
        c.Line(new Color("#d8483e"), 16, Canvas.Curve(new(256, 210), new(60, 40), new(96, 420), 22));
        c.Line(new Color("#d8483e"), 16, Canvas.Curve(new(256, 210), new(450, 30), new(424, 430), 22));
        c.Dot(256, 206, 24, Silver);
        c.Dot(256, 206, 12, Earth);
        c.Ellipse(256, 342, 108, 134, 0, Tarnish);
        c.Ellipse(256, 338, 98, 124, 0, Silver);
        c.Ellipse(256, 338, 82, 106, 0, new Color("#aab4d2"));
        // Head and halo, and a long robe.
        c.Dot(256, 288, 36, Bright);
        c.Dot(256, 290, 21, Shine);
        c.Shape(Shine, Canvas.Smooth(new(256, 306), new(284, 330), new(300, 412), new(256, 428), new(212, 412), new(228, 330)));
        c.Line(Tarnish, 6, new(256, 330), new(256, 414));
        for (int i = 0; i < 16; i++)
        {
            Vector2 at = new Vector2(256, 338) + Vector2.FromAngle(i * Mathf.Pi / 8) * new Vector2(90, 115);
            c.Dot(at.X, at.Y, 5, Shine);
        }
    }

    /// <summary>A leather purse, so full that it doesn't close.</summary>
    public static void Purse(Canvas c)
    {
        c.Ellipse(256, 470, 190, 34, 0, Earth);
        Color hide = new("#8c5a34"), dark = new("#5f3a26");
        c.Shape(dark, Canvas.Smooth(new(150, 300), new(200, 236), new(312, 236), new(362, 300), new(402, 400), new(356, 466), new(156, 466), new(110, 400)));
        c.Shape(hide, Canvas.Smooth(new(162, 304), new(206, 246), new(306, 246), new(350, 304), new(386, 396), new(342, 454), new(168, 454), new(126, 396)));
        foreach ((float x, float y) in new[] { (206f, 232f), (258f, 222f), (308f, 234f), (232f, 212f), (284f, 210f) })
            Coin(c, x, y);
        c.Shape(dark, new(178, 268), new(188, 246), new(326, 246), new(336, 268));
        c.Line(Bright, 10, new(176, 272), new(338, 272));
        c.Dot(256, 352, 34, dark);
        c.Dot(256, 352, 22, Gold);
        c.Dot(256, 352, 9, Bright);
        Coin(c, 94, 458);
        Coin(c, 404, 464, 0.1f);
        Coin(c, 440, 446, -0.1f);
    }
}
