using Godot;

namespace ElSilbon.Game.Painting;

/// <summary>The one thing in the game with no pattern: a black shape with pale bones in his sack.</summary>
public static class SilbonPainter
{
    public static readonly Vector2I Size = new(1024, 1536);

    public static void Paint(Canvas c)
    {
        const float s = 5f;
        var black = new Color("#050711");
        var bone = new Color("#d6d8c4");
        Vector2 P(float x, float y) => new(440 + x * s, 1520 + y * s);

        c.Ellipse(P(46, -196).X, P(46, -196).Y, 40 * s, 58 * s, 0.35f, black);
        c.Shape(black, P(-15, -232), P(17, -232), P(22, -120), P(13, 0), P(4, 0), P(2, -112), P(-5, 0), P(-15, 0), P(-19, -120));
        c.Line(black, 8 * s, P(-12, -222), P(-29, -150), P(-22, -78));
        c.Line(black, 8 * s, P(13, -224), P(36, -206), P(24, -240));
        foreach ((float x, float y) in new[] { (-12f, -222f), (-29f, -150f), (-22f, -78f), (13f, -224f), (36f, -206f), (24f, -240f) })
            c.Dot(P(x, y).X, P(x, y).Y, 4 * s, black);
        c.Ellipse(P(0, -250).X, P(0, -250).Y, 12 * s, 18 * s, 0, black);
        c.Ellipse(P(0, -264).X, P(0, -264).Y, 44 * s, 8 * s, -0.04f, black);
        c.Ellipse(P(0, -274).X, P(0, -274).Y, 18 * s, 15 * s, 0, black);
        foreach ((float ax, float ay, float bx, float by) in new[] { (40f, -222f, 60f, -204f), (34f, -196f, 62f, -190f), (50f, -176f, 40f, -160f), (28f, -178f, 44f, -186f) })
        {
            c.Line(bone, 3 * s, P(ax, ay), P(bx, by));
            foreach (Vector2 end in new[] { P(ax, ay), P(bx, by) })
            {
                c.Dot(end.X - 1.6f * s, end.Y, 2.6f * s, bone);
                c.Dot(end.X + 1.6f * s, end.Y, 2.6f * s, bone);
            }
        }
    }
}
