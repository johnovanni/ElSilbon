using Godot;

namespace ElSilbon.Game.Painting;

public enum DogPose { Sit, Run, Point, Lunge }

/// <summary>Farm dogs of flat color and dots. None is ever painted hurt.</summary>
/// <remarks>
/// Each is a simple body in space, painted from nine directions, so that a dog on the road can be seen to look any way. The leaping one is painted from the side only.
/// </remarks>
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

    /// <summary>From straight behind it, through its right side, to straight before it. The other side is the same in a mirror.</summary>
    public const int Views = 9;

    /// <summary>The picture of a dog that looks this way.</summary>
    /// <param name="turned">How far its nose is turned from straight away from the eye, in radians. To the right is more than 0.</param>
    /// <returns>The name, and whether it must be mirrored.</returns>
    public static (string Name, bool Mirrored) Seen(int look, DogPose pose, double turned)
    {
        if (pose == DogPose.Lunge)
            return (NameOf(look, pose, 0), turned < 0);
        int view = (int)Math.Round(Math.Abs(turned) / Math.PI * (Views - 1));
        // Straight from behind or before there is no left or right, and a hair's breadth must not turn the picture over.
        return (NameOf(look, pose, view), turned < 0 && view is > 0 and < Views - 1);
    }

    public static string NameOf(int look, DogPose pose, int view = 0) =>
        $"dog-{look}-{pose.ToString().ToLowerInvariant()}" + (pose == DogPose.Lunge ? "" : $"-{view}");

    public static int ViewsOf(DogPose pose) => pose == DogPose.Lunge ? 1 : Views;

    public static void Paint(Canvas c, int look, DogPose pose, int view)
    {
        if (pose == DogPose.Lunge)
            Lunge(c, Coats[look]);
        else
            new Body(c, Coats[look], Mathf.Pi * view / (Views - 1)).Paint(pose);
    }

    private static void Lunge(Canvas c, Coat coat)
    {
        c.DrawSetTransformMatrix(new Transform2D(-0.38f, new Vector2(150, 430)) * Transform2D.Identity.Translated(new Vector2(-150, -420)));
        Color far = coat.Body.Darkened(0.35f);
        Tail(c, coat, [new(150, 248), new(80, 220), new(40, 160)]);
        c.Limb(far, 42, 22, new(400, 300), new(480, 350), new(560, 330));
        c.Limb(far, 46, 22, new(200, 300), new(150, 380), new(160, 470));
        Vector2[] body = Canvas.Smooth(new(448, 246), new(330, 214), new(200, 222), new(136, 262), new(158, 318), new(300, 330), new(430, 336), new(466, 290));
        c.Shape(coat.Body, body);
        c.Line(coat.Line, 5, [.. body, body[0]]);
        c.Limb(coat.Body, 44, 24, new(425, 305), new(500, 310), new(575, 260));
        c.Limb(coat.Body, 54, 24, new(172, 290), new(110, 380), new(96, 486));
        Dots(c, coat, new(300, 272), 130, 40);
        c.Limb(coat.Body, 92, 66, new(425, 270), new(452, 220), new(486, 176));
        Head(c, coat, new Vector2(498, 168));
        c.DrawSetTransform(Vector2.Zero);
    }

    /// <summary>
    /// A dog in space: forward, to its right and up, in the picture's own units. It is seen from one direction, and what is farther away is painted first.
    /// </summary>
    /// <param name="turn">From 0, seen from behind, to half a circle, seen from before.</param>
    private sealed class Body(Canvas c, Coat coat, float turn)
    {
        private const float Edge = 6;
        private readonly float _sin = Mathf.Sin(turn), _cos = Mathf.Cos(turn);
        private readonly List<(float Depth, Action Light, Action Paint)> _parts = [];

        private Vector2 On(Vector3 p) => new(320 + p.X * _sin + p.Y * _cos, 485 - p.Z - Depth(p) * 0.04f);

        /// <summary>How far away a point is. The eye looks down a little, so what is farther stands higher.</summary>
        private float Depth(Vector3 p) => p.X * _cos - p.Y * _sin;

        public void Paint(DogPose pose)
        {
            Vector3 neck, head;
            float nod = 0;
            if (pose == DogPose.Sit)
            {
                Limb(coat.Body, 136, 104, new(-64, 0, 80), new(-30, 0, 150), new(16, 0, 216));
                foreach (int side in new[] { -1, 1 })
                {
                    Limb(Shade(side), 78, 60, new(-70, side * 46, 78), new(-30, side * 66, 84), new(6, side * 60, 34));
                    Limb(Shade(side), 34, 26, new(6, side * 60, 24), new(26, side * 60, 14), new(46, side * 60, 14));
                    Limb(Shade(side), 46, 28, new(40, side * 32, 190), new(54, side * 34, 100), new(58, side * 34, 14));
                }

                Tail(new(-118, 0, 40), new(-176, 20, 14), new(-206, 64, 30));
                (neck, head) = (new(30, 0, 228), new(70, 0, 336));
                Spots(new(-30, 0, 144), new(104, 64, 62), 0.95f);
            }
            else
            {
                bool points = pose == DogPose.Point;
                float back = points ? 222 : 232;
                Limb(coat.Body, 112, 124, new(-118, 0, back), new(0, 0, back + 2), new(96, 0, back - 4));
                foreach (int side in new[] { -1, 1 })
                {
                    Limb(Shade(side), 66, 28, new(-122, side * 34, back - 20), points ? new(-160, side * 36, 110) : new(-190, side * 34, 130), points ? new(-140, side * 36, 14) : new(-226 + side * 26, side * 34, 34));
                    // One paw is lifted, as hunting dogs do.
                    Limb(Shade(side), 48, 28, new(100, side * 34, back - 24),
                        points ? side > 0 ? new(176, 34, 168) : new(104, -34, 110) : new(176, side * 30, 140),
                        points ? side > 0 ? new(146, 34, 96) : new(106, -34, 14) : new(206 + side * 26, side * 28, 46));
                }

                if (points)
                    Tail(new(-168, 0, 246), new(-226, 0, 262), new(-286, 0, 292));
                else
                    Tail(new(-166, 0, 256), new(-226, 0, 290), new(-232, 0, 378));
                (neck, head) = (new(105, 0, 250), points ? new(184, 0, 306) : new(176, 0, 336));
                nod = points ? -4 : 0;
                Spots(new(-12, 0, back), new(128, 58, 58), 1);
            }

            Limb(coat.Body, 92, 72, neck, neck.Lerp(head, 0.5f) + new Vector3(6, 0, 4), head);
            Face(head, nod);
            // The light edge goes behind all of it first, so that the parts grow together.
            foreach ((_, Action light, _) in _parts)
                light();
            foreach ((_, _, Action paint) in _parts.OrderByDescending(p => p.Depth))
                paint();
        }

        /// <summary>The legs on the far side are darker.</summary>
        private Color Shade(int side) => side * _sin < -0.3f ? coat.Body.Darkened(0.3f) : coat.Body.Darkened(_sin < 0.3f ? 0.12f : 0);

        private void Add(float depth, Action light, Action paint) => _parts.Add((depth, light, paint));

        private void Limb(Color color, float thick, float thin, Vector3 from, Vector3 bend, Vector3 to) =>
            Add((Depth(from) + Depth(bend) + Depth(to)) / 3,
                () => c.Limb(coat.Line, thick + 2 * Edge, thin + 2 * Edge, On(from), On(bend), On(to)),
                () => c.Limb(color, thick, thin, On(from), On(bend), On(to)));

        private void Tail(Vector3 from, Vector3 bend, Vector3 to) =>
            Add((Depth(from) + Depth(to)) / 2 - 20, () => { }, () =>
            {
                c.Limb(coat.Line, 32, 17, On(from), On(bend), On(to));
                c.Limb(coat.Body, 22, 8, On(from), On(bend), On(to));
            });

        /// <summary>Dots all over an egg, as far as they can be seen from here.</summary>
        private void Spots(Vector3 middle, Vector3 half, float share) =>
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
                        c.Dot(On(middle + way * half * 0.9f * share).X, On(middle + way * half * 0.9f * share).Y, 4 + i % 3 * 2.2f, coat.Dots);
                }
            });

        private void Face(Vector3 at, float nod)
        {
            float near = Depth(at) - 60;
            Vector3 nose = at + new Vector3(96, 0, -16 + nod), root = at + new Vector3(30, 0, -14);
            // Round for the head, with an edge of its own: seen from before, it stands against the chest.
            Add(near, () => { }, () =>
            {
                c.Dot(On(at).X, On(at).Y, 54, coat.Line);
                c.Dot(On(at).X, On(at).Y, 49, coat.Body);
            });
            Add(near + (_cos < 0 ? -20 : 20) + 0.1f * Depth(nose), () => { }, () =>
            {
                c.Limb(coat.Line, 60, 48, On(root), On(root.Lerp(nose, 0.5f)), On(nose));
                c.Limb(coat.Body, 50, 38, On(root), On(root.Lerp(nose, 0.5f)), On(nose));
                // The edge between the muzzle and the head is only wanted from before.
                if (_cos > -0.6f)
                    c.Dot(On(at).X, On(at).Y, 48, coat.Body);
                c.Dot(On(nose).X + 12 * _sin, On(nose).Y - 4, 13, new Color("#120c14"));
            });
            foreach (int side in new[] { -1, 1 })
            {
                Vector3 eye = at + new Vector3(30, side * 25, 14), ear = at + new Vector3(-12, side * 44, 32);
                if (Depth(new Vector3(0.75f, side * 0.66f, 0)) < 0.12f)
                    Add(near - 40, () => { }, () =>
                    {
                        c.Dot(On(eye).X, On(eye).Y, 11, new Color("#fff8e6"));
                        c.Dot(On(eye).X + 3 * _sin, On(eye).Y + 1, 7, coat.Eye);
                    });
                // A hanging ear. The far one is half hidden behind the head.
                Add(near + (side * _sin > 0.3f ? -50 : side * _sin < -0.3f ? 30 : -50), () => { }, () =>
                {
                    Vector3 tip = ear + new Vector3(-22, side * 16, -74);
                    c.Limb(coat.Line, 40, 34, On(ear), On(ear.Lerp(tip, 0.5f) + new Vector3(0, side * 12, 6)), On(tip));
                    c.Limb(coat.Ear, 33, 27, On(ear), On(ear.Lerp(tip, 0.5f) + new Vector3(0, side * 12, 6)), On(tip));
                });
            }
        }
    }

    private static void Head(Canvas c, Coat coat, Vector2 at)
    {
        c.Ellipse(at.X, at.Y, 56, 48, -0.1f, coat.Body);
        c.Ellipse(at.X + 56, at.Y + 46, 44, 13, 0.45f, coat.Body);
        c.Shape(new Color("#b8404a"), at + new Vector2(34, 22), at + new Vector2(96, 18), at + new Vector2(86, 58));
        c.Shape(new Color("#fff6dc"), at + new Vector2(80, 22), at + new Vector2(96, 22), at + new Vector2(90, 40));
        c.Ellipse(at.X + 58, at.Y + 12, 48, 22, -0.12f, coat.Body);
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
