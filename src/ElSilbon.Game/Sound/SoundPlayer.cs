using ElSilbon.Core;
using ElSilbon.Game.Views;
using Godot;

namespace ElSilbon.Game.Sound;

/// <summary>
/// Plays what happens. Godot gives the whistle its direction, but never its loudness: ours is backwards, and comes from the rules.
/// A WAV file of the same name in sounds/custom takes the place of one of ours.
/// </summary>
public partial class SoundPlayer(string? customFolder = null) : Node3D
{
    private const float WhistleDistance = 10;
    // The owner found the whistle too loud at 1 and the footsteps far too loud at 0.5 (2026-12-15).
    private const double WhistleLoudest = 0.32;
    private const double StepLoudness = 0.12;
    private const double FadeSeconds = 0.05;
    private readonly string _customFolder = customFolder ?? ProjectSettings.GlobalizePath("res://sounds/custom");
    private readonly Dictionary<string, AudioStream> _sounds = [];
    private readonly AudioStreamPlayer3D[] _whistles = new AudioStreamPlayer3D[3];
    private readonly AudioStreamPlayer[] _steps = new AudioStreamPlayer[2];
    private int _nextWhistle, _nextStep, _stepSound;

    /// <summary>The player that whistled last.</summary>
    public AudioStreamPlayer3D? LastWhistle { get; private set; }

    /// <summary>The player that made the last footstep.</summary>
    public AudioStreamPlayer? LastStep { get; private set; }

    public override void _Ready()
    {
        for (int i = 0; i < _whistles.Length; i++)
            AddChild(_whistles[i] = new AudioStreamPlayer3D
            {
                AttenuationModel = AudioStreamPlayer3D.AttenuationModelEnum.Disabled,
                MaxDistance = 0,
                AttenuationFilterCutoffHz = 20500,
            });
        for (int i = 0; i < _steps.Length; i++)
            AddChild(_steps[i] = new AudioStreamPlayer());
        foreach (string name in Enumerable.Range(1, 7).Select(i => $"whistle-{i}").Concat(
                     from ground in new[] { "road", "leaves" } from i in Enumerable.Range(1, 4) select $"step-{ground}-{i}"))
            _sounds[name] = Load(name);
    }

    public AudioStream SoundCalled(string name) => _sounds[name];

    public void Play(GameEvent e, Vec2 player, double heading)
    {
        switch (e)
        {
            case WhistleNote note:
                // When he whistles fast, one note ends as the next begins.
                if (LastWhistle is { Playing: true } before && note.Seconds < 0.4)
                    CreateTween().TweenProperty(before, "volume_db", -60, FadeSeconds);
                LastWhistle = _whistles[_nextWhistle++ % _whistles.Length];
                LastWhistle.Position = Space.ToGodot(player + Vec2.FromHeading(heading + note.Bearing) * WhistleDistance, 1.65);
                LastWhistle.VolumeDb = (float)Mathf.LinearToDb(WhistleVolume(note.Loudness));
                Start(LastWhistle, $"whistle-{note.Note + 1}");
                break;
            case Footstep step:
                AudioStreamPlayer foot = LastStep = _steps[_nextStep++ % _steps.Length];
                foot.VolumeDb = (float)Mathf.LinearToDb(StepLoudness);
                foot.Stream = _sounds[$"step-{(step.On == Terrain.Jungle ? "leaves" : "road")}-{_stepSound++ % 4 + 1}"];
                foot.Play();
                break;
        }
    }

    /// <summary>Quieter as he nears, but not so much that the quick tunes are lost.</summary>
    private static double WhistleVolume(double loudness) => WhistleLoudest * Math.Pow(loudness, 0.55);

    private void Start(AudioStreamPlayer3D player, string name)
    {
        player.Stream = _sounds[name];
        player.Play();
    }

    private AudioStream Load(string name)
    {
        string custom = Path.Combine(_customFolder, name + ".wav");
        if (IsWav(custom) && AudioStreamWav.LoadFromFile(custom) is { Data.Length: > 0 } theirs)
            return theirs;
        return GD.Load<AudioStream>($"res://sounds/{name}.wav");
    }

    /// <summary>A quick look at the file, so that a broken one is passed over quietly.</summary>
    private static bool IsWav(string path)
    {
        try
        {
            if (!File.Exists(path) || new FileInfo(path).Length <= 44)
                return false;
            using FileStream file = File.OpenRead(path);
            Span<byte> start = stackalloc byte[12];
            file.ReadExactly(start);
            return start[..4].SequenceEqual("RIFF"u8) && start[8..].SequenceEqual("WAVE"u8);
        }
        catch (IOException)
        {
            return false;
        }
    }
}
