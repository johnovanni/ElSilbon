using ElSilbon.Core;
using ElSilbon.Game.Hud;
using ElSilbon.Game.Views;
using Godot;

namespace ElSilbon.Game;

/// <summary>Makes the game save its own picture, so that nothing has to capture the screen.</summary>
public static class Snapshots
{
    /// <param name="build">Puts what is to be seen into the room.</param>
    public static async Task Make(Node host, string file, Vector2I size, Action<Node> build)
    {
        // A room of its own can have any size, whatever the screen.
        var room = new SubViewport { Size = size, RenderTargetUpdateMode = SubViewport.UpdateMode.Always, OwnWorld3D = true };
        room.Size2DOverride = DesignSize(size);
        room.Size2DOverrideStretch = true;
        host.AddChild(room);
        build(room);
        for (int i = 0; i < 12; i++)
            await host.ToSignal(RenderingServer.Singleton, RenderingServer.SignalName.FramePostDraw);
        Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(file))!);
        Error error = room.GetTexture().GetImage().SavePng(file);
        GD.Print($"saved {file} {size.X}x{size.Y} {error}");
        room.QueueFree();
    }

    /// <summary>His catching Juan from behind, after this many seconds.</summary>
    public static void BuildCapture(Node room, double seconds)
    {
        Shown caught = Samples.Make("road")!;
        caught = caught with { Silbon = caught.Player + Vec2.FromHeading(caught.Heading + 2.8) * 2.9, Whistle = new(WhistleLevel.Silent, Direction.Behind, 2.8, 0) };
        var view = new NightView(caught.World, caught.Jungle);
        room.AddChild(view);
        var scene = new CaptureScene(caught);
        room.AddChild(scene);
        view.Show(scene.Pass(seconds), 1, settled: true);
    }

    public static void BuildScene(Node room, Shown shown, string? message = null, bool showMap = false)
    {
        var view = new NightView(shown.World, shown.Jungle);
        room.AddChild(view);
        view.Show(shown, 1, settled: true);
        var hud = new HudView();
        room.AddChild(hud);
        if (message is not null)
            hud.Tell(message);
        hud.IsMapOpen = showMap;
        hud.Show(shown, 1, settled: true);
        if (shown.FightBlow is not { } blow)
            return;
        hud.Fight.Tell(blow);
        hud.Show(shown, 0.12, settled: true);
    }

    /// <summary>The same stretching as the game window: laid out for at least 1920 by 1080.</summary>
    private static Vector2I DesignSize(Vector2I size)
    {
        float scale = Math.Min(size.X / 1920f, size.Y / 1080f);
        return new Vector2I(Mathf.RoundToInt(size.X / scale), Mathf.RoundToInt(size.Y / scale));
    }
}
