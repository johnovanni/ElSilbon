using Godot;

namespace ElSilbon.Game.Painting;

/// <summary>The one thing in the game with no pattern: a tall black shape with pale bones in his sack.</summary>
public static class SilbonPainter
{
    public static readonly Vector2I Size = new(1024, 1536);

    /// <summary>The share of the picture's height that he fills.</summary>
    public const float FilledHeight = 0.95f;

    private static readonly Color Black = new("#04050c");
    private static readonly Color Bone = new("#d6d8c4");

    public static void Paint(Canvas c)
    {
        // The sack hangs from his shoulder, lumpy with bones.
        c.Shape(Black, Smooth(new(520, 400), new(640, 330), new(800, 420), new(860, 610), new(800, 800), new(650, 840), new(540, 740), new(500, 560)));
        c.Line(Black, 26, Canvas.Curve(new(395, 360), new(500, 300), new(640, 380)));

        // Long thin legs in ragged trousers, and a stooped back.
        Limb(c, 34, 22, new(425, 800), new(398, 1120), new(372, 1500));
        Limb(c, 34, 22, new(480, 800), new(505, 1130), new(498, 1500));
        c.Shape(Black, new(392, 1180), new(372, 1330), new(360, 1290), new(352, 1372), new(398, 1350), new(412, 1398), new(420, 1180));
        c.Shape(Black, new(486, 1180), new(478, 1372), new(502, 1330), new(526, 1392), new(530, 1300), new(528, 1180));
        c.Ellipse(352, 1506, 46, 11, 0, Black);
        c.Ellipse(480, 1506, 48, 11, 0, Black);
        c.Shape(Black, Smooth(new(400, 345), new(500, 350), new(540, 440), new(520, 620), new(528, 830), new(390, 830), new(396, 640), new(360, 450)));

        // One arm hangs almost to the knee; the other holds the sack.
        Limb(c, 30, 17, new(378, 400), new(318, 640), new(330, 905));
        foreach ((float x, float y) in new[] { (296f, 985f), (314f, 1010f), (334f, 1016f), (354f, 1000f) })
            Limb(c, 13, 4, new(330, 900), new((x + 326) / 2, 955), new(x, y));
        Limb(c, 30, 18, new(515, 400), new(610, 500), new(596, 372));

        // A thin neck, a long bowed head and the wide hat.
        Limb(c, 34, 26, new(440, 372), new(428, 330), new(418, 290));
        c.Ellipse(410, 250, 40, 64, 0.14f, Black);
        c.Shape(Black, Smooth(new(180, 214), new(290, 178), new(420, 170), new(560, 190), new(668, 238), new(540, 236), new(400, 226), new(280, 226)));
        c.Shape(Black, Smooth(new(330, 190), new(346, 92), new(420, 70), new(498, 100), new(508, 196)));

        foreach ((float ax, float ay, float bx, float by) in new[]
                 {
                     (600f, 470f, 720f, 440f), (640f, 560f, 780f, 600f), (590f, 640f, 690f, 720f), (740f, 500f, 800f, 560f), (720f, 700f, 770f, 650f),
                 })
            LongBone(c, new(ax, ay), new(bx, by));
    }

    private static void LongBone(Canvas c, Vector2 a, Vector2 b)
    {
        c.Line(Bone, 12, a, b);
        Vector2 side = (b - a).Normalized().Orthogonal() * 8;
        foreach (Vector2 end in new[] { a, b })
        {
            c.Dot(end.X + side.X, end.Y + side.Y, 10, Bone);
            c.Dot(end.X - side.X, end.Y - side.Y, 10, Bone);
        }
    }

    /// <summary>A bent limb that gets thinner toward its end.</summary>
    private static void Limb(Canvas c, float thick, float thin, Vector2 from, Vector2 bend, Vector2 to)
    {
        Vector2[] middle = Canvas.Curve(from, bend, to, 24);
        for (int i = 0; i < middle.Length; i++)
            c.Dot(middle[i].X, middle[i].Y, Mathf.Lerp(thick, thin, i / 24f) / 2, Black);
        for (int i = 1; i < middle.Length; i++)
            c.Line(Black, Mathf.Lerp(thick, thin, i / 24f), middle[i - 1], middle[i]);
    }

    /// <summary>A rounded outline through these points.</summary>
    private static Vector2[] Smooth(params Vector2[] p)
    {
        var points = new List<Vector2>();
        for (int i = 0; i < p.Length; i++)
            for (int k = 0; k < 8; k++)
                points.Add(p[i].CubicInterpolate(p[(i + 1) % p.Length], p[(i + p.Length - 1) % p.Length], p[(i + 2) % p.Length], k / 8f));
        return [.. points];
    }
}
