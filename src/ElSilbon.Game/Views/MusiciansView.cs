using ElSilbon.Core;
using ElSilbon.Game.Painting;
using Godot;

namespace ElSilbon.Game.Views;

/// <summary>The three musicians on the road, with their lantern.</summary>
public partial class MusiciansView : Node3D
{
    private const float Height = 2.65f;
    private MeshInstance3D _card = null!;

    public override void _Ready()
    {
        Vector2I size = GatheringPainter.WalkersSize;
        _card = new MeshInstance3D
        {
            Mesh = new QuadMesh { Size = new Vector2(Height * size.X / size.Y, Height), CenterOffset = new Vector3(0, Height / 2, 0) },
            MaterialOverride = Space.Material("figure", ("picture", Space.Picture("musicians"))),
            CustomAabb = new Aabb(new Vector3(-3, 0, -3), new Vector3(6, 4, 6)),
        };
        AddChild(_card);
        Visible = false;
    }

    public void Show(Vec2? where)
    {
        Visible = where is not null;
        if (where is { } p)
            _card.Position = Space.ToGodot(p, 0);
    }
}
