using ElSilbon.Core;
using ElSilbon.Game.Painting;
using Godot;

namespace ElSilbon.Game;

public partial class Main : Node
{
    public override async void _Ready()
    {
        CommandLine options = CommandLine.Parse(OS.GetCmdlineUserArgs());
        if (options.Smoke)
        {
            GD.Print($"SMOKE OK {System.Environment.Version} {new Vec2(1, 2)}");
            GetTree().Quit(0);
        }
        else if (options.Paint)
        {
            await Studio.PaintAll(this);
            GetTree().Quit(0);
        }
        else if (options.SpeedTestSeconds is not null)
        {
            AddChild(new SpeedTest { Options = options });
        }
    }
}
