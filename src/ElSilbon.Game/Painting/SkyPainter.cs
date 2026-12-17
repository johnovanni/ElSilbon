using ElSilbon.Core;
using Godot;

namespace ElSilbon.Game.Painting;

/// <summary>Layered blue brushstrokes, after Reverón's blue period. The strip joins at its ends.</summary>
public static class SkyPainter
{
    public static readonly Vector2I SkySize = new(4096, 1024);
    public static readonly Vector2I MoonSize = new(512, 512);
    public static readonly Vector2I TileSize = new(1024, 1024);

    /// <summary>How far down the picture the true horizon is.</summary>
    public const float Horizon = 0.9f;

    public static void Sky(Canvas c)
    {
        var random = new SeededRandom(41);
        float Between(double a, double b) => (float)random.Range(a, b);
        float horizon = SkySize.Y * Horizon;
        for (int y = 0; y < SkySize.Y; y += 4)
        {
            float t = Math.Min(1, y / horizon);
            c.DrawRect(new Rect2(0, y, SkySize.X, 4), Color.Color8((byte)(10 + t * 38), (byte)(20 + t * 66), (byte)(58 + t * 88)));
        }

        for (int i = 0; i < 5200; i++)
        {
            float x = Between(0, SkySize.X), y = Between(-10, horizon), t = Math.Max(0, y / horizon);
            var color = new Color((40 + t * 70) / 255, (80 + t * 70) / 255, (140 + t * 60) / 255, Between(0.04, 0.16));
            Vector2[] stroke = Canvas.Curve(new(x, y), new(x + 60, y + Between(-9, 9)), new(x + Between(70, 190), y + Between(-7, 7)), 6);
            float width = Between(2, 9);
            c.Line(color, width, stroke);
            c.Line(color, width, [.. stroke.Select(p => p - new Vector2(SkySize.X, 0))]);
        }

        for (int i = 0; i < 420; i++)
            c.Dot(Between(0, SkySize.X), Between(0, horizon * 0.8), Between(0.8, 2.4), new Color(0.9f, 0.93f, 1, Between(0.25, 0.9)));
        Ridge(c, random, horizon - 46, 52, new Color("#27497a"), 92);
        Ridge(c, random, horizon - 16, 44, new Color("#1b3a62"), 70);
    }

    public static void Moon(Canvas c)
    {
        c.Dot(256, 256, 240, new Color("#f3f1dc"));
        foreach ((float x, float y, float r) in new[] { (180f, 205f, 55f), (325f, 332f, 40f), (298f, 160f, 30f) })
            c.Dot(x, y, r, new Color(0.77f, 0.78f, 0.75f, 0.5f));
    }

    public static void Road(Canvas c) =>
        Strokes(c, 7, new Color("#574a4c"), [new(0.74f, 0.63f, 0.55f, 0.17f), new(0.15f, 0.1f, 0.12f, 0.24f), new(0.52f, 0.5f, 0.62f, 0.12f)], 900, 60);

    public static void Ground(Canvas c) =>
        Strokes(c, 8, new Color("#0d2a30"), [new(0.12f, 0.36f, 0.32f, 0.3f), new(0.02f, 0.08f, 0.1f, 0.4f), new(0.16f, 0.3f, 0.45f, 0.2f)], 1500, 40);

    private static void Ridge(Canvas c, SeededRandom random, float foot, float height, Color color, int steps)
    {
        float[] tops = [.. Enumerable.Range(0, steps).Select(_ => foot - (float)random.Range(0.15, 1) * height)];
        float step = SkySize.X / (float)steps;
        for (int i = 0; i < steps; i++)
        {
            float a = tops[i], b = tops[(i + 1) % steps];
            Vector2[] top = Canvas.Curve(new(i * step, a), new((i + 0.5f) * step, Math.Min(a, b) - height * 0.5f), new((i + 1) * step, b), 8);
            c.Shape(color, [.. top, new((i + 1) * step, SkySize.Y), new(i * step, SkySize.Y)]);
        }
    }

    /// <summary>A square of brushstrokes that repeats without a seam.</summary>
    private static void Strokes(Canvas c, ulong seed, Color under, Color[] colors, int count, float longest)
    {
        var random = new SeededRandom(seed);
        c.DrawRect(new Rect2(Vector2.Zero, TileSize), under);
        for (int i = 0; i < count; i++)
        {
            float x = (float)random.Range(0, TileSize.X), y = (float)random.Range(0, TileSize.Y);
            float rx = (float)random.Range(longest / 4, longest), ry = (float)random.Range(3, 10);
            Color color = random.Pick(colors);
            foreach (int dx in new[] { 0, -TileSize.X, TileSize.X })
                foreach (int dy in new[] { 0, -TileSize.Y, TileSize.Y })
                    if (x + dx + rx > 0 && x + dx - rx < TileSize.X && y + dy + ry > 0 && y + dy - ry < TileSize.Y)
                        c.Ellipse(x + dx, y + dy, rx, ry, 0, color);
        }
    }
}
