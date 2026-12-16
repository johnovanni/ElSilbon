using ElSilbon.Core;
using ElSilbon.Game.Painting;
using Godot;

namespace ElSilbon.Game.Views;

/// <summary>A solid house: four painted walls under a palm roof that slopes to all sides.</summary>
public partial class HouseView : Node3D
{
    // Each side has its own light, as if from the moon. That is what makes it look solid.
    private const float FrontLight = 1, RightLight = 0.82f, LeftLight = 0.66f, BackLight = 0.56f;
    // Beyond the mist there is nothing to draw.
    private const float SeenFrom = 330;
    private readonly Dictionary<string, ShaderMaterial> _paints;

    /// <param name="paints">Those already made. All houses share them.</param>
    public HouseView(House house, Dictionary<string, ShaderMaterial> paints)
    {
        _paints = paints;
        Position = Space.ToGodot(house.Door, 0);
        Rotation = new Vector3(0, Mathf.Pi - (float)house.Facing, 0);
        // The painted pictures' own measure.
        float unit = (float)house.Height / 768;
        float half = (float)house.HalfWidth, deep = (float)house.Depth, wall = HousePainter.WallHeight * unit;
        Vector3 a = new(-half, 0, 0), b = new(half, 0, 0), c = new(half, 0, -deep), d = new(-half, 0, -deep), up = new(0, wall, 0);
        Add($"house-{house.Look}-front", FrontLight, [a, b, b + up, a + up]);
        Add($"house-{house.Look}-side", RightLight, [b, c, c + up, b + up]);
        Add($"house-{house.Look}-side", LeftLight, [d, a, a + up, d + up]);
        Add($"house-{house.Look}-back", BackLight, [c, d, d + up, c + up]);

        float eave = 392 * unit, ridge = 694 * unit, over = 70 * unit, wide = half + 90 * unit, top = half - 120 * unit, middle = -deep / 2;
        Vector3 e = new(-wide, eave, over), f = new(wide, eave, over), g = new(wide, eave, -deep - over), h = new(-wide, eave, -deep - over);
        Vector3 left = new(-top, ridge, middle), right = new(top, ridge, middle);
        Add("house-roof", FrontLight, [e, f, right, left]);
        Add("house-roof", RightLight, [f, g, right]);
        Add("house-roof", BackLight, [g, h, left, right]);
        Add("house-roof", LeftLight, [h, e, left]);
        // Its dark underside.
        Add("house-roof", 0.2f, [h, g, f, e]);
    }

    private void Add(string picture, float light, Vector3[] corners) => AddChild(Side(picture, light, corners, _paints));

    /// <summary>One flat side of something solid.</summary>
    /// <param name="corners">Seen from outside: along the bottom from left to right, and back along the top.</param>
    /// <param name="paints">Those already made, to be shared.</param>
    public static MeshInstance3D Side(string picture, float light, Vector3[] corners, Dictionary<string, ShaderMaterial>? paints = null)
    {
        Vector3 along = (corners[1] - corners[0]).Normalized();
        float wide = corners[0].DistanceTo(corners[1]), high = corners.Max(p => (p - corners[0]).Slide(along).Length());
        var surface = new SurfaceTool();
        surface.Begin(Mesh.PrimitiveType.Triangles);
        surface.SetColor(new Color(light, light, light));
        for (int i = 2; i < corners.Length; i++)
            foreach (Vector3 p in new[] { corners[0], corners[i - 1], corners[i] })
            {
                Vector3 from = p - corners[0];
                surface.SetUV(new Vector2(from.Dot(along) / wide, 1 - from.Slide(along).Length() / high));
                surface.AddVertex(p);
            }

        ShaderMaterial? paint = null;
        if (paints?.TryGetValue(picture, out paint) != true)
            paint = Space.Material("house", ("picture", Space.Picture(picture)));
        if (paints is not null)
            paints[picture] = paint!;
        return new MeshInstance3D { Mesh = surface.Commit(), MaterialOverride = paint, VisibilityRangeEnd = SeenFrom };
    }
}
