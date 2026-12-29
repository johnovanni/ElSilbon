using ElSilbon.Core;
using ElSilbon.Game.Painting;
using Godot;

namespace ElSilbon.Game.Views;

/// <summary>Villages with their torches, Juan's house, and the signs where the trail leaves the road.</summary>
public partial class PlacesView : Node3D
{
    private static readonly Color Wood = new("#3b2c2c");

    public required World World { get; init; }

    public override void _Ready()
    {
        foreach (Stretch stretch in World.Stretches)
            AddForkSign(stretch);
        foreach (Creek creek in World.Creeks)
            AddCrossings(creek);
        for (int i = 0; i < World.Places.Count; i++)
            AddPlace(i);
        var paints = new Dictionary<string, ShaderMaterial>();
        foreach (House house in World.Houses)
            AddChild(new HouseView(house, paints));
    }

    private void AddPlace(int index)
    {
        Place place = World.Places[index];
        double[] ways = House.WaysOut(World.Stretches, index);
        foreach (double way in ways)
            foreach (double far in new[] { 10.0, 27.0 })
                foreach (int side in new[] { -1, 1 })
                    AddTorch(place.Position + Vec2.FromHeading(way) * far + Vec2.FromHeading(way + side * Math.PI / 2) * 5.5);
        if (index > 0)
            AddBoard(place.Position + Vec2.FromHeading(ways[0]) * 33 + Vec2.FromHeading(ways[0] - Math.PI / 2) * 7.5, ways[0], 3f,
                [place.IsHome ? "CASA" : place.Name.ToUpperInvariant()]);
    }

    /// <summary>A trunk across the caño on the trail, and flat stones through it on the road.</summary>
    private void AddCrossings(Creek creek)
    {
        var log = Box(new Vector3(0.75f, 0.5f, (float)creek.LogHalfLength * 2), Space.ToGodot(creek.Log, 0.22), new Color("#4a3628"));
        log.Rotation = new Vector3(0, -(float)creek.LogHeading, 0);
        AddChild(log);
        (_, double along) = creek.Water.Nearest(creek.Ford);
        Vec2 across = Vec2.FromHeading(creek.Water.HeadingAt(along) + Math.PI / 2);
        var random = new SeededRandom(17);
        for (double s = -creek.HalfWidth - 0.6; s <= creek.HalfWidth + 0.6; s += 0.95)
            foreach (double aside in new[] { -1.1, 0.0, 1.1 })
            {
                Vec2 at = creek.Ford + across * s + Vec2.FromHeading(creek.Water.HeadingAt(along)) * (aside + random.Range(-0.2, 0.2));
                AddChild(Box(new Vector3(0.7f, 0.16f, 0.6f), Space.ToGodot(at, 0.08), new Color("#8f8a86").Darkened((float)random.Range(0, 0.3))));
            }
    }

    private void AddForkSign(Stretch stretch)
    {
        double at = stretch.Fork + 4, heading = stretch.Main.HeadingAt(stretch.Fork - 1);
        bool mainGoesRight = Vec2.WrapAngle(stretch.Main.HeadingAt(stretch.Fork + 60) - heading) > 0;
        string main = FormattableString.Invariant($"CAMINO REAL {(stretch.Main.Length - at) / 1000:0.0} km");
        string trail = FormattableString.Invariant($"TROCHA OSCURA {(stretch.Trail.Length - at) / 1000:0.0} km");
        // It stands between the two ways, facing the traveler.
        Vec2 place = stretch.Main.PointAt(stretch.Fork) + Vec2.FromHeading(heading) * 28
            + Vec2.FromHeading(heading + (mainGoesRight ? 1 : -1) * Math.PI / 2) * 2;
        AddBoard(place, heading + Math.PI, 3.2f, mainGoesRight ? [$"{main} →", $"← {trail}"] : [$"← {main}", $"{trail} →"]);
    }

    /// <param name="facing">The heading from the board toward the reader.</param>
    private void AddBoard(Vec2 place, double facing, float height, string[] lines)
    {
        var board = new Node3D { Position = Space.ToGodot(place, 0), Rotation = new Vector3(0, Mathf.Pi - (float)facing, 0) };
        AddChild(board);
        float wide = lines.Max(l => l.Length) * 0.3f + 0.6f;
        board.AddChild(Box(new Vector3(0.14f, height, 0.14f), new Vector3(0, height / 2, -0.1f), Wood));
        for (int i = 0; i < lines.Length; i++)
        {
            float y = height - 0.1f - i * 0.86f;
            board.AddChild(Box(new Vector3(wide, 0.76f, 0.06f), new Vector3(0, y, 0), new Color("#5a4234")));
            board.AddChild(new Label3D
            {
                Text = lines[i],
                FontSize = 72,
                PixelSize = 0.007f,
                OutlineSize = 14,
                Modulate = new Color("#fff0c8"),
                OutlineModulate = new Color("#1c1210"),
                Position = new Vector3(0, y, 0.05f),
            });
        }
    }

    private void AddTorch(Vec2 place)
    {
        AddChild(Box(new Vector3(0.09f, 2.1f, 0.09f), Space.ToGodot(place, 1.05), Wood));
        AddChild(new MeshInstance3D
        {
            Mesh = new QuadMesh { Size = Vector2.One },
            Position = Space.ToGodot(place, 2.25),
            MaterialOverride = Space.Material("lamp", ("flame", 1f)),
            CustomAabb = new Aabb(new Vector3(-4, -4, -4), new Vector3(8, 8, 8)),
        });
    }

    private static MeshInstance3D Box(Vector3 size, Vector3 position, Color color) => new()
    {
        Mesh = new BoxMesh { Size = size },
        Position = position,
        MaterialOverride = new StandardMaterial3D
        {
            AlbedoColor = color,
            ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded,
            DisableFog = true,
        },
    };
}
