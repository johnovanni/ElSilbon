using ElSilbon.Core;
using ElSilbon.Game.Painting;
using Godot;

namespace ElSilbon.Game.Views;

/// <summary>Horses and mules that stand or run, and the boats on the river, with or without Juan.</summary>
public partial class RidesView : Node3D
{
    // So near to its landing a boat is the one that lies there.
    private const double SameBoat = 16;
    private readonly Dictionary<string, Texture2D> _pictures = [];
    private static readonly QuadMesh HorseMesh = Upright(RidePainter.HorseHeight, RidePainter.HorseSize), MuleMesh = Upright(RidePainter.MuleHeight, RidePainter.HorseSize);
    private readonly List<(MeshInstance3D Board, ShaderMaterial Paint)> _cards = [];
    private readonly List<BoatView> _boats = [];
    private readonly RideShown[] _moored;
    private double _ran;

    public RidesView(World world) => _moored = world.River is not { } river ? []
        : [.. world.Places.Where(p => !p.IsHome).Select((p, i) =>
        {
            double at = world.LandingAt(i);
            Vec2 bank = world.OnLand(river.PointAt(at), 0) - river.PointAt(at);
            return new RideShown(RideKind.Boat, river.PointAt(at) + bank * 0.78, river.HeadingAt(at));
        })];

    public override void _Ready()
    {
        // Everything is fetched before the night begins.
        for (int view = 0; view < SolidPainter.Views; view++)
            foreach (string name in new[] { $"horse-stand-{view}", $"horse-run-{view}", $"mule-stand-{view}", $"mule-run-{view}" })
                _pictures[name] = Space.Picture(name);
    }

    /// <param name="juans">The boat that Juan sits in, or null.</param>
    public void Show(IReadOnlyList<RideShown> rides, RideShown? juans, Vec2 player, double viewDistance, double dt)
    {
        int cards = 0, boats = 0;
        _ran += 12 * dt;
        RideShown[] afloat = [.. rides.Where(r => r is { Kind: RideKind.Boat, IsThere: true })];
        if (juans is not null)
            afloat = [.. afloat, juans];
        foreach (RideShown boat in afloat.Concat(_moored.Where(m => !afloat.Any(b => b.Position.DistanceTo(m.Position) < SameBoat))).Where(IsSeen))
        {
            if (_boats.Count <= boats)
            {
                _boats.Add(new BoatView());
                AddChild(_boats[^1]);
            }

            _boats[boats].Visible = true;
            _boats[boats++].Put(boat.Position, boat.Heading, player, afloat.Contains(boat), _ran);
        }

        foreach (RideShown ride in rides.Where(r => r.Kind != RideKind.Boat && r.IsThere && IsSeen(r)))
        {
            if (_cards.Count <= cards)
                _cards.Add(Make());
            (MeshInstance3D board, ShaderMaterial paint) = _cards[cards++];
            string name = $"{(ride.Kind == RideKind.Horse ? "horse" : "mule")}-{(ride.Speed > 0.5 ? "run" : "stand")}";
            (string picture, bool mirrored) = SolidPainter.Seen(name, Vec2.WrapAngle(ride.Heading - player.HeadingTo(ride.Position)));
            paint.SetShaderParameter("picture", _pictures[picture]);
            paint.SetShaderParameter("mirror", mirrored ? -1f : 1f);
            board.Mesh = ride.Kind == RideKind.Horse ? HorseMesh : MuleMesh;
            board.Position = Space.ToGodot(ride.Position, ride.Speed > 0.5 ? 0.12 * Math.Abs(Math.Sin(_ran)) : 0);
            board.Visible = true;
        }

        for (; cards < _cards.Count; cards++)
            _cards[cards].Board.Visible = false;
        for (; boats < _boats.Count; boats++)
            _boats[boats].Visible = false;

        bool IsSeen(RideShown ride) => ride.Position.DistanceTo(player) < viewDistance + 20;
    }

    private static QuadMesh Upright(float high, Vector2I size) => new() { Size = new Vector2(high * size.X / size.Y, high), CenterOffset = new Vector3(0, high / 2, 0) };

    private (MeshInstance3D, ShaderMaterial) Make()
    {
        ShaderMaterial paint = Space.Material("figure");
        var board = new MeshInstance3D { MaterialOverride = paint, CustomAabb = new Aabb(new Vector3(-3, 0, -3), new Vector3(6, 4, 6)) };
        board.AddChild(new MeshInstance3D
        {
            Mesh = new PlaneMesh { Size = new Vector2(2.4f, 1.6f) },
            Position = new Vector3(0, 0.05f, 0),
            MaterialOverride = Space.Material("shadow"),
        });
        AddChild(board);
        return (board, paint);
    }
}

/// <summary>A bongo: a long solid boat made of one trunk, and the man who pushes it.</summary>
public partial class BoatView : Node3D
{
    /// <summary>How far before the middle the boatman stands, in meters.</summary>
    private const float ManAhead = 3.5f, ManAside = -0.28f, HalfLong = 4.9f, HalfWide = 0.74f, FloorHeight = 0.16f;
    private const int Parts = 14;
    private static readonly QuadMesh ManMesh = new()
    {
        Size = new Vector2(RidePainter.BoatmanHeight * RidePainter.BoatmanSize.X / RidePainter.BoatmanSize.Y, RidePainter.BoatmanHeight),
        CenterOffset = new Vector3(0, RidePainter.BoatmanHeight / 2 - 0.14f, 0),
    };

