using ElSilbon.Core;
using ElSilbon.Game.Painting;
using Godot;

namespace ElSilbon.Game.Views;

/// <summary>El Silbón, seen from afar or from much too near.</summary>
public partial class SilbonView : MeshInstance3D
{
    public const float Tall = 3.5f;

    public override void _Ready()
    {
        float height = Tall / SilbonPainter.FilledHeight;
        Mesh = new QuadMesh
        {
            Size = new Vector2(height * SilbonPainter.Size.X / SilbonPainter.Size.Y, height),
            CenterOffset = new Vector3(0, height / 2, 0),
        };
        MaterialOverride = Space.Material("silbon", ("picture", Space.Picture("silbon")));
        CustomAabb = new Aabb(new Vector3(-3, 0, -3), new Vector3(6, 5, 6));
    }

    public void ShowAt(Vec2? place)
    {
        Visible = place is not null;
        if (place is { } p)
            Position = Space.ToGodot(p, 0);
    }
}
