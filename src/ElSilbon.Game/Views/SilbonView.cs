using ElSilbon.Core;
using ElSilbon.Game.Painting;
using Godot;

namespace ElSilbon.Game.Views;

/// <summary>El Silbón, seen from afar or from much too near.</summary>
public partial class SilbonView : MeshInstance3D
{
    /// <summary>When Juan is sober.</summary>
    public const float Tall = 3.5f;
    private readonly ShaderMaterial _paint = Space.Material("silbon", ("picture", Space.Picture("silbon")));

    public override void _Ready()
    {
        float height = Tall / SilbonPainter.FilledHeight;
        Mesh = new QuadMesh
        {
            Size = new Vector2(height * SilbonPainter.Size.X / SilbonPainter.Size.Y, height),
            CenterOffset = new Vector3(0, height / 2, 0),
        };
        MaterialOverride = _paint;
        CustomAabb = new Aabb(new Vector3(-5, 0, -5), new Vector3(10, 9, 10));
    }

    /// <param name="tall">His height now, in meters.</param>
    public void ShowAt(Vec2? place, double tall = Tall)
    {
        _paint.SetShaderParameter("grown", (float)(tall / Tall));
        Visible = place is not null;
        if (place is { } p)
            Position = Space.ToGodot(p, 0);
    }
}
