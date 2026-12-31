using ElSilbon.Core;
using ElSilbon.Game.Painting;
using Godot;

namespace ElSilbon.Game.Views;

/// <summary>El Silbón, seen from afar or from much too near.</summary>
public partial class SilbonView : MeshInstance3D
{
    /// <summary>When Juan is sober.</summary>
    public const float Tall = 3.5f;
    private const double StruckSeconds = 0.7;
    private readonly ShaderMaterial _paint = Space.Material("silbon", ("picture", Space.Picture("silbon")));

    // Sitting, he is not much less tall than a man standing.
    private static readonly QuadMesh SittingMesh = new() { Size = new Vector2(2.3f * 1024 / 800, 2.3f), CenterOffset = new Vector3(0, 1.15f, 0) };
    private Mesh? _standing;
    private bool _isSitting;

    public override void _Ready()
    {
        float height = Tall / SilbonPainter.FilledHeight;
        Mesh = new QuadMesh
        {
            Size = new Vector2(height * SilbonPainter.Size.X / SilbonPainter.Size.Y, height),
            CenterOffset = new Vector3(0, height / 2, 0),
        };
        _standing = Mesh;
        MaterialOverride = _paint;
        CustomAabb = new Aabb(new Vector3(-5, 0, -5), new Vector3(10, 9, 10));
    }

    /// <param name="tall">His height now, in meters.</param>
    /// <param name="isSitting">At a hut's door, counting his bones.</param>
    /// <param name="sinceHit">Seconds since Juan last hit him in the open.</param>
    public void ShowAt(Vec2? place, double tall = Tall, bool isSitting = false, double? sinceHit = null)
    {
        // He starts back at once, and is upright again when the push is over.
        _paint.SetShaderParameter("struck", sinceHit is { } since and >= 0 and < StruckSeconds ? Mathf.Sin(Mathf.Pi * Mathf.Sqrt((float)(since / StruckSeconds))) : 0f);
        _paint.SetShaderParameter("grown", (float)(tall / Tall));
        if (isSitting != _isSitting)
        {
            _isSitting = isSitting;
            _paint.SetShaderParameter("picture", Space.Picture(isSitting ? "silbon-sitting" : "silbon"));
            Mesh = isSitting ? SittingMesh : _standing;
        }

        Visible = place is not null;
        if (place is { } p)
            Position = Space.ToGodot(p, 0);
    }

    /// <summary>Not he, but something with his shape. Only he is truly black.</summary>
    public void ShowShadow(Shadow? shadow)
    {
        ShowAt(shadow?.Position);
        _paint.SetShaderParameter("shadow", 1f);
        _paint.SetShaderParameter("strength", (float)(shadow?.Strength ?? 0));
    }
}
