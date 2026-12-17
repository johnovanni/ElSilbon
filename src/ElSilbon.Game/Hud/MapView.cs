using ElSilbon.Core;
using Godot;

namespace ElSilbon.Game.Hud;

/// <summary>Roads, trails, the river, villages and home, with the way the player has come. Not El Silbón.</summary>
public partial class MapView : Control
{
    private const float Margin = 60;
    private static readonly Font Letters = new SystemFont { FontNames = ["Segoe UI", "Arial"], FontWeight = 700 };
    private Vec2 _low, _high;

    private World? _world;
    private Vec2 _player;
    private double? _heading;
    private IReadOnlyList<Vec2> _route = [];

    /// <summary>How much the map hides what is behind it, from 0 to 1.</summary>
    public float Ground { get; init; } = 1;

    /// <param name="heading">Null when the journey is over.</param>
    public void Follow(World world, Vec2 player, double? heading, IReadOnlyList<Vec2> route)
    {
        (_world, _player, _heading, _route) = (world, player, heading, route);
        QueueRedraw();
    }

    public override void _Draw()
    {
        if (_world is null)
            return;
        // The way home runs across the screen, whichever way it goes in the jungle.
        _across = _world.Places[0].Position.HeadingTo(_world.Places[^1].Position);
        Vec2[] all = [.. _world.Stretches.SelectMany(s => s.Main.Points.Concat(s.Trail.Points)).Select(Along)];
        if (_world.River is { } beside)
            all = [.. all, .. Enumerable.Range(0, 100).Select(i => Along(beside.PointAt(_world.LandingAt(0) + (_world.LandingAt(_world.Places.Count - 1) - _world.LandingAt(0)) * i / 99)))];
        _low = new Vec2(all.Min(p => p.X), all.Min(p => p.Y));
        _high = new Vec2(all.Max(p => p.X), all.Max(p => p.Y));
        DrawRect(new Rect2(Vector2.Zero, Size), new Color(new Color("#0b1c2c"), Ground));
        DrawRect(new Rect2(Vector2.Zero, Size), new Color(Style.Edge, 0.6f), false, 3);
        if (_world.River is { } river)
        {
            double from = _world.LandingAt(0) - 60, to = _world.LandingAt(_world.Places.Count - 1) + 60;
            DrawPolyline([.. Enumerable.Range(0, 400).Select(i => Place(river.PointAt(from + (to - from) * i / 399)))], new Color("#2f6fb5"), 8, true);
        }

        foreach (Creek creek in _world.Creeks)
            DrawPolyline([.. creek.Water.Points.Select(Place)], new Color("#2f6fb5"), 4, true);

        foreach (Stretch stretch in _world.Stretches)
        {
            DrawPolyline([.. stretch.Trail.Points.Select(Place)], new Color("#5f86a8"), 4, true);
            DrawPolyline([.. stretch.Main.Points.Select(Place)], new Color("#c3c6dc"), 9, true);
        }

        foreach (Vec2 step in _route)
            DrawCircle(Place(step), 3.5f, new Color("#e4572e"));
        for (int i = 0; i < _world.Places.Count; i++)
            DrawPlace(_world.Places[i], i % 2 == 0);
        if (_heading is not { } heading)
            return;

        // The arrow is turned with the map.
        DrawSetTransform(Place(_player), (float)(heading - _across) + Mathf.Pi / 2);
        DrawColoredPolygon([new(0, -24), new(15, 16), new(0, 8), new(-15, 16)], new Color("#a7e08a"));
        DrawSetTransform(Vector2.Zero);
    }

    private double _across;

    /// <summary>How far toward home a place is, as Y, and how far to the right of that line, as X.</summary>
    private Vec2 Along(Vec2 p) => new(p.Dot(Vec2.FromHeading(_across + Math.PI / 2)), p.Dot(Vec2.FromHeading(_across)));

    private Vector2 Place(Vec2 p)
    {
        p = Along(p);
        double wide = _high.Y - _low.Y, tall = _high.X - _low.X;
        double scale = Math.Min((Size.X - 2 * Margin) / wide, (Size.Y - 2 * Margin) / tall);
        var middle = new Vector2((float)((_low.Y + _high.Y) / 2), (float)((_low.X + _high.X) / 2));
        return Size / 2 + new Vector2((float)((p.Y - middle.X) * scale), (float)((p.X - middle.Y) * scale));
    }

    /// <param name="above">Names stand above and below in turn, so that they have room.</param>
    private void DrawPlace(Place place, bool above)
    {
        Vector2 at = Place(place.Position);
        DrawCircle(at, 15, place.IsHome ? new Color("#f2b63c") : new Color("#ffe9a8"));
        DrawCircle(at, 8, new Color("#7a3b2e"));
        string name = place.IsHome ? "HOME" : place.Name;
        float width = Letters.GetStringSize(name, HorizontalAlignment.Left, -1, 28).X;
        var where = new Vector2(Math.Clamp(at.X - width / 2, 8, Size.X - width - 8), (above && at.Y > 70) || at.Y > Size.Y - 60 ? at.Y - 26 : at.Y + 48);
        DrawStringOutline(Letters, where, name, HorizontalAlignment.Left, -1, 28, 10, new Color("#0b1c2c"));
        DrawString(Letters, where, name, HorizontalAlignment.Left, -1, 28, Style.White);
    }
}
