using ElSilbon.Core;

namespace ElSilbon.Game;

/// <summary>The player's settings, as they are now. Whatever draws or sounds looks here each time, so a change is there at once.</summary>
public static class Preferences
{
    private const float Silent = -80;

    public static Settings Now { get; set; } = new();

    /// <summary>How loud something is played.</summary>
    /// <param name="asMade">In decibels.</param>
    /// <param name="steps">What the player chose for it.</param>
    public static float Loudness(float asMade, int steps) => Settings.Louder(steps) is { } more ? asMade + (float)more : Silent;
}
