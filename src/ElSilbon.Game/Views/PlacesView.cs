using ElSilbon.Core;
using ElSilbon.Game.Painting;
using Godot;

namespace ElSilbon.Game.Views;

/// <summary>Villages with their lamps, Juan's house, and the signs where the trail leaves the road.</summary>
public partial class PlacesView : Node3D
{
    private static readonly Color Wood = new("#3b2c2c");

    public required World World { get; init; }

    public override void _Ready()
    {
        foreach (Stretch stretch in World.Stretches)
            AddForkSign(stretch);
        for (int i = 0; i < World.Places.Count; i++)
            AddPlace(i);
    }

    private void AddPlace(int index)
    {
        Place place = World.Places[index];
        SeededRandom random = new SeededRandom(World.Seed).Fork(place.Name);
        var ways = new List<double>();
        if (index > 0)
            ways.Add(World.Stretches[index - 1].Main.HeadingAt(1e9) + Math.PI);
        if (index < World.Stretches.Count)
            ways.Add(World.Stretches[index].Main.HeadingAt(0));

        if (place.IsHome)
        {
            double onward = ways[0] + Math.PI;
            AddHouse(place.Position + Vec2.FromHeading(onward) * 9, onward + Math.PI, HousePainter.Home, 7.5f);
        }
        else
        {
            for (int i = 0; i < 12; i++)
            {
                double angle = i * Math.PI / 6 + 0.2;
                if (ways.Min(w => Math.Abs(Vec2.WrapAngle(angle - w))) > 0.5)
                    AddHouse(place.Position + Vec2.FromHeading(angle) * random.Range(17, 22), angle + Math.PI, (int)random.Range(0, 3), (float)random.Range(5, 6.2));
            }
        }

        foreach (double way in ways)
            foreach (double far in new[] { 10.0, 27.0 })
                foreach (int side in new[] { -1, 1 })
                    AddLamp(place.Position + Vec2.FromHeading(way) * far + Vec2.FromHeading(way + side * Math.PI / 2) * 5.5);
        if (index > 0)
            AddBoard(place.Position + Vec2.FromHeading(ways[0]) * 33 + Vec2.FromHeading(ways[0] - Math.PI / 2) * 7.5, ways[0], 3f,
                [place.IsHome ? "HOME" : place.Name.ToUpperInvariant()]);
    }

    private void AddForkSign(Stretch stretch)
    {
        double at = stretch.Fork + 4, heading = stretch.Main.HeadingAt(stretch.Fork - 1);
        bool mainGoesRight = Vec2.WrapAngle(stretch.Main.HeadingAt(stretch.Fork + 60) - heading) > 0;
        string main = FormattableString.Invariant($"MAIN ROAD {(stretch.Main.Length - at) / 1000:0.0} km");
        string trail = FormattableString.Invariant($"DARK TRAIL {(stretch.Trail.Length - at) / 1000:0.0} km");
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

    private void AddHouse(Vec2 place, double facing, int which, float height)
    {
        Vector2 size = new Vector2(HousePainter.Size.X / (float)HousePainter.Size.Y, 1) * height;
        AddChild(new MeshInstance3D
        {
            Mesh = new QuadMesh { Size = size, CenterOffset = new Vector3(0, height / 2, 0) },
            Position = Space.ToGodot(place, 0),
            Rotation = new Vector3(0, Mathf.Pi - (float)facing, 0),
            MaterialOverride = Space.Material("flat", ("picture", Space.Picture($"house-{which}"))),
        });
    }

    private void AddLamp(Vec2 place)
    {
        AddChild(Box(new Vector3(0.1f, 2.6f, 0.1f), Space.ToGodot(place, 1.3), Wood));
        AddChild(new MeshInstance3D
        {
            Mesh = new QuadMesh { Size = Vector2.One },
            Position = Space.ToGodot(place, 2.7),
            MaterialOverride = Space.Material("lamp"),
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
