using ElSilbon.Core;
using ElSilbon.Game.Hud;
using ElSilbon.Game.Sound;
using ElSilbon.Game.Views;
using Godot;

namespace ElSilbon.Game;

/// <summary>Plays one night. It knows nothing about menus: it only says when one is wanted.</summary>
public partial class NightScreen(GameOptions options) : Node
{
    private readonly HudView _hud = new();
    private readonly SoundPlayer _sounds = new();
    private NightView _view = null!;
    private bool _ended;
    private CaptureScene? _capture;

    public Core.Game Game { get; } = new(options);

    public HudView Hud => _hud;

    public SoundPlayer Sounds => _sounds;

    /// <summary>The scene of his catching Juan, once that has happened.</summary>
    public CaptureScene? Capture => _capture;

    public PlayerKeys Keys { get; } = new();

    public event Action<string>? PauseWanted;

    public event Action? Ended;

    public override void _Ready()
    {
        _view = new NightView(Game.World, Game.Jungle);
        AddChild(_view);
        AddChild(_hud);
        _view.Scene.AddChild(_sounds);
        GoOn();
    }

    /// <summary>Stops the night. Any key held down is let go.</summary>
    public void Stop()
    {
        Game.Paused = true;
        Keys.Forget();
        _hud.Visible = false;
    }

    public void GoOn()
    {
        Keys.Forget();
        Game.Paused = false;
        _hud.Visible = true;
        Input.MouseMode = Input.MouseModeEnum.Captured;
    }

    public override void _UnhandledInput(InputEvent e)
    {
        if (Game.Paused || _ended)
            return;
        Keys.Notice(e);
        if (e is not InputEventKey { Pressed: true, Echo: false } key)
            return;
        // The map stops nothing: he comes on while Juan looks at it.
        if (key.PhysicalKeycode == Key.M || (key.PhysicalKeycode == Key.Escape && _hud.IsMapOpen))
            _hud.IsMapOpen = !_hud.IsMapOpen;
        else if (key.PhysicalKeycode == Key.Escape)
            PauseWanted?.Invoke("");
        else
            return;
        GetViewport().SetInputAsHandled();
    }

    public override void _Notification(int what)
    {
        if (what == NotificationWMWindowFocusOut && !Game.Paused && !_ended)
            PauseWanted?.Invoke("You went to another window, so the night waited for you.");
    }

    public override void _Process(double delta)
    {
        if (_capture is { IsOver: false })
        {
            _view.Show(_capture.Pass(delta), delta);
            if (_capture.IsOver)
                Ended?.Invoke();
            return;
        }

        Game.Advance(delta, Keys.Read());
        foreach (GameEvent e in Game.TakeEvents())
        {
            _sounds.Play(e, Game.Player.Position, Game.Player.Heading);
            if (e is WhistleNote note)
                _hud.Hear(note);
            else if (e is VillageReached or EdgeReached)
                _hud.Tell(e.Caption!);
        }

        Shown now = Shown.From(Game);
        _view.Show(now, delta);
        _hud.Show(now, delta);
        if (Game.Status == GameStatus.Playing || _ended)
            return;
        _ended = true;
        Stop();
        if (Game.Status == GameStatus.Captured)
            AddChild(_capture = new CaptureScene(now));
        else
            Ended?.Invoke();
    }
}
