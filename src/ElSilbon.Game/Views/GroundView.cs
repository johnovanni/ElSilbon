using ElSilbon.Core;
using Godot;

namespace ElSilbon.Game.Views;

/// <summary>The dark ground, with roads laid on it as ribbons.</summary>
public partial class GroundView : Node3D
{
    private MeshInstance3D _ground = null!;

    public override void _Ready()
    {
        _ground = new MeshInstance3D
        {
            Mesh = new PlaneMesh { Size = new Vector2(1200, 1200) },
            MaterialOverride = Space.Material("ground", ("picture", Space.Picture("ground")), ("tile", 9f)),
        };
        AddChild(_ground);
    }

    public void AddRoad(IReadOnlyList<Vec2> middle, double halfWidth, float brightness, float height, bool wheelRuts = true)
    {
        var tool = new SurfaceTool();
        tool.Begin(Mesh.PrimitiveType.TriangleStrip);
        double along = 0;
        for (int i = 0; i < middle.Count; i++)
        {
            Vec2 forward = (middle[Math.Min(i + 1, middle.Count - 1)] - middle[Math.Max(i - 1, 0)]).Normalized();
            var right = new Vec2(forward.Y, -forward.X);
            if (i > 0)
                along += middle[i].DistanceTo(middle[i - 1]);
            foreach (int side in new[] { -1, 1 })
            {
                tool.SetUV(new Vector2(side < 0 ? 0 : 1, (float)along));
                tool.AddVertex(Space.ToGodot(middle[i] + right * (halfWidth * side), height));
            }
        }

        AddChild(new MeshInstance3D
        {
            Mesh = tool.Commit(),
            MaterialOverride = Space.Material("ground", ("picture", Space.Picture("road")), ("tile", 6f),
                ("ruts", (float)halfWidth * 2), ("brightness", brightness),
                ("rut_light", wheelRuts ? 0.62f : 1f)),
        });
    }

    public void Follow(Vec2 player) => _ground.Position = Space.ToGodot(player, 0);
}
