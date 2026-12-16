using System.Diagnostics;
using System.Globalization;
using ElSilbon.Core;
using ElSilbon.Game.Hud;
using ElSilbon.Game.Views;
using Godot;

namespace ElSilbon.Game;

/// <summary>Walks a full jungle road and measures how fast this PC draws it.</summary>
public partial class SpeedTest : Node
{
    private readonly List<double> _frames = [];
    private readonly Stopwatch _watch = Stopwatch.StartNew();
    private readonly HudView _hud = new();
    private NightView _view = null!;
    private Shown _moment = null!;
    private RoadPath _road = null!;
    // The most plants of all are where the jungle closes. Set ELSILBON_EDGE to measure there.
    private static readonly bool AtTheEdge = System.Environment.GetEnvironmentVariable("ELSILBON_EDGE") is not null;
    private Vec2 _edge;
    private double _edgeHeading;
    private double _lastTime;
    private int _warmUp = 120;

    public required CommandLine Options { get; init; }

    public override void _Ready()
    {
        if (Options.Screen >= 0)
            DisplayServer.WindowSetCurrentScreen(Options.Screen);
        DisplayServer.WindowSetMode(DisplayServer.WindowMode.Fullscreen);
        DisplayServer.WindowSetVsyncMode(DisplayServer.VSyncMode.Disabled);
        if (int.TryParse(System.Environment.GetEnvironmentVariable("ELSILBON_LINES"), out int lines))
            SceneView.MostLines = lines;
        // Set ELSILBON_SCENE to "fight-cat" to measure the fight with three dogs, or to "ride-motorcycle" for the fastest ride.
        // Far things soft, everything soft and double, or clear.
        _moment = Samples.Make(System.Environment.GetEnvironmentVariable("ELSILBON_SCENE") ?? "whistle-faint")! with { Drunk = Options.Blur switch { 1 => 49, 2 => 90, _ => 0 } };
        _road = _moment.World.Stretches[0].Main;
        _edgeHeading = _road.HeadingAt(0) + Math.PI;
        _edge = _road.PointAt(0) + Vec2.FromHeading(_edgeHeading) * 285;
        _view = new NightView(_moment.World, _moment.Jungle);
        AddChild(_view);
        AddChild(_hud);
    }

    public override async void _Process(double delta)
    {
        double now = _watch.Elapsed.TotalSeconds;
        if (_warmUp-- > 0)
            _watch.Restart();
        else if (now > _lastTime)
            _frames.Add(now - _lastTime);
        _lastTime = _warmUp >= 0 ? 0 : now;

        // Running along the road with slow looks to either side, and him always in front.
        // In a fight he stands where he is.
        double along = _moment.Fight is not null ? 400 : 100 + now * (_moment.Riding?.Speed ?? 7) % (_road.Length - 200);
        double heading = _road.HeadingAt(along) + 0.5 * Math.Sin(now * 0.4);
        Vec2 place = AtTheEdge ? _edge + Vec2.FromHeading(_edgeHeading + Math.PI / 2) * (20 * Math.Sin(now * 0.3)) : _road.PointAt(along);
        Shown moment = _moment with { Player = place, Heading = AtTheEdge ? _edgeHeading + Math.Sin(now * 0.4) : heading, Silbon = _road.PointAt(along + 50) };
        _view.Show(moment, delta);
        _hud.Show(moment, delta);

        if (now >= Options.SpeedTestSeconds && _warmUp < 0)
        {
            SetProcess(false);
            await ToSignal(RenderingServer.Singleton, RenderingServer.SignalName.FramePostDraw);
            Report();
            GetTree().Quit(0);
        }
    }

    private void Report()
    {
        string folder = ProjectSettings.GlobalizePath("res://../../snapshots");
        Directory.CreateDirectory(folder);
        _frames.Sort();
        double average = _frames.Count / _frames.Sum();
        int slow = Math.Max(1, _frames.Count / 100);
        double worst = slow / _frames.TakeLast(slow).Sum();
        Vector2I size = DisplayServer.WindowGetSize();
        string text = string.Create(CultureInfo.InvariantCulture,
            $"screen {DisplayServer.WindowGetCurrentScreen()} ({DisplayServer.ScreenGetRefreshRate():0} Hz), {size.X}x{size.Y}, blur {Options.Blur}, scene scale {GetViewport().Scaling3DScale:0.00}: average {average:0} frames per second, slowest 1% {worst:0}, longest frame {_frames[^1] * 1000:0} ms, {_view.Scene.Jungle.CardCount} cards, {RenderingServer.GetCurrentRenderingMethod()}, {RenderingServer.GetVideoAdapterName()}");
        GD.Print(text);
        System.IO.File.WriteAllText(Path.Combine(folder, $"speed-{Options.Screen}-{Options.Blur}.txt"), text);
        GetViewport().GetTexture().GetImage().SavePng(Path.Combine(folder, $"speed-{Options.Screen}-{Options.Blur}.png"));
    }
}
