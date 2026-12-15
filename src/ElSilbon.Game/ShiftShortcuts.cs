using System.Runtime.InteropServices;
using Godot;

namespace ElSilbon.Game;

/// <summary>The two helps of Windows that the Shift key can call up.</summary>
public enum KeyHelp
{
    /// <summary>Offered after five presses of Shift.</summary>
    StickyKeys,

    /// <summary>Offered when the right Shift is held for eight seconds.</summary>
    FilterKeys,
}

/// <summary>Where the settings are kept: Windows itself, or a made-up one for the checks.</summary>
public interface IKeyHelpSettings
{
    /// <summary>Null if it can't be read.</summary>
    uint? Read(KeyHelp help);

    bool Write(KeyHelp help, uint flags);
}

/// <summary>
/// Shift is for running. While the player is in the game's window, Windows doesn't answer it with a question about Sticky Keys or
/// Filter Keys. Nothing is saved: if the game is ever cut off, Windows has its own setting back at the next sign-in.
/// </summary>
public partial class ShiftShortcuts(IKeyHelpSettings settings) : Node
{
    // In both settings, 1 means that the help is in use, 4 that Shift calls it up, and 8 that Windows asks first.
    private const uint InUse = 1, Shortcut = 4, Question = 8;
    private readonly Dictionary<KeyHelp, uint> _taken = [];

    public override void _EnterTree() => TurnOff();

    public override void _ExitTree() => PutBack();

    public override void _Notification(int what)
    {
        if (what == NotificationWMWindowFocusIn)
            TurnOff();
        else if (what == NotificationWMWindowFocusOut)
            PutBack();
    }

    /// <summary>Whoever uses one of the helps needs its shortcut too, so then it stays.</summary>
    public void TurnOff()
    {
        foreach (KeyHelp help in Enum.GetValues<KeyHelp>())
            if (!_taken.ContainsKey(help) && settings.Read(help) is { } flags && (flags & InUse) == 0 && (flags & Shortcut) != 0
                && settings.Write(help, flags & ~(Shortcut | Question)))
                _taken[help] = flags & (Shortcut | Question);
    }

    /// <summary>Gives back only what was taken, whatever else has changed meanwhile.</summary>
    public void PutBack()
    {
        foreach ((KeyHelp help, uint taken) in _taken)
            if (settings.Read(help) is { } flags)
                settings.Write(help, flags | taken);
        _taken.Clear();
    }
}

/// <summary>The real settings, for as long as the player is signed in. They are never written to the registry.</summary>
public sealed partial class WindowsKeyHelpSettings : IKeyHelpSettings
{
    private const uint GetFilterKeys = 0x32, SetFilterKeys = 0x33, GetStickyKeys = 0x3A, SetStickyKeys = 0x3B;

    public uint? Read(KeyHelp help)
    {
        if (!OperatingSystem.IsWindows())
            return null;
        uint[] values = Values(help);
        return SystemParametersInfo(help == KeyHelp.StickyKeys ? GetStickyKeys : GetFilterKeys, values[0], values, 0) ? values[1] : null;
    }

    public bool Write(KeyHelp help, uint flags)
    {
        // The other values, such as how long a key must be held, go back as they were.
        uint[] values = Values(help);
        if (!OperatingSystem.IsWindows() || !SystemParametersInfo(help == KeyHelp.StickyKeys ? GetStickyKeys : GetFilterKeys, values[0], values, 0))
            return false;
        values[1] = flags;
        return SystemParametersInfo(help == KeyHelp.StickyKeys ? SetStickyKeys : SetFilterKeys, values[0], values, 0);
    }

    /// <summary>STICKYKEYS is a size and flags; FILTERKEYS has four times in milliseconds after them.</summary>
    private static uint[] Values(KeyHelp help)
    {
        var values = new uint[help == KeyHelp.StickyKeys ? 2 : 6];
        values[0] = (uint)values.Length * sizeof(uint);
        return values;
    }

    [DllImport("user32.dll", EntryPoint = "SystemParametersInfoW", ExactSpelling = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool SystemParametersInfo(uint action, uint size, [In, Out] uint[] values, uint save);
}
