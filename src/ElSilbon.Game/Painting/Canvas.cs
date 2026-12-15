using Godot;

namespace ElSilbon.Game.Painting;

/// <summary>A surface for painting a picture once, with helpers for the shapes the pictures are made of.</summary>
public partial class Canvas : Node2D
{
    public Action<Canvas> Paint { get; set; } = _ => { };

    public override void _Draw() => Paint(this);

    public void Shape(Color color, params Vector2[] points) => DrawColoredPolygon(points, color);

    public void Line(Color color, float width, params Vector2[] points) => DrawPolyline(points, color, width);

    public void Dot(float x, float y, float radius, Color color) => DrawCircle(new Vector2(x, y), radius, color);

    public void Ellipse(float x, float y, float rx, float ry, float turn, Color color)
    {
        var points = new Vector2[28];
        for (int i = 0; i < points.Length; i++)
        {
            float a = Mathf.Tau * i / points.Length;
            points[i] = new Vector2(x, y) + new Vector2(rx * Mathf.Cos(a), ry * Mathf.Sin(a)).Rotated(turn);
        }

        DrawColoredPolygon(points, color);
    }

    /// <summary>A bent limb that gets thinner toward its end.</summary>
    public void Limb(Color color, float thick, float thin, Vector2 from, Vector2 bend, Vector2 to)
    {
        Vector2[] middle = Curve(from, bend, to, 24);
        for (int i = 0; i < middle.Length; i++)
            Dot(middle[i].X, middle[i].Y, Mathf.Lerp(thick, thin, i / 24f) / 2, color);
        for (int i = 1; i < middle.Length; i++)
            Line(color, Mathf.Lerp(thick, thin, i / 24f), middle[i - 1], middle[i]);
    }

    /// <summary>A rounded outline through these points.</summary>
    public static Vector2[] Smooth(params Vector2[] p)
    {
        var points = new List<Vector2>();
        for (int i = 0; i < p.Length; i++)
            for (int k = 0; k < 8; k++)
                points.Add(p[i].CubicInterpolate(p[(i + 1) % p.Length], p[(i + p.Length - 1) % p.Length], p[(i + 2) % p.Length], k / 8f));
        return [.. points];
    }

    /// <summary>Points along a curve from a to c that bends toward b.</summary>
    public static Vector2[] Curve(Vector2 a, Vector2 b, Vector2 c, int steps = 12)
    {
        var points = new Vector2[steps + 1];
        for (int i = 0; i <= steps; i++)
        {
            float t = i / (float)steps;
            points[i] = a.Lerp(b, t).Lerp(b.Lerp(c, t), t);
        }

        return points;
    }
}