    private static Mesh? s_hull;
    private readonly Node3D _hull = new();
    private readonly ShaderMaterial _paint = Space.Material("figure");
    private MeshInstance3D _man = null!;
    private readonly Texture2D[] _pictures = new Texture2D[SolidPainter.Views];

    public override void _Ready()
    {
        for (int view = 0; view < _pictures.Length; view++)
            _pictures[view] = Space.Picture($"boatman-{view}");
        AddChild(_hull);
        _hull.AddChild(new MeshInstance3D { Mesh = s_hull ??= Hull(), MaterialOverride = Space.Material("house", ("picture", Space.Picture("boat-wood"))) });
        _man = new MeshInstance3D { Mesh = ManMesh, MaterialOverride = _paint, CustomAabb = new Aabb(new Vector3(-2, -1, -2), new Vector3(4, 5, 4)) };
        AddChild(_man);
    }

    /// <param name="isManned">Boats that lie at a landing are empty.</param>
    public void Put(Vec2 place, double heading, Vec2 player, bool isManned, double time)
    {
        double rocks = 0.02 * Math.Sin(time * 0.09);
        (_hull.Position, _hull.Rotation) = (Space.ToGodot(place, rocks), new Vector3(0, -(float)heading, (float)(0.5 * rocks)));
        _man.Visible = isManned;
        if (!isManned)
            return;
        Vec2 stands = place + Vec2.FromHeading(heading) * ManAhead + Vec2.FromHeading(heading + Math.PI / 2) * ManAside;
        _man.Position = Space.ToGodot(stands, FloorHeight + 0.1 + rocks);
        (string picture, bool mirrored) = SolidPainter.Seen("boatman", Vec2.WrapAngle(heading - player.HeadingTo(stands)));
        _paint.SetShaderParameter("picture", _pictures[int.Parse(picture.AsSpan(picture.Length - 1), System.Globalization.CultureInfo.InvariantCulture)]);
        _paint.SetShaderParameter("mirror", mirrored ? -1f : 1f);
    }

    /// <summary>Its bow looks to Godot's minus Z. The sides curve in toward both ends, and the ends rise.</summary>
    private static ArrayMesh Hull()
    {
        var surface = new SurfaceTool();
        surface.Begin(Mesh.PrimitiveType.Triangles);
        void Point(Vector3 at, float light, float u, float v)
        {
            surface.SetColor(new Color(light, light, light));
            surface.SetUV(new Vector2(u, v));
            surface.AddVertex(at);
        }

        void Four(Vector3 a, Vector3 b, Vector3 c, Vector3 d, float light, float u, float next, float top, float foot)
        {
            foreach ((Vector3 at, float x, float y) in new[] { (a, u, foot), (b, next, foot), (c, next, top), (a, u, foot), (c, next, top), (d, u, top) })
                Point(at, light, x, y);
        }

        // At t from -1, the stern, to 1, the bow: the edge, the water line outside and the floor inside.
        static float Wide(float t) => HalfWide * Mathf.Sqrt(Mathf.Max(0, 1 - Mathf.Pow(Mathf.Abs(t), 2.8f)));
        static float High(float t) => 0.5f + 0.36f * Mathf.Pow(Mathf.Abs(t), 4);
        for (int i = 0; i < Parts; i++)
        {
            float t = -1 + 2f * i / Parts, next = -1 + 2f * (i + 1) / Parts, u = i / (float)Parts, un = (i + 1) / (float)Parts;
            foreach (int side in new[] { -1, 1 })
            {
                Vector3 Edge(float s) => new(side * Wide(s), High(s), -s * HalfLong);
                Vector3 Water(float s) => new(side * Wide(s) * 0.82f, -0.1f, -s * HalfLong * 0.95f);
                Vector3 Inner(float s) => new(side * Wide(s) * 0.88f, High(s), -s * HalfLong * 0.985f);
                Vector3 Floor(float s) => new(side * Wide(s) * 0.66f, FloorHeight, -s * HalfLong * 0.93f);
                float light = side > 0 ? 0.8f : 0.6f;
                Four(Water(t), Water(next), Edge(next), Edge(t), light, u, un, 0.08f, 1);
                Four(Inner(t), Inner(next), Edge(next), Edge(t), 1, u, un, 0, 0.06f);
                Four(Floor(t), Floor(next), Inner(next), Inner(t), side > 0 ? 0.34f : 0.46f, u, un, 0.1f, 0.6f);
                Four(new Vector3(0, FloorHeight, -t * HalfLong * 0.93f), new Vector3(0, FloorHeight, -next * HalfLong * 0.93f), Floor(next), Floor(t), 0.36f, u, un, 0.5f, 0.95f);
            }
        }

        // Two boards to sit on.
        foreach (float z in new[] { -1.15f, 1.9f })
            Four(new Vector3(-0.6f, 0.4f, z + 0.17f), new Vector3(0.6f, 0.4f, z + 0.17f), new Vector3(0.6f, 0.4f, z - 0.17f), new Vector3(-0.6f, 0.4f, z - 0.17f), 0.8f, 0, 0.3f, 0.2f, 0.6f);
        return surface.Commit();
    }
}
