using System.Globalization;

namespace ElSilbon.Game;

/// <summary>Our own start options. They come after Godot's "--".</summary>
public sealed record CommandLine(
    string? SnapshotScene, string? SnapshotFile, double? SpeedTestSeconds, int Screen, int Blur, bool Smoke, bool Paint, int Width, int Height, string[] PaintOnly)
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

        string[] size = (After("--size") ?? "1920x1080").Split('x');
        return new CommandLine(
            After("--snapshot"), After("--snapshot", 2), Number("--speedtest"),
            (int)(Number("--screen") ?? -1), (int)(Number("--blur") ?? 0),
            args.Contains("--smoke"), args.Contains("--paint"),
            int.Parse(size[0], CultureInfo.InvariantCulture), int.Parse(size[1], CultureInfo.InvariantCulture),
            After("--paint")?.Split(',') ?? []);
    }
}
