using ElSilbon.Core;
using Godot;

namespace ElSilbon.Game;

public partial class Main : Node
{
    public override void _Ready()
    {
        CommandLine options = CommandLine.Parse(OS.GetCmdlineUserArgs());
        if (options.Smoke)
        {
            GD.Print($"SMOKE OK {System.Environment.Version} {new Vec2(1, 2)}");
            GetTree().Quit(0);
        }
    }
}
