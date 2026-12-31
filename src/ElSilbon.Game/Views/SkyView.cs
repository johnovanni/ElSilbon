using ElSilbon.Core;
using ElSilbon.Game.Painting;
using Godot;

namespace ElSilbon.Game.Views;

/// <summary>A painted band all the way round the player, with the moon on it.</summary>
public partial class SkyView : Node3D
{
    private const float Radius = 700;
    private const float Top = 560;
    private const int Repeats = 3;

    /// <summary>The moon's bearing on the map: a little east of north, where home is.</summary>
    public const double MoonHeading = 0.35;

    private ShaderMaterial _paint = null!;
    private (double, int)? _struck;
    private readonly MeshInstance3D _bolt = new()
    {
        Visible = false,
        SortingOffset = -100, // After the sky, which stands around the player and is sorted as if it were near.
        MaterialOverride = new StandardMaterial3D
        {
            ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded, VertexColorUseAsAlbedo = true, Transparency = BaseMaterial3D.TransparencyEnum.Alpha,
            BlendMode = BaseMaterial3D.BlendModeEnum.Add, CullMode = BaseMaterial3D.CullModeEnum.Disabled, DisableFog = true,
        },
    };

    public override void _Ready()
    {
        Vector3 moon = Space.ToGodot(Vec2.FromHeading(MoonHeading) * (Radius * 0.95), 240);
        float bottom = -Top * (1 - SkyPainter.Horizon) / SkyPainter.Horizon;
        var tool = new SurfaceTool();
        tool.Begin(Mesh.PrimitiveType.TriangleStrip);
        for (int i = 0; i <= 96; i++)
        {
            float a = Mathf.Tau * i / 96;
            foreach (float y in new[] { Top, bottom })
            {
                tool.SetUV(new Vector2(i / 96f * Repeats, y > 0 ? 0 : 1));
                tool.AddVertex(new Vector3(Radius * Mathf.Sin(a), y, -Radius * Mathf.Cos(a)));
            }
        }

        AddChild(new MeshInstance3D { Mesh = tool.Commit(), MaterialOverride = _paint = Space.Material("sky", ("picture", Space.Picture("sky")), ("moon_direction", moon)), SortingOffset = -1000 });
        AddChild(_bolt);
        var disc = new MeshInstance3D
        {
            Mesh = new QuadMesh { Size = Vector2.One * 74 },
            Position = moon,
            MaterialOverride = new StandardMaterial3D
            {
                AlbedoTexture = Space.Picture("moon"),
                AlbedoColor = new Color(1.15f, 1.15f, 1.1f),
                ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded,
                Transparency = BaseMaterial3D.TransparencyEnum.Alpha,
                BillboardMode = BaseMaterial3D.BillboardModeEnum.Enabled,
                DisableFog = true,
            },
        };
        AddChild(disc);
    }

    /// <summary>A bolt stands in the sky.</summary>
    public bool HasBolt => _bolt.Visible;

    /// <summary>Shows a bolt that strikes far off, or none.</summary>
    public void Strike((double Heading, int Shape, double Light)? bolt)
    {
        _bolt.Visible = bolt is not null;
        if (bolt is not { } now)
            return;
        if (_struck != (now.Heading, now.Shape))
        {
            _struck = (now.Heading, now.Shape);
            _bolt.Mesh = BoltMesh(now.Shape);
            _bolt.Rotation = new Vector3(0, -(float)now.Heading, 0);
            _paint.SetShaderParameter("bolt_direction", Space.ToGodot(Vec2.FromHeading(now.Heading), 0));
        }

        ((StandardMaterial3D)_bolt.MaterialOverride).AlbedoColor = new Color(1, 1, 1, (float)now.Light);
    }

    /// <summary>A trunk that finds its way down in short steps, and a few arms that fork from it and die out. Straight ahead, to the north.</summary>
    private static ArrayMesh BoltMesh(int shape)
    {
        var random = new SeededRandom((ulong)shape).Fork("bolt");
        var tool = new SurfaceTool();
        tool.Begin(Mesh.PrimitiveType.Triangles);
        Grow(new Vector2((float)random.Range(-30, 30), Top * 0.62f), new Vector2((float)random.Range(-70, 70), -12), 26, 5.5f, 3);
        return tool.Commit();

        void Grow(Vector2 from, Vector2 to, int steps, float width, int arms)
        {
            Vector2 at = from;
            for (int i = 1; i <= steps; i++)
            {
                float t = i / (float)steps, wild = (to - from).Length() * 0.034f;
                Vector2 next = from.Lerp(to, t) + (i == steps ? Vector2.Zero : new Vector2((float)random.Range(-wild, wild), (float)random.Range(-wild, wild) * 0.3f));
                float thin = arms > 0 ? 1 : 1 - 0.8f * t;
                Stroke(at, next, width * 7 * thin, new Color(0.5f, 0.62f, 1, 0.10f * thin));
                Stroke(at, next, width * thin, new Color(0.95f, 0.97f, 1, 0.95f * thin));
                if (arms > 0 && i > 4 && i < steps - 5 && random.NextDouble() < 0.42)
                {
                    float side = random.NextDouble() < 0.5 ? -1 : 1, reach = (float)random.Range(40, 140);
                    Grow(next, next + new Vector2(side * reach, -reach * (float)random.Range(0.5, 1.1)), 9, width * 0.45f, 0);
                }

                at = next;
            }
        }

        // The glow is brightest in the middle and gone at its edges.
        void Stroke(Vector2 a, Vector2 b, float width, Color color)
        {
            Vector2 aside = (b - a).Normalized().Orthogonal() * width / 2;
            Color none = new(color, 0);
            foreach (int side in new[] { -1, 1 })
                foreach ((Vector2 p, Color c) in new[] { (a, color), (b, color), (b + aside * side, none), (a, color), (b + aside * side, none), (a + aside * side, none) })
                {
                    tool.SetColor(c);
                    tool.AddVertex(new Vector3(p.X, p.Y, -Radius * 0.97f));
                }
        }
    }

    public void Follow(Vec2 player) => Position = Space.ToGodot(player, 0);
}
