using System.Diagnostics;
using System.Globalization;
using ElSilbon.Core;
using ElSilbon.Game.Views;
using Godot;

namespace ElSilbon.Game;

/// <summary>Walks a full jungle road and measures how fast this PC draws it.</summary>
public partial class SpeedTest : Node
{
    private readonly List<double> _frames = [];
    private readonly List<PlantCard> _all = [];
    private readonly SceneView _scene = new();
    private readonly Stopwatch _watch = Stopwatch.StartNew();
    private double _along = 60;
    private double _sinceSort = 99;
    private double _lastTime;
    private int _warmUp = 120;

    public required CommandLine Options { get; init; }

    public static double RoadX(double along) => 26 * Math.Sin(along / 70);

    public static List<PlantCard> Forest(int count)
    {
        var random = new SeededRandom(5);
        var cards = new List<PlantCard>();
        for (int i = 0; i < count; i++)
        {
            double along = random.Range(0, 1000), side = random.NextDouble() < 0.5 ? -1 : 1;
            double away = random.NextDouble() < 0.4 ? random.Range(5.2, 11) : random.Range(8, 75), kind = random.NextDouble();
            bool palm = kind < 0.2 && away > 7, flower = kind > 0.86;
            int picture = palm ? JungleView.FirstPalm + (int)random.Range(0, 10)
                : flower ? JungleView.FirstFlower + (int)random.Range(0, 4) : (int)random.Range(0, 15);
            double height = palm ? random.Range(7, 14) : flower ? random.Range(0.7, 1.2) : random.Range(1.5, 3.1);
            cards.Add(new PlantCard(new Vec2(RoadX(along) + side * away, along), picture, (float)height,
                random.NextDouble() < 0.5, (float)(random.Range(0.72, 1.0) * (1 - 0.35 * Math.Min(1, away / 45)))));
        }

        return cards;
    }

    public override void _Ready()
    {
        if (Options.Screen >= 0)
            DisplayServer.WindowSetCurrentScreen(Options.Screen);
        DisplayServer.WindowSetMode(DisplayServer.WindowMode.Fullscreen);
        DisplayServer.WindowSetVsyncMode(DisplayServer.VSyncMode.Disabled);
        if (int.TryParse(System.Environment.GetEnvironmentVariable("ELSILBON_LINES"), out int lines))
            SceneView.MostLines = lines;
        AddChild(_scene);
        _scene.Ground.AddRoad([.. Enumerable.Range(0, 251).Select(i => new Vec2(RoadX(i * 4), i * 4))], 4, 1.15f, 0.02f);
        _all.AddRange(Forest(9000));
        _scene.SetBlur(Options.Blur == 1, Options.Blur == 2 ? 1.6f : 0, Options.Blur == 2 ? 1 : 0);
    }

    public override async void _Process(double delta)
    {
        double now = _watch.Elapsed.TotalSeconds;
        if (_warmUp-- > 0)
            _watch.Restart();
        else if (now > _lastTime)
            _frames.Add(now - _lastTime);
        _lastTime = _warmUp >= 0 ? 0 : now;

        _along = 60 + now * 7 % 800;
        var here = new Vec2(RoadX(_along), _along);
        double heading = here.HeadingTo(new Vec2(RoadX(_along + 12), _along + 12)) + 0.5 * Math.Sin(now * 0.4);
        _scene.LookFrom(here, heading);
        _sinceSort += delta;
        if (_sinceSort > 0.25)
        {
            _sinceSort = 0;
            _scene.Jungle.Show(_all.Where(c => c.Position.DistanceTo(here) < 250).OrderBy(c => c.Position.DistanceTo(here)));
        }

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
            $"screen {DisplayServer.WindowGetCurrentScreen()} ({DisplayServer.ScreenGetRefreshRate():0} Hz), {size.X}x{size.Y}, blur {Options.Blur}, scene scale {GetViewport().Scaling3DScale:0.00}: average {average:0} frames per second, slowest 1% {worst:0}, longest frame {_frames[^1] * 1000:0} ms, {_scene.Jungle.CardCount} cards, {RenderingServer.GetCurrentRenderingMethod()}, {RenderingServer.GetVideoAdapterName()}");
        GD.Print(text);
        System.IO.File.WriteAllText(Path.Combine(folder, $"speed-{Options.Screen}-{Options.Blur}.txt"), text);
        GetViewport().GetTexture().GetImage().SavePng(Path.Combine(folder, $"speed-{Options.Screen}-{Options.Blur}.png"));
    }
}
