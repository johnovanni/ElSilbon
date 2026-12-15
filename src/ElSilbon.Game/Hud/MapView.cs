using ElSilbon.Core;
using Godot;

namespace ElSilbon.Game.Hud;

/// <summary>Roads, trails, villages and home, with the way the player has come. Not El Silbón.</summary>
public partial class MapView : Control
{
    private const float Margin = 60;
    private static readonly Font Letters = new SystemFont { FontNames = ["Segoe UI", "Arial"], FontWeight = 700 };
    private Vec2 _low, _high;

    public required World World { get; init; }

    public required Vec2 Player { get; init; }

    /// <summary>Null when the journey is over.</summary>
    public required double? Heading { get; init; }

    public required IReadOnlyList<Vec2> Route { get; init; }

    public override void _Draw()
    {
        IEnumerable<Vec2> all = World.Stretches.SelectMany(s => s.Main.Points.Concat(s.Trail.Points));
        _low = new Vec2(all.Min(p => p.X), all.Min(p => p.Y));
        _high = new Vec2(all.Max(p => p.X), all.Max(p => p.Y));
        DrawRect(new Rect2(Vector2.Zero, Size), new Color("#0b1c2c"));
        DrawRect(new Rect2(Vector2.Zero, Size), new Color(Style.Edge, 0.6f), false, 3);
        foreach (Stretch stretch in World.Stretches)
        {
            DrawPolyline([.. stretch.Trail.Points.Select(Place)], new Color("#5f86a8"), 4, true);
            DrawPolyline([.. stretch.Main.Points.Select(Place)], new Color("#c3c6dc"), 9, true);
        }

        foreach (Vec2 step in Route)
            DrawCircle(Place(step), 3.5f, new Color("#e4572e"));
        foreach (Place place in World.Places)
            DrawPlace(place);
        if (Heading is not { } heading)
            return;

        // The route runs left to right, so the arrow is turned with the map.
        DrawSetTransform(Place(Player), (float)heading + Turned);
        DrawColoredPolygon([new(0, -24), new(15, 16), new(0, 8), new(-15, 16)], new Color("#a7e08a"));
        DrawSetTransform(Vector2.Zero);
    }

    // A journey goes north, and the screen is wide. So north is drawn to the right.
    private const float Turned = Mathf.Pi / 2;

    private Vector2 Place(Vec2 p)
    {
        double wide = _high.Y - _low.Y, tall = _high.X - _low.X;
        double scale = Math.Min((Size.X - 2 * Margin) / wide, (Size.Y - 2 * Margin) / tall);
        var middle = new Vector2((float)((_low.Y + _high.Y) / 2), (float)((_low.X + _high.X) / 2));
        return Size / 2 + new Vector2((float)((p.Y - middle.X) * scale), (float)((p.X - middle.Y) * scale));
    }

    private void DrawPlace(Place place)
    {
        Vector2 at = Place(place.Position);
        DrawCircle(at, 15, place.IsHome ? new Color("#f2b63c") : new Color("#ffe9a8"));
        DrawCircle(at, 8, new Color("#7a3b2e"));
        string name = place.IsHome ? "HOME" : place.Name;
        float width = Letters.GetStringSize(name, HorizontalAlignment.Left, -1, 28).X;
        var where = new Vector2(Math.Clamp(at.X - width / 2, 8, Size.X - width - 8), at.Y > 70 ? at.Y - 26 : at.Y + 48);
        DrawStringOutline(Letters, where, name, HorizontalAlignment.Left, -1, 28, 10, new Color("#0b1c2c"));
        DrawString(Letters, where, name, HorizontalAlignment.Left, -1, 28, Style.White);
    }
}
