using ElSilbon.Core;
using Godot;

namespace ElSilbon.Game;

/// <summary>Turns keys and mouse into what Juan does.</summary>
public sealed class PlayerKeys
{
    private const double RadiansPerPixel = 0.0022;
    private readonly HashSet<Key> _down = [];
    private double _mouse;
    private PlayerActions _pressed;

    public void Notice(InputEvent e)
    {
        if (e is InputEventKey { Echo: false } key)
        {
            if (key.Pressed)
            {
                _down.Add(key.PhysicalKeycode);
                _pressed |= ActionOf(key.PhysicalKeycode);
            }
            else
                _down.Remove(key.PhysicalKeycode);
        }
        else if (e is InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.Left })
        {
            _pressed |= PlayerActions.Strike;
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
        (_mouse, _pressed) = (0, PlayerActions.None);
    }

    public PlayerInput Read()
    {
        (double mouse, PlayerActions pressed) = (_mouse, _pressed);
        (_mouse, _pressed) = (0, PlayerActions.None);
        return new PlayerInput(
            Either(Key.W, Key.Up) - Either(Key.S, Key.Down), Either(Key.D, Key.Right) - Either(Key.A, Key.Left), mouse,
            _down.Contains(Key.Shift), pressed);
    }

    private static PlayerActions ActionOf(Key key) => key switch
    {
        Key.Space => PlayerActions.Strike,
        Key.Key1 or Key.Kp1 => PlayerActions.Whip,
        Key.Key2 or Key.Kp2 => PlayerActions.CatONineTails,
        Key.Key3 or Key.Kp3 => PlayerActions.Chili,
        Key.F => PlayerActions.SendDogs,
        Key.E => PlayerActions.Use,
        _ => PlayerActions.None,
    };

    private int Either(Key a, Key b) => _down.Contains(a) || _down.Contains(b) ? 1 : 0;
}
