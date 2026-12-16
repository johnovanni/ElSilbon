using Godot;

namespace ElSilbon.Game.Painting;

/// <summary>
/// A simple body in space: forward, to its right and up, in the picture's own units. It is seen from one direction, and what is farther away is painted first.
/// So one body gives a picture from every side.
/// </summary>
/// <param name="edge">The color of the light line around it.</param>
/// <param name="foot">Where in the picture the ground under its middle is.</param>
/// <param name="turn">From 0, seen from behind, to half a circle, seen from before.</param>
public abstract class SolidPainter(Canvas c, Color edge, Vector2 foot, float turn)
{
    /// <summary>From straight behind, through the right side, to straight before. The other side is the same in a mirror.</summary>
    public const int Views = 9;

    private const float Edge = 6;
    private readonly List<(float Depth, Action Light, Action Paint)> _parts = [];

    protected Canvas C => c;

    protected float Sin { get; } = Mathf.Sin(turn);

    protected float Cos { get; } = Mathf.Cos(turn);

    public static float TurnOf(int view) => Mathf.Pi * view / (Views - 1);

    /// <summary>The picture of something that looks this way.</summary>
    /// <param name="name">Of the pictures, without the number of the view.</param>
    /// <param name="turned">How far its nose is turned from straight away from the eye, in radians. To the right is more than 0.</param>
    /// <returns>The name, and whether it must be mirrored.</returns>
    public static (string Name, bool Mirrored) Seen(string name, double turned)
    {
        int view = (int)Math.Round(Math.Abs(turned) / Math.PI * (Views - 1));
        // Straight from behind or before there is no left or right, and a hair's breadth must not turn the picture over.
        return ($"{name}-{view}", turned < 0 && view is > 0 and < Views - 1);
    }

    protected Vector2 On(Vector3 p) => foot + new Vector2(p.X * Sin + p.Y * Cos, -p.Z - Depth(p) * 0.04f);

    /// <summary>How far away a point is. The eye looks down a little, so what is farther stands higher.</summary>
    protected float Depth(Vector3 p) => p.X * Cos - p.Y * Sin;

    protected void Add(float depth, Action light, Action paint) => _parts.Add((depth, light, paint));

    protected void Limb(Color color, float thick, float thin, Vector3 from, Vector3 bend, Vector3 to) =>
        Add((Depth(from) + Depth(bend) + Depth(to)) / 3,
            () => c.Limb(edge, thick + 2 * Edge, thin + 2 * Edge, On(from), On(bend), On(to)),
            () => c.Limb(color, thick, thin, On(from), On(bend), On(to)));

    /// <summary>Dots all over an egg, as far as they can be seen from here.</summary>
    protected void Spots(Color color, Vector3 middle, Vector3 half, float share, float larger = 1) =>
        Add(Depth(middle) - 45, () => { }, () =>
        {
            const int many = 90;
            for (int i = 0; i < many; i++)
            {
                // Evenly over a ball, and then stretched.
                float up = 1 - 2 * (i + 0.5f) / many, round = Mathf.Sqrt(1 - up * up), a = i * 2.4f;
                var way = new Vector3(round * Mathf.Cos(a), round * Mathf.Sin(a), up);
                Vector3 outward = new Vector3(way.X / half.X, way.Y / half.Y, way.Z / half.Z).Normalized();
                if (Depth(outward) < -0.35f && way.Z > -0.75f)
                    c.Dot(On(middle + way * half * 0.9f * share).X, On(middle + way * half * 0.9f * share).Y, (4 + i % 3 * 2.2f) * larger, color);
            }
        });

    /// <summary>The light edge goes behind all of it first, so that the parts grow together.</summary>
    protected void PaintParts()
    {
        foreach ((_, Action light, _) in _parts)
            light();
        foreach ((_, _, Action paint) in _parts.OrderByDescending(p => p.Depth))
            paint();
    }
}
