using ElSilbon.Core;
using ElSilbon.Game.Painting;
using ElSilbon.Game.Views;
using Godot;

namespace ElSilbon.Game.Hud;

/// <summary>A blow before he takes hold: what Juan strikes with goes out to where he is, and comes back.</summary>
public partial class OpenBlowView : Control
{
    /// <summary>For how long his courage is shown after a hit.</summary>
    public const double CourageSeconds = 4;
    private const double BlowSeconds = 0.45;
    private const double WordSeconds = 0.9;
    private readonly Label _hit = Style.Loose("HIT!", 72, Style.Green);
    private BlowShown? _blow;
    private Vector2 _target;

    public override void _Ready()
    {
        MouseFilter = MouseFilterEnum.Ignore;
        SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        AddChild(_hit);
        _hit.Visible = false;
    }

    public void Show(Shown now)
    {
        bool was = _blow is not null;
        _blow = now is { Blow: { Since: < WordSeconds } blow, Silbon: not null } ? blow : null;
        _hit.Visible = _blow is not null;
        if (_blow is not null)
        {
            _hit.Size = _hit.GetMinimumSize();
            (_target, float word) = PlaceOf(now);
            // Beside him, below the messages and above the words at the bottom.
            _hit.Position = new Vector2(Math.Clamp(word, 40, Size.X - _hit.Size.X - 40), Math.Clamp(_target.Y, Size.Y * 0.5f, Size.Y * 0.6f));
        }

        if (was || _blow is not null)
            QueueRedraw();
    }

    /// <summary>His chest on the window, or his face for chili, and where a word beside him begins. If he isn't in view, the edge on his side.</summary>
    private (Vector2 Chest, float Word) PlaceOf(Shown now)
    {
        Vec2 him = now.Silbon!.Value;
        double bearing = Vec2.WrapAngle(now.Player.HeadingTo(him) - now.Heading);
        Vector3 chest = Space.ToGodot(him, now.HisHeight * (now.Blow!.Kind == DefenseKind.Chili ? 0.7 : 0.55));
        if (GetViewport().GetCamera3D() is { } eye && !eye.IsPositionBehind(chest) && eye.UnprojectPosition(chest) is var at && at.X >= 0 && at.X <= Size.X)
        {
            // He bends to the right, where his bag is.
            float meter = (eye.UnprojectPosition(chest + Vector3.Down) - at).Length();
            return (at + new Vector2(0.15f * meter, 0), at.X + 1.7f * meter + 20);
        }

        bool isLeft = bearing < 0;
        return (new Vector2(Size.X * (isLeft ? 0.02f : 0.98f), Size.Y * 0.62f), isLeft ? 170 : Size.X - 170 - _hit.Size.X);
    }

    public override void _Draw()
    {
        if (_blow is not { Since: < BlowSeconds } blow)
            return;
        float t = (float)(blow.Since / BlowSeconds), fade = 1 - t * 0.4f;
        // Out quickly, and back more slowly.
        float reach = t < 0.4f ? Mathf.Sin(t / 0.4f * Mathf.Pi / 2) : 1 - (t - 0.4f) / 0.6f * 0.6f;
        var hand = new Vector2(Size.X * 0.62f, Size.Y + 30);
        Vector2 point = hand.Lerp(_target, reach);
        switch (blow.Kind)
        {
            case DefenseKind.Garrocha:
                // Thick in the hand and thin far away.
                Vector2 aside = (point - hand).Orthogonal().Normalized();
                DrawColoredPolygon([hand - aside * 24, hand + aside * 24, point + aside * 8, point - aside * 8], new Color("#5d402b", fade));
                DrawColoredPolygon([hand - aside * 15, hand + aside * 15, point + aside * 5, point - aside * 5], new Color("#f0cf94", fade));
                break;
            case DefenseKind.Whip:
                DrawPolyline(Canvas.Curve(hand, hand.Lerp(point, 0.5f) + new Vector2(260 * (1 - t), -140), point, 24), new Color("#f0cf94", fade), 11, true);
                break;
            case DefenseKind.Chili:
                for (int i = 0; i < 26; i++)
                    DrawCircle(_target + Vector2.FromAngle(i * 2.4f) * (12 + i * 4) * (0.4f + t), 11 - 5 * t, new Color(i % 3 == 0 ? "#ff9a2e" : "#f03a22", fade));
                return;
        }

        // Where it hits, for as long as it is out there.
        if (t is < 0.25f or > 0.75f)
            return;
        float burst = (t - 0.25f) / 0.5f;
        for (int i = 0; i < 9; i++)
        {
            Vector2 way = Vector2.FromAngle(i * Mathf.Tau / 9 + 0.3f);
            DrawLine(_target + way * (18 + 40 * burst), _target + way * (44 + 78 * burst), new Color(Style.Whistle, 1 - burst * 0.7f), 9 - 5 * burst, true);
        }
    }
}
