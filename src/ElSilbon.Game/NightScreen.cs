using ElSilbon.Core;
using ElSilbon.Game.Hud;
using ElSilbon.Game.Views;
using Godot;

namespace ElSilbon.Game;

/// <summary>Plays one night.</summary>
public partial class NightScreen(GameOptions options) : Node
{
    private readonly PlayerKeys _keys = new();
    private readonly HudView _hud = new();
    private NightView _view = null!;

    public Core.Game Game { get; } = new(options);

    public override void _Ready()
    {
        _view = new NightView(Game.World, Game.Jungle);
        AddChild(_view);
        AddChild(_hud);
        Input.MouseMode = Input.MouseModeEnum.Captured;
    }

    public override void _Input(InputEvent e) => _keys.Notice(e);

    public override void _Process(double delta)
    {
        Game.Advance(delta, _keys.Read());
        foreach (GameEvent e in Game.TakeEvents())
            if (e is WhistleNote note)
                _hud.Hear(note);
        Shown now = Shown.From(Game);
        _view.Show(now, delta);
        _hud.Show(now, delta);
    }
}
