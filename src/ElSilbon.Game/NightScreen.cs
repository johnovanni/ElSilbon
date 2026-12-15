using ElSilbon.Core;
using ElSilbon.Game.Views;
using Godot;

namespace ElSilbon.Game;

/// <summary>Plays one night.</summary>
public partial class NightScreen(GameOptions options) : Node
{
    private readonly PlayerKeys _keys = new();
    private NightView _view = null!;

    public Core.Game Game { get; } = new(options);

    public override void _Ready()
    {
        _view = new NightView(Game.World, Game.Jungle);
        AddChild(_view);
        Input.MouseMode = Input.MouseModeEnum.Captured;
    }

    public override void _Input(InputEvent e) => _keys.Notice(e);

    public override void _Process(double delta)
    {
        Game.Advance(delta, _keys.Read());
        _view.Show(Shown.From(Game), delta);
    }
}
