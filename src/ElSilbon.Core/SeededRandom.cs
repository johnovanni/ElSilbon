using System.Text;

namespace ElSilbon.Core;

/// <summary>
/// The game's only source of chance (SplitMix64). .NET's own generator may change between versions;
/// this one can't, so a seed always means the same map.
/// </summary>
public sealed class SeededRandom(ulong seed)
{
    private readonly ulong _seed = seed;
    private ulong _state = seed;

    /// <summary>How far this stream has come, so that a saved night goes on with the same luck.</summary>
    internal ulong State { get => _state; set => _state = value; }

    /// <summary>Any text is a seed. Spaces around it don't count.</summary>
    public static ulong SeedFrom(string text)
    {
        ulong hash = 14695981039346656037;
        foreach (byte b in Encoding.UTF8.GetBytes(text.Trim()))
            hash = (hash ^ b) * 1099511628211;
        return hash;
    }

    public double NextDouble()
    {
        _state += 0x9E3779B97F4A7C15;
        ulong z = _state;
        z = (z ^ (z >> 30)) * 0xBF58476D1CE4E5B9;
        z = (z ^ (z >> 27)) * 0x94D049BB133111EB;
        return ((z ^ (z >> 31)) >> 11) * (1.0 / (1UL << 53));
    }

    public double Range(double from, double to) => from + (to - from) * NextDouble();

    public T Pick<T>(IReadOnlyList<T> items) => items[(int)(NextDouble() * items.Count)];

    /// <summary>A separate stream for one purpose, so that changing one thing doesn't reshuffle the rest.</summary>
    public SeededRandom Fork(string name) => new(_seed * 31 + SeedFrom(name));
}
