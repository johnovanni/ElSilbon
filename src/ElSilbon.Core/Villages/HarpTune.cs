namespace ElSilbon.Core;

/// <summary>
/// What the harp plays in the villages: a tune of our own in quick three-four time, over the plain chords that a joropo goes round in.
/// The sound is made from this list, and the screen draws each note of the melody as it sounds.
/// </summary>
public static class HarpTune
{
    /// <summary>Of one bar.</summary>
    public const double BarSeconds = 1.05;

    // Six quavers a bar, in half tones above D, the string that everything comes home to. A dot is a rest.
    private static readonly (char Chord, string Melody)[] Bars =
    [
        ('D', "4 7 12 . 7 4"), ('G', "5 9 12 . 9 5"), ('A', "2 5 7 . 11 7"), ('A', "5 . 2 . -1 ."),
        ('D', "0 4 7 . 4 7"), ('G', "9 . 5 9 . 5"), ('A', "7 5 2 -1 2 5"), ('D', "4 . 0 . . ."),
        ('D', "12 . 11 12 . 7"), ('D', "10 . 7 10 . 4"), ('G', "9 7 5 . 0 5"), ('G', "9 . 12 . 9 ."),
        ('D', "7 4 0 4 7 12"), ('A', "11 . 7 5 . 2"), ('A', "-1 2 5 7 5 2"), ('D', "0 . -5 . 0 ."),
    ];

    private const int D5 = 74;

    public static double Seconds => Bars.Length * BarSeconds;

    /// <summary>When each note sounds, and which it is, counted in half tones as a piano's keys are (69 is the A of 440 hertz).</summary>
    public static IReadOnlyList<(double At, int Pitch)> Melody { get; } =
        [.. Bars.SelectMany((bar, b) => bar.Melody.Split(' ').Select((n, i) => (At: (b + i / 6.0) * BarSeconds, Note: n)).Where(n => n.Note != ".").Select(n => (n.At, D5 + int.Parse(n.Note, System.Globalization.CultureInfo.InvariantCulture))))];

    /// <summary>The bass on the first beat, and two notes of the chord on the others.</summary>
    public static IReadOnlyList<(double At, int Pitch)> Bass { get; } =
        [.. Bars.SelectMany((bar, b) => (bar.Chord switch { 'G' => new[] { 43, 59, 62 }, 'A' => [45, 61, 67], _ => [38, 57, 62] }).Select((pitch, i) => ((b + i / 3.0) * BarSeconds, pitch)))];

    public static double Hertz(int pitch) => 440 * Math.Pow(2, (pitch - 69) / 12.0);
}
