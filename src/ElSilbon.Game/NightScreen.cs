using ElSilbon.Core;
using ElSilbon.Game.Hud;
using ElSilbon.Game.Sound;
using ElSilbon.Game.Views;
using Godot;

namespace ElSilbon.Game;

/// <summary>Plays one night. It knows nothing about menus: it only says when one is wanted.</summary>
public partial class NightScreen(Core.Game game) : Node
{
    private readonly HudView _hud = new();
    private readonly SoundPlayer _sounds = new();
    private NightView _view = null!;
    private bool _ended;
    private bool _isLastPage;
    private CaptureScene? _capture;

    /// <summary>A new night.</summary>
    public NightScreen(GameOptions options) : this(new Core.Game(options))
    {
    }

    public Core.Game Game => game;

    public HudView Hud => _hud;

    public SoundPlayer Sounds => _sounds;

    /// <summary>The scene of his catching Juan, once that has happened.</summary>
    public CaptureScene? Capture => _capture;

    public PlayerKeys Keys { get; } = new();

    /// <summary>There is a pointer to click with.</summary>
    public bool HasPointer { get; private set; }

    public event Action<string>? PauseWanted;

    /// <summary>The night is decided. He may still count the bones on screen.</summary>
    public event Action? Decided;

    /// <summary>All of its last scene has been shown.</summary>
    public event Action? Ended;

    /// <summary>The night can be gone on with from here.</summary>
    public event Action<NightSave>? Saved;

    /// <summary>Juan has stopped in a village.</summary>
    public event Action? VillageWanted;

    private bool _isInVillage;
    private DefenseKind _struckWith;
    private int _bonesHeard;
    private Lightning _lightning = new(0, 0);
    private double _sinceStruck = 99, _sinceLightning = 99, _sinceThunder = 99;
    private const double ThunderShownSeconds = 4;

    public override void _Ready()
    {
        _view = new NightView(Game.World, Game.Jungle);
        _view.Prepare(Game.Dogs.All.Select(d => d.Look));
        AddChild(_view);
        AddChild(_hud);
        _view.Scene.AddChild(_sounds);
        GoOn();
        if (Game.Village is null)
            return;
        // One look at the night, so that everything in it is made before it is needed.
        Shown first = Shown.From(Game);
        _view.Show(first, 0.01);
        _hud.Show(first, 0.01);
    }

    /// <summary>Stops the night. Any key held down is let go.</summary>
    public void Stop()
    {
        Game.Paused = true;
        Keys.Forget();
        _hud.Visible = false;
        _sounds.Quiet();
    }

    public void GoOn()
    {
        Keys.Forget();
        Game.Paused = false;
        _hud.Visible = true;
        _isInVillage = false;
        ShowPointer();
    }

    /// <summary>While he holds Juan there is a pointer to click with. Otherwise the mouse turns the view.</summary>
    private void ShowPointer()
    {
        HasPointer = Game.Fight is not null;
        Input.MouseMode = HasPointer ? Input.MouseModeEnum.Visible : Input.MouseModeEnum.Captured;
    }

    public override void _UnhandledInput(InputEvent e)
    {
        if (_capture is not null)
        {
            if (e is InputEventKey { Pressed: true, Echo: false, PhysicalKeycode: Key.Space or Key.Enter or Key.Escape } or InputEventMouseButton { Pressed: true })
                _capture.Skip();
            return;
        }

        if (Game.Paused || _ended || Game.Village is not null)
            return;
        Keys.Notice(e, Game.Fight is null ? null : GetViewport().GetVisibleRect().Size);
        if (e is not InputEventKey { Pressed: true, Echo: false } key)
            return;
        if (key.PhysicalKeycode == Key.M && Game.Fight is not null)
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
        if (what == NotificationWMWindowFocusOut && !Game.Paused && !_ended && Game.Village is null or { Dance: not null })
            PauseWanted?.Invoke("You went to another window, so the night waited for you.");
    }

