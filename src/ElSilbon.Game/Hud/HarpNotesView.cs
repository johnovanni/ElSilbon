using ElSilbon.Core;
using ElSilbon.Game.Sound;
using Godot;

namespace ElSilbon.Game.Hud;

/// <summary>What the harp plays, for the eyes: each note of the tune rises from it as it sounds, the high ones higher.</summary>
public partial class HarpNotesView(SoundPlayer? sounds) : Control
{
    private const double Life = 2.2;

    // The strings of the harp in the painted gathering.
    private static readonly Vector2 Harp = new(610, 345);

    // When the village opens, the tune has already begun.
    private double _time = 5 * HarpTune.BarSeconds;
    private bool _plays;

    /// <summary>The notes on screen now, as they are numbered in the tune.</summary>
    public IReadOnlyList<int> Shown => [.. Enumerable.Range(0, HarpTune.Melody.Count).Where(i => Age(i) < Life)];

    /// <summary>Seconds into the tune.</summary>
    public double At => _time;

    /// <summary>While Juan dances he steps to the arrows, and another beat would only mislead him.</summary>
    public bool Plays
    {
        get => _plays;
        set
        {
            if (value == _plays)
                return;
            _plays = value;
            if (value)
                sounds?.StartHarp(_time);
            else
                sounds?.StopHarp();
        }
    }

    public override void _Ready()
    {
        MouseFilter = MouseFilterEnum.Ignore;
        SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
    }

    public override void _ExitTree()
    {
        if (sounds is not null && IsInstanceValid(sounds))
            sounds.StopHarp();
    }

    public override void _Process(double delta)
    {
        if (!_plays && !Visible)
            return;
        Visible = _plays;
        // The ears lead, if they hear anything.
        _time = sounds?.HarpAt is { } heard ? heard : (_time + delta) % HarpTune.Seconds;
        QueueRedraw();
    }

    public override void _Draw()
    {
        foreach (int i in Shown)
        {
            float t = (float)(Age(i) / Life), high = HarpTune.Melody[i].Pitch - 74;
            Vector2 at = Harp + new Vector2(8 * high + 14 * Mathf.Sin(3 * t + i), -2 * high - 150 * t);
            WhistleNotesView.DrawNote(this, at, 30, Math.Min(1, (1 - t) * 2));
        }
    }

    private double Age(int note) => (_time - HarpTune.Melody[note].At + HarpTune.Seconds) % HarpTune.Seconds;
}
