using System.Globalization;

namespace ElSilbon.Game;

/// <summary>Our own start options. They come after Godot's "--".</summary>
public sealed record CommandLine(
    string? SnapshotScene, string? SnapshotFile, double? SpeedTestSeconds, int Screen, int Blur, bool Smoke, bool Paint)
{
    public static CommandLine Parse(string[] args)
    {
        string? After(string name, int offset = 1)
        {
            int i = Array.IndexOf(args, name);
            return i >= 0 && i + offset < args.Length ? args[i + offset] : null;
        }

        double? Number(string name) =>
            double.TryParse(After(name), NumberStyles.Float, CultureInfo.InvariantCulture, out double v) ? v : null;

        return new CommandLine(
            After("--snapshot"), After("--snapshot", 2), Number("--speedtest"),
            (int)(Number("--screen") ?? -1), (int)(Number("--blur") ?? 0),
            args.Contains("--smoke"), args.Contains("--paint"));
    }
}