    public override void _Process(double delta)
    {
        if (_capture is not null)
        {
            if (_isLastPage)
                return;
            int counted = _capture.Bones.Counted;
            _view.Show(_capture.Pass(delta), delta);
            if (_capture.Bones.Visible && _capture.Bones.Counted > counted)
                _sounds.CountBone(_capture.Bones.Counted, Game.Silbon.Position, Game.Player.Position);
            _isLastPage = _capture.IsOver;
            if (_isLastPage)
                Ended?.Invoke();
            return;
        }

        // A pause stops the messages too.
        if (Game.Paused)
            return;
        if (Game.Village is not null)
        {
            // Its own screen is open, and the night waits.
            if (_isInVillage)
                return;
            _isInVillage = true;
            Keys.Forget();
            (_hud.Visible, _hud.IsMapOpen) = (false, false);
            _sounds.Quiet();
            VillageWanted?.Invoke();
            return;
        }

        Game.Advance(delta, Keys.Read());
        _sounds.Pass(delta);
        (_sinceStruck, _sinceLightning, _sinceThunder) = (_sinceStruck + delta, _sinceLightning + delta, _sinceThunder + delta);
        foreach (GameEvent e in Game.TakeEvents())
        {
            _sounds.Play(e, Game.Player.Position, Game.Player.Heading);
            if (e is NightSaved saved)
                Saved?.Invoke(saved.Save);
            else if (e is WhistleNote note)
                _hud.Hear(note);
            else if (e is Struck { IsFight: true } or Escaped or AttackLanded or StruckTooSoon)
                _hud.Fight.Tell(e);
            else if (e is BoneCounted bone)
                _sounds.CountBone(bone.Number, Game.Silbon.Position, Game.Player.Position); // Its number is on screen, with the bone.
            else if (e is Rustled or Stumbled)
                _hud.Tell(e.Caption!, 3, MessageWeight.Matters);
            else if (e is Struck blow)
            {
                (_struckWith, _sinceStruck) = (blow.Kind, 0);
                // At the door his courage and what to do now are on the screen already.
                if (Game.HomeCount is null)
                    _hud.Tell(e.Caption!, 4, MessageWeight.Blow);
            }
            else if (e is Refused)
                _hud.Tell(e.Caption!, 2.5, MessageWeight.Reply);
            else if (e is DogDid { Deed: DogDeed.Attacked } && (Game.Fight ?? (object?)Game.HomeCount) is not null)
                continue; // It is drawn, with its name.
            else if (e is Rescued or HeRushesToTheDoor or CountStarted or CountFinished)
                _hud.Tell(e.Caption!, 7, MessageWeight.Matters);
            else if (e is VillageReached or EdgeReached or Told or DogDid or DogsChanged or DogsGrowl or DrivenAway or RideDid or DogWhimpers or MusiciansSay)
                _hud.Tell(e.Caption!, e is DogsChanged { News: DogNews.Tired, CanRest: true } ? 9 : HudView.NoticeSeconds,
                    e is DrivenAway or VillageReached { Kept: > 0 } or Told { Matters: true } ? MessageWeight.Matters : MessageWeight.News);
            else if (e is Lightning bolt)
                (_lightning, _sinceLightning) = (bolt, 0);
            else if (e is Thunder)
                _sinceThunder = 0;
            else if (e is AnimalsFallSilent)
                _hud.Tell(e.Caption!, 5);
        }

        if (HasPointer != Game.Fight is not null)
            ShowPointer();
        Shown now = Shown.From(Game) with
        {
            Blow = _sinceStruck < OpenBlowView.CourageSeconds && Game.Silbon.State != SilbonStateKind.DrivenOff
                ? new BlowShown(_struckWith, _sinceStruck, Game.Silbon.Courage, Game.Silbon.CourageCap) : null,
            Flash = Lightning.Brightness(_sinceLightning),
            Bolt = Lightning.BoltLight(_sinceLightning) is > 0 and var light ? (_lightning.Heading, _lightning.Shape, light) : null,
            Sky = _sinceThunder < ThunderShownSeconds ? new Thunder().Caption : null,
        };
        // At a hut he counts for himself. He is heard wherever the number is on the screen.
        if (now.SeesHimCount && now.BonesCounted > _bonesHeard && _bonesHeard > 0)
            _sounds.CountBone(now.BonesCounted, Game.Silbon.Position, Game.Player.Position);
        _bonesHeard = now.BonesCounted;
        _sounds.Run(now.Riding);
        _sounds.LetItRain(now.Rain);
        _view.Show(now, delta);
        _hud.Show(now, delta);
        if (Game.Status == GameStatus.Playing || _ended)
            return;
        _ended = true;
        Stop();
        Decided?.Invoke();
        if (Game.Status == GameStatus.Captured)
            AddChild(_capture = new CaptureScene(now));
        else
            Ended?.Invoke();
    }
}
