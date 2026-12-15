using ElSilbon.Core;
using Godot;

namespace ElSilbon.Game.Painting;

/// <summary>Plants of flat color with veins and dots, in the spirit of Venezuelan naive painting.</summary>
public static class PlantPainter
{
    public static readonly Vector2I BushSize = new(1024, 576);
    public static readonly Vector2I PalmSize = new(1024, 1408);
    public static readonly Vector2I FlowerSize = new(512, 512);

    private sealed record Palette(Color Fill, Color Vein, Color Dots);

    private static readonly Palette[] Palettes =
    [
        new(new("#0f4a3c"), new("#2f9a6a"), new("#a7e08a")),
        new(new("#12405a"), new("#2b86a0"), new("#9fe3dc")),
        new(new("#1d5230"), new("#5aa845"), new("#e0e37a")),
        new(new("#2b2f6a"), new("#6a66c0"), new("#d7b8f2")),
        new(new("#0c3a38"), new("#1f7d6e"), new("#7fd9b0")),
    ];

    private static readonly Color[] Petals = [new("#f2b63c"), new("#ef6a4c"), new("#f5e6c0"), new("#e0558c")];

    public static int PaletteCount => Palettes.Length;

    public static void Bush(Canvas c, int palette, int variant)
    {
        const float s = 2.7f;
        var random = new SeededRandom((ulong)(100 + palette * 10 + variant));
        float Between(double a, double b) => (float)random.Range(a, b);
        Palette p = Palettes[palette];
        int leaves = 13 + (int)Between(0, 7);
        // Outer leaves first, so the middle ones lie in front.
        foreach (int i in Enumerable.Range(0, leaves).OrderByDescending(i => Math.Abs(i + 0.5 - leaves / 2.0)))
        {
            float angle = -Mathf.Pi * (0.04f + 0.92f * (i + 0.5f) / leaves) + Between(-0.12, 0.12);
            Leaf(c, new Vector2(512 + Between(-14, 14) * s, 566), Between(95, 175) * s, Between(17, 32) * s, angle, p, s);
        }

        if (variant == 0)
            return;
        for (int i = 0; i < 4 + variant; i++)
        {
            float angle = -Mathf.Pi * Between(0.12, 0.88), reach = Between(70, 125) * s;
            Vector2 at = new Vector2(512, 566) + Vector2.FromAngle(angle) * reach;
            c.Line(p.Vein, 2 * s, new Vector2(512, 566), at);
            Flower(c, at.X, at.Y, s, random.Pick(Petals));
        }
    }

    public static void Palm(Canvas c, int palette, int variant)
    {
        const float s = 2.2f;
        var random = new SeededRandom((ulong)(500 + palette * 10 + variant));
        float Between(double a, double b) => (float)random.Range(a, b);
        Palette p = Palettes[palette];
        float height = 420 * s, lean = Between(-26, 26) * s;
        var foot = new Vector2(512, 1404);
        var top = new Vector2(512 + lean, 1404 - height);
        Vector2 At(float t) => foot.Lerp(new Vector2(512 + lean * 0.2f, foot.Y - height / 2), t)
            .Lerp(new Vector2(512 + lean * 0.2f, foot.Y - height / 2).Lerp(top, t), t);

        c.Line(new Color("#14222f"), 24 * s, [.. Enumerable.Range(0, 25).Select(i => At(i / 24f))]);
        for (int i = 1; i < 18; i++)
        {
            Vector2 at = At(i / 18f);
            c.Line(new Color("#476a86"), 2.4f * s, at + new Vector2(-11 * s, 0), at + new Vector2(11 * s, -4 * s));
        }

        for (int i = 0; i < 17; i++)
        {
            float angle = -Mathf.Pi * (i / 16f * 1.44f - 0.22f) + Between(-0.08, 0.08);
            Leaf(c, top, Between(150, 212) * s, 20 * s, angle, p, s);
        }
    }

