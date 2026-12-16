using ElSilbon.Core;
using ElSilbon.Game.Painting;
using Godot;

namespace ElSilbon.Game.Views;

/// <summary>Horses and motorcycles that stand or run, and the bus when Juan isn't in it.</summary>
public partial class RidesView : Node3D
{
    private readonly Dictionary<string, Texture2D> _pictures = [];
    private static readonly QuadMesh HorseMesh = Upright(RidePainter.HorseHeight, RidePainter.HorseSize), MotorcycleMesh = Upright(RidePainter.MotorcycleHeight, RidePainter.MotorcycleSize);
    private readonly List<(MeshInstance3D Board, ShaderMaterial Paint)> _cards = [];
    private readonly List<BusView> _buses = [];
    private double _ran;

    public override void _Ready()
    {
        // Everything is fetched before the night begins.
        for (int view = 0; view < SolidPainter.Views; view++)
            foreach (string name in new[] { $"horse-stand-{view}", $"horse-run-{view}", $"motorcycle-{view}" })
                _pictures[name] = Space.Picture(name);
    }

    public void Show(IReadOnlyList<RideShown> rides, Vec2 player, double viewDistance, double dt)
    {
        int cards = 0, buses = 0;
        _ran += 12 * dt;
        foreach (RideShown ride in rides.Where(r => r.IsThere && r.Position.DistanceTo(player) < viewDistance + 20))
        {
            if (ride.Kind == RideKind.Bus)
            {
                if (_buses.Count <= buses)
                {
                    _buses.Add(new BusView());
                    AddChild(_buses[^1]);
                }

                _buses[buses].Visible = true;
                _buses[buses++].Put(ride.Position, ride.Heading);
                continue;
            }

            if (_cards.Count <= cards)
                _cards.Add(Make());
            (MeshInstance3D board, ShaderMaterial paint) = _cards[cards++];
            bool isHorse = ride.Kind == RideKind.Horse;
            string name = !isHorse ? "motorcycle" : ride.Speed > 0.5 ? "horse-run" : "horse-stand";
            (string picture, bool mirrored) = SolidPainter.Seen(name, Vec2.WrapAngle(ride.Heading - player.HeadingTo(ride.Position)));
            paint.SetShaderParameter("picture", _pictures[picture]);
            paint.SetShaderParameter("mirror", mirrored ? -1f : 1f);
            board.Mesh = isHorse ? HorseMesh : MotorcycleMesh;
            board.Position = Space.ToGodot(ride.Position, ride.Speed > 0.5 ? 0.12 * Math.Abs(Math.Sin(_ran)) : 0);
            board.Visible = true;
        }

        for (; cards < _cards.Count; cards++)
            _cards[cards].Board.Visible = false;
        for (; buses < _buses.Count; buses++)
            _buses[buses].Visible = false;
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

/// <summary>A solid bus with painted sides.</summary>
public partial class BusView : Node3D
{
    private const float Wide = 2.5f, High = 2.9f, Long = 8.7f;

    public override void _Ready()
    {
        float w = Wide / 2, l = Long / 2;
        // Its front looks to Godot's minus Z.
        Vector3 a = new(-w, 0, -l), b = new(w, 0, -l), c = new(w, 0, l), d = new(-w, 0, l), up = new(0, High, 0);
        AddChild(HouseView.Side("bus-front", 1, [b, a, a + up, b + up]));
        AddChild(HouseView.Side("bus-back", 0.8f, [d, c, c + up, d + up]));
        AddChild(HouseView.Side("bus-side", 0.95f, [c, b, b + up, c + up]));
        AddChild(HouseView.Side("bus-side", 0.75f, [d, a, a + up, d + up]));
        AddChild(HouseView.Side("house-roof", 0.5f, [d + up, c + up, b + up, a + up]));
    }

    public void Put(Vec2 place, double heading) => (Position, Rotation) = (Space.ToGodot(place, 0), new Vector3(0, -(float)heading, 0));
}
