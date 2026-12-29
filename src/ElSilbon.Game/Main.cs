using ElSilbon.Core;
using ElSilbon.Game.Painting;
using ElSilbon.Game.Views;
using Godot;

namespace ElSilbon.Game;

public partial class Main : Node
{
    public override async void _Ready()
    {
        CommandLine options = CommandLine.Parse(OS.GetCmdlineUserArgs());
        if (options.Smoke)
        {
            AddChild(new SmokeTest());
        }
        else if (options.Paint)
        {
            await Studio.PaintAll(this, options.PaintOnly);
            GetTree().Quit(0);
        }
        else if (options.SpeedTestSeconds is not null)
        {
            AddChild(new SpeedTest { Options = options });
        }
        else if (options is { SnapshotScene: not null, SnapshotFile: not null })
        {
            await TakePictures(options.SnapshotScene.Split(','), options.SnapshotFile, new Vector2I(options.Width, options.Height));
            GetTree().Quit(0);
        }
        else
        {
            if (DisplayServer.GetName() != "headless")
                DisplayServer.WindowSetMode(DisplayServer.WindowMode.Fullscreen);
            AddChild(new ShiftShortcuts(new WindowsKeyHelpSettings()));
            AddChild(new Journey(new Shelf(Path.Combine(System.Environment.GetFolderPath(System.Environment.SpecialFolder.ApplicationData), "ElSilbon"))));
        }
    }

    private static string? MessageFor(string scene, Shown shown) => scene switch
    {
        "village" => new VillageReached(shown.World.Places[1]).Caption,
        "edge" => new EdgeReached().Caption,
        _ => null,
    };

    /// <param name="file">With a * in it, the name of the scene goes there.</param>
    private async Task TakePictures(string[] scenes, string file, Vector2I size)
    {
        foreach (string scene in scenes)
            if (Samples.MakeMenu(scene) is { } menu)
                await Snapshots.Make(this, file.Replace("*", scene), size, room =>
                {
                    room.AddChild(new StillScene("title"));
                    room.AddChild(menu);
                });
            else if (scene.StartsWith("caught-", StringComparison.Ordinal))
                await Snapshots.Make(this, file.Replace("*", scene), size, room => Snapshots.BuildCapture(room, double.Parse(scene[7..], System.Globalization.CultureInfo.InvariantCulture) / 10));
            else if (Samples.Make(scene) is { } shown)
                await Snapshots.Make(this, file.Replace("*", scene), size, room => Snapshots.BuildScene(room, shown, MessageFor(scene, shown), scene.StartsWith("map", StringComparison.Ordinal)));
            else
                GD.PrintErr($"error: there is no sample called {scene}");
    }
}
