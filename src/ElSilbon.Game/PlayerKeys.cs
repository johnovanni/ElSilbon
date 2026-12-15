using ElSilbon.Core;
using Godot;

namespace ElSilbon.Game;

/// <summary>Turns keys and mouse into what Juan does.</summary>
public sealed class PlayerKeys
{
    private const double RadiansPerPixel = 0.0022;
    private readonly HashSet<Key> _down = [];
    private double _mouse;

    public void Notice(InputEvent e)
    {
        if (e is InputEventKey { Echo: false } key)
        {
            if (key.Pressed)
                _down.Add(key.PhysicalKeycode);
            else
                _down.Remove(key.PhysicalKeycode);
        }
        else if (e is InputEventMouseMotion motion)
        {
            _mouse += motion.Relative.X * RadiansPerPixel;
        }
    }

    /// <summary>Lets go of everything, for example when the player switches to another window.</summary>
    public void Forget()
    {
        _down.Clear();
        _mouse = 0;
    }

    public PlayerInput Read()
    {
        double mouse = _mouse;
        _mouse = 0;
        return new PlayerInput(
            Either(Key.W, Key.Up) - Either(Key.S, Key.Down), Either(Key.D, Key.Right) - Either(Key.A, Key.Left), mouse,
            _down.Contains(Key.Shift));
    }

    private int Either(Key a, Key b) => _down.Contains(a) || _down.Contains(b) ? 1 : 0;
}