    public static void FlowerPatch(Canvas c, int variant)
    {
        const float s = 3f;
        var random = new SeededRandom((ulong)(900 + variant));
        float Between(double a, double b) => (float)random.Range(a, b);
        Palette p = Palettes[variant % Palettes.Length];
        for (int i = 0; i < 9; i++)
        {
            float x = 256 + Between(-60, 60) * s, tall = Between(50, 130) * s;
            c.Line(p.Vein, 3 * s, Canvas.Curve(new(x * 0.4f + 154, 508), new(x, 508 - tall / 2), new(x, 508 - tall)));
            Leaf(c, new(x * 0.4f + 154, 508), Between(45, 80) * s, 13 * s, -Mathf.Pi * (float)random.Range(0.15, 0.85), p, s * 0.55f);
            Flower(c, x, 508 - tall, s * 1.2f, Petals[variant]);
        }
    }

    /// <summary>A low bush hung with red chili peppers. Nothing else in the jungle is this red.</summary>
    public static void ChiliBush(Canvas c)
    {
        const float s = 2.4f;
        var random = new SeededRandom(950);
        float Between(double a, double b) => (float)random.Range(a, b);
        var foot = new Vector2(256, 506);
        for (int i = 0; i < 15; i++)
            Leaf(c, foot, Between(88, 104) * s, 22 * s, -Mathf.Pi * (0.08f + 0.84f * (i + 0.5f) / 15) + Between(-0.08, 0.08), Palettes[2], s);
        for (int i = 0; i < 15; i++)
        {
            float angle = -Mathf.Pi * (0.14f + 0.72f * (i % 5 + 0.5f) / 5) + Between(-0.1, 0.1);
            Vector2 at = foot + Vector2.FromAngle(angle) * (110 + i / 5 * 62 + Between(-14, 14));
            Vector2[] pod = Canvas.Curve(at, at + new Vector2(6, 34), at + new Vector2(Between(-18, 18), 72), 10);
            for (int k = 0; k < pod.Length; k++)
                c.Dot(pod[k].X, pod[k].Y, Mathf.Lerp(15, 3, k / 10f), new Color(i % 4 == 0 ? "#ff9a2e" : "#f03a22"));
            c.Line(new Color("#ffd2a0"), 3, pod[1] - new Vector2(5, 0), pod[5] - new Vector2(4, 0));
            c.Dot(at.X, at.Y - 10, 8, new Color("#a7e08a"));
        }
    }

    private static void Flower(Canvas c, float x, float y, float s, Color petal)
    {
        for (int k = 0; k < 6; k++)
            c.Dot(x + 8 * s * Mathf.Cos(k * 1.047f), y + 8 * s * Mathf.Sin(k * 1.047f), 5 * s, petal);
        c.Dot(x, y, 4 * s, new Color("#3a1c38"));
    }

    private static void Leaf(Canvas c, Vector2 at, float length, float width, float angle, Palette p, float s)
    {
        c.DrawSetTransform(at, angle);
        var tip = new Vector2(length, 0);
        Vector2[] outline = [.. Canvas.Curve(Vector2.Zero, new(length * 0.45f, -width), tip),
            .. Canvas.Curve(tip, new(length * 0.45f, width), Vector2.Zero).Skip(1).SkipLast(1)];
        c.Shape(p.Fill, outline);
        c.Line(p.Vein, 1.8f * s, [.. outline, outline[0]]);
        c.Line(p.Vein, 1.8f * s, Vector2.Zero, new(length * 0.95f, 0));
        for (int i = 1; i < 7; i++)
        {
            float t = i / 7.5f, across = width * 0.345f * Mathf.Sin(Mathf.Pi * Math.Min(t * 1.1f, 1));
            c.Dot(length * t, across, 2.3f * s, p.Dots);
            c.Dot(length * t, -across, 2.3f * s, p.Dots);
        }

        c.DrawSetTransform(Vector2.Zero);
    }
}
