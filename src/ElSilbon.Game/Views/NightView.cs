using ElSilbon.Core;
using Godot;

namespace ElSilbon.Game.Views;

/// <summary>Shows one night through Juan's eyes: the scene, the places and him.</summary>
public partial class NightView : Node
{
    private const double LookAgainEvery = 0.25;
    private const double ViewChangeSeconds = 3;
    private const double PrepareMilliseconds = 2;
    private const float ColorWhenSilent = 0.25f;
    private const double LightChange = 0.08;
    private static readonly GameBalance _balance = GameBalance.For(Difficulty.Normal);
    private readonly PlantCards _cards;
    private readonly World _world;
    private readonly SilbonView _silbon = new();
    private readonly SilbonView _shadow = new();
    private readonly FiguresView _figures = new();
    public FiguresView FiguresShown => _figures;
    private readonly RidesView _rides;
    private readonly MusiciansView _musicians = new();
    private double _sinceLooked = 99;
    private double _view = 250;
    private double _light = 1;
    private double _walked;
    private double _swaying;
    private float _down;
    private Vec2? _last;
    private Vec2 _lookedFrom;
    private double _lookedAsFar;
    private bool _isNew;
    private Task<float[][]>? _arranging;
    private float _color = 1;

    public NightView(World world, JungleGenerator jungle) => (_world, _cards, _rides) = (world, new PlantCards(jungle, world), new RidesView(world));

    public SceneView Scene { get; } = new();

    public override void _Ready()
    {
        AddChild(Scene);
        GameBalance b = _balance;
        foreach (Stretch stretch in _world.Stretches)
        {
            Scene.Ground.AddRoad(stretch.Trail.Points, b.TrailHalfWidth, 0.72f, 0.015f, wheelRuts: false);
            Scene.Ground.AddRoad(stretch.Main.Points, b.RoadHalfWidth, 1.1f, 0.03f);
        }

        if (_world.River is { } river)
            Scene.Ground.AddRiver(river.Points, b.RiverHalfWidth);
        foreach (Creek creek in _world.Creeks)
            Scene.Ground.AddRiver(creek.Water.Points, creek.HalfWidth);
        Scene.AddChild(new PlacesView { World = _world });
        Scene.AddChild(_figures);
        Scene.AddChild(_rides);
        Scene.AddChild(_silbon);
        Scene.AddChild(_shadow);
        Scene.AddChild(_musicians);
    }

    /// <summary>Gets the pictures of the dogs of this night.</summary>
    public void Prepare(IEnumerable<int> looks) => _figures.Prepare(looks);

    /// <param name="settled">For a sample picture: everything is at once as it would be after a while.</param>
    public void Show(Shown now, double dt, bool settled = false)
    {
        if (_last is { } last)
            _walked += last.DistanceTo(now.Player);
        _last = now.Player;
        // The view dips a little with every step.
        _swaying += dt;
        (double eyes, double dip) = now.Riding?.Kind switch
        {
            RideKind.Horse => (2.35, 0.07 * Math.Abs(Math.Sin(_walked * Math.PI / 2.6))),
            RideKind.Mule => (2.15, 0.05 * Math.Abs(Math.Sin(_walked * Math.PI / 2.2))),
            RideKind.Boat => (1.3, 0.02 * Math.Sin(_swaying * 1.1)),
            _ => (1.65, 0.03 * Math.Abs(Math.Sin(_walked * Math.PI / 1.6))),
        };
        // Down on the ground it is dark and near, and then Juan gets up.
        _down = settled ? now.IsDown ? 1 : 0 : Mathf.MoveToward(_down, now.IsDown ? 1 : 0, (float)dt * (now.IsDown ? 4 : 1.6f));
        eyes -= 1.2 * _down;
        Scene.LookFrom(now.Player, now.Heading, eyes - dip, now.Lift, Haze.Sway(now.Drunk, settled ? 1.6 : _swaying, Preferences.Now.LessSway));
        Haze haze = Haze.Of(now.Drunk);
        Scene.SetHaze(Preferences.Now.LessBlur ? haze.Less() : haze);
        // While he holds Juan he is drawn larger than life, over the scene.
        _silbon.ShowAt(now.Fight is null ? now.Silbon : null, now.HisHeight, now.IsSitting, now.Blow?.Since);
        _shadow.ShowShadow(now.Fight is null ? now.Shadow : null);
        _figures.Show(now.Dogs, now.Finds, now.Player, dt, now.Riding is { Kind: RideKind.Boat } on ? now.Heading - on.Turned : null, now.Drunk >= _balance.ClumsyFrom);
        _figures.ShowToad(now.Toad);
        _musicians.Show(now.Musicians);
        _rides.Show(now.Rides, now.Riding is { Kind: RideKind.Boat } boat ? new RideShown(RideKind.Boat, now.Player, now.Heading - boat.Turned) : null, now.Player, now.ViewDistance, dt);

        double most = (250 - 120) / ViewChangeSeconds * dt;
        _view = settled ? now.ViewDistance : _view + Math.Clamp(now.ViewDistance - _view, -most, most);
        // It grows a little darker as he comes. He may also be there or gone at once, so the light takes its time.
        double light = now.Silbon is { } near ? Darkening.Of(near.DistanceTo(now.Player), _balance) : 1;
        _light = settled ? light : Mathf.MoveToward(_light, light, dt * LightChange);
        double flash = Preferences.Now.NoLightning ? 0 : now.Flash;
        SceneView.SetViewDistance(_view, _light, flash);
        Scene.SetWeather(now.Rain, flash);
        Scene.Sky.Strike(Preferences.Now.NoLightning ? null : now.Bolt);

        bool silent = now.Whistle.Level == WhistleLevel.Silent;
        float wanted = silent ? ColorWhenSilent : 1;
        _color = settled ? wanted : Mathf.MoveToward(_color, wanted, (float)dt * (1 - ColorWhenSilent) / (silent ? 1.5f : 3f));
        Scene.SetColorLeft(_color);

        ShowPlants(now.Player, dt, settled || _sinceLooked > 90);
    }

    /// <summary>New jungle is made a little in each frame. Four times a second the plants around the player are sorted, beside the drawing.</summary>
    private void ShowPlants(Vec2 player, double dt, bool atOnce)
    {
        _sinceLooked += dt;
        if (atOnce)
        {
            _arranging = null;
            Scene.Jungle.Show(JungleView.Arrange(_cards.Around(player, _view, true), player));
            (_sinceLooked, _lookedFrom, _lookedAsFar, _isNew) = (0, player, _view, false);
            return;
        }

        _isNew |= _cards.Prepare(player, _view, PrepareMilliseconds);
        if (_arranging is { IsCompleted: true })
        {
            Scene.Jungle.Show(_arranging.Result);
            _arranging = null;
        }

        // From the same place there is nothing new to see.
        if (_arranging is not null || _sinceLooked < LookAgainEvery || (!_isNew && _lookedFrom.DistanceTo(player) < 0.5 && _lookedAsFar == _view))
            return;
        (_sinceLooked, _lookedFrom, _lookedAsFar, _isNew) = (0, player, _view, false);
        PlantCard[][] squares = _cards.Around(player, _view, false);
        _arranging = Task.Run(() => JungleView.Arrange(squares, player));
    }
}
