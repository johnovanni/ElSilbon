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

        AddChild(new MeshInstance3D
        {
            Mesh = tool.Commit(),
            MaterialOverride = Space.Material("sky", ("picture", Space.Picture("sky")), ("moon_direction", moon)),
            SortingOffset = -1000,
        });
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

    public void Follow(Vec2 player) => Position = Space.ToGodot(player, 0);
}
