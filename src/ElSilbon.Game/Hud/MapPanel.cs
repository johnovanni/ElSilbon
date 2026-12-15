using ElSilbon.Game.Views;
using Godot;

namespace ElSilbon.Game.Hud;

/// <summary>The map, held up in front of Juan while the night goes on. The scene shows through it.</summary>
public partial class MapPanel : PanelContainer
{
    private readonly MapView _map = new() { Ground = 0.3f, CustomMinimumSize = new Vector2(1240, 480) };

    public override void _Ready()
    {
        MouseFilter = MouseFilterEnum.Ignore;
        var paper = new StyleBoxFlat { BgColor = new Color(Style.Panel, 0.45f), BorderColor = new Color(Style.Edge, 0.65f) };
        paper.SetBorderWidthAll(2);
        paper.SetCornerRadiusAll(12);
        paper.SetContentMarginAll(14);
        AddThemeStyleboxOverride("panel", paper);
        AddChild(Style.Column(
            8, _map,
            Style.Loose("Wide line: road.   Thin line: dark trail.   Dots: where you have been.   He is not on any map.", 26, Style.Pale, false),
            Style.Loose("The night goes on while you look.   M closes the map.", 28, Style.Whistle)));
        Style.Pin(this, LayoutPreset.CenterTop, 164);
    }

    public void Show(Shown now) => _map.Follow(now.World, now.Player, now.Heading, now.Route);
}
