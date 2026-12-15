using Godot;

namespace ElSilbon.Game.Painting;

public enum DogPose { Sit, Run, Point, Lunge }

/// <summary>Farm dogs of flat color and dots, all looking to the right. None is ever painted hurt.</summary>
public static class DogPainter
{
    public static readonly Vector2I Size = new(640, 512);
    public const int Looks = 6;

    private sealed record Coat(Color Body, Color Line, Color Dots, Color Ear, Color Eye);

    // The last is Tureco: night blue, so that only El Silbón is truly black.
    private static readonly Coat[] Coats =
    [
        new(new("#b06a3c"), new("#f2c08a"), new("#f6dcae"), new("#7c4426"), new("#241408")),
        new(new("#e6d6ac"), new("#fff6dc"), new("#b5824a"), new("#b98f58"), new("#241408")),
        new(new("#d9deec"), new("#ffffff"), new("#55425a"), new("#55425a"), new("#1a1420")),
        new(new("#8a94b4"), new("#dfe7ff"), new("#e6ecff"), new("#56608a"), new("#141830")),
        new(new("#d8983a"), new("#ffe2a0"), new("#fff0b8"), new("#94601e"), new("#241408")),
        new(new("#1d2750"), new("#9cbcff"), new("#7f9fe6"), new("#141b3a"), new("#ffd94a")),
    ];

    public static string NameOf(int look, DogPose pose) => $"dog-{look}-{pose.ToString().ToLowerInvariant()}";

    public static void Paint(Canvas c, int look, DogPose pose)
    {
        Coat coat = Coats[look];
        if (pose == DogPose.Sit)
        {
            Sit(c, coat);
            return;
        }

        bool lunge = pose == DogPose.Lunge, point = pose == DogPose.Point;
        if (lunge)
        {
            c.DrawSetTransformMatrix(new Transform2D(-0.38f, new Vector2(150, 430)) * Transform2D.Identity.Translated(new Vector2(-150, -420)));
        }

        Color far = coat.Body.Darkened(0.35f);
        Tail(c, coat, lunge ? [new(150, 248), new(80, 220), new(40, 160)] : point ? [new(150, 244), new(90, 236), new(26, 214)] : [new(150, 248), new(84, 214), new(86, 120)]);
        if (lunge)
        {
            c.Limb(far, 42, 22, new(400, 300), new(480, 350), new(560, 330));
            c.Limb(far, 46, 22, new(200, 300), new(150, 380), new(160, 470));
        }
        else if (point)
        {
            c.Limb(far, 42, 22, new(405, 310), new(450, 350), new(420, 400));
            c.Limb(far, 46, 22, new(205, 305), new(196, 400), new(206, 500));
        }
        else
        {
            c.Limb(far, 42, 22, new(395, 310), new(370, 400), new(320, 470));
            c.Limb(far, 46, 22, new(205, 305), new(250, 390), new(262, 496));
        }

        Vector2[] body = Canvas.Smooth(new(448, 246), new(330, 214), new(200, 222), new(136, 262), new(158, 318), new(300, 330), new(430, 336), new(466, 290));
        c.Shape(coat.Body, body);
        c.Line(coat.Line, 5, [.. body, body[0]]);
        if (lunge)
        {
            c.Limb(coat.Body, 44, 24, new(425, 305), new(500, 310), new(575, 260));
            c.Limb(coat.Body, 54, 24, new(172, 290), new(110, 380), new(96, 486));
        }
        else if (point)
        {
            c.Limb(coat.Body, 44, 24, new(428, 310), new(432, 400), new(434, 500));
            c.Limb(coat.Body, 54, 24, new(172, 290), new(146, 400), new(160, 500));
        }
        else
        {
            c.Limb(coat.Body, 44, 24, new(425, 310), new(470, 390), new(500, 476));
            c.Limb(coat.Body, 54, 24, new(172, 290), new(120, 380), new(84, 474));
        }

        Dots(c, coat, new(300, 272), 130, 40);
        c.Limb(coat.Body, 92, 66, new(425, 270), new(452, 220), new(486, 176));
        Head(c, coat, new Vector2(498, 168), lunge);
        if (lunge)
            c.DrawSetTransform(Vector2.Zero);
    }

    private static void Sit(Canvas c, Coat coat)
    {
        Tail(c, coat, [new(226, 470), new(150, 506), new(112, 440)]);
        c.Limb(coat.Body.Darkened(0.35f), 40, 24, new(400, 330), new(398, 420), new(398, 498));
        Vector2[] body = Canvas.Smooth(new(392, 226), new(446, 320), new(436, 430), new(380, 496), new(250, 500), new(204, 440), new(250, 340), new(322, 250));
        c.Shape(coat.Body, body);
        c.Line(coat.Line, 5, [.. body, body[0]]);
        c.Limb(coat.Body, 44, 26, new(424, 330), new(438, 420), new(440, 500));
        c.Line(coat.Line, 5, Canvas.Curve(new(250, 420), new(330, 380), new(352, 490)));
        Dots(c, coat, new(318, 400), 70, 70);
        c.Limb(coat.Body, 92, 70, new(385, 270), new(398, 220), new(412, 170));
        Head(c, coat, new Vector2(424, 160), false);
    }

    private static void Head(Canvas c, Coat coat, Vector2 at, bool open)
    {
        c.Ellipse(at.X, at.Y, 56, 48, -0.1f, coat.Body);
        if (open)
        {
            c.Ellipse(at.X + 56, at.Y + 46, 44, 13, 0.45f, coat.Body);
            c.Shape(new Color("#b8404a"), at + new Vector2(34, 22), at + new Vector2(96, 18), at + new Vector2(86, 58));
            c.Shape(new Color("#fff6dc"), at + new Vector2(80, 22), at + new Vector2(96, 22), at + new Vector2(90, 40));
        }

        c.Ellipse(at.X + 58, at.Y + 12, 48, 22, open ? -0.12f : 0.06f, coat.Body);
        c.Line(coat.Line, 4, Canvas.Curve(at + new Vector2(6, -48), at + new Vector2(60, -34), at + new Vector2(100, 0)));
        c.Dot(at.X + 102, at.Y + 6, 10, new Color("#120c14"));
        Vector2[] ear = Canvas.Smooth(at + new Vector2(-12, -46), at + new Vector2(-50, -20), at + new Vector2(-54, 40), at + new Vector2(-22, 30), at + new Vector2(4, -20));
        c.Shape(coat.Ear, ear);
        c.Line(coat.Line, 3, [.. ear, ear[0]]);
        c.Dot(at.X + 20, at.Y - 12, 10, new Color("#fff8e6"));
        c.Dot(at.X + 23, at.Y - 11, 6, coat.Eye);
    }

    private static void Tail(Canvas c, Coat coat, Vector2[] p)
    {
        c.Limb(coat.Line, 30, 16, p[0], p[1], p[2]);
        c.Limb(coat.Body, 22, 8, p[0], p[1], p[2]);
    }

    private static void Dots(Canvas c, Coat coat, Vector2 middle, float wide, float high)
    {
        for (int i = 0; i < 26; i++)
        {
            float a = i * 2.4f, r = Mathf.Sqrt((i + 0.5f) / 26);
            c.Dot(middle.X + wide * r * Mathf.Cos(a), middle.Y + high * r * Mathf.Sin(a), 4 + i % 3 * 2.4f, coat.Dots);
        }
    }
}
