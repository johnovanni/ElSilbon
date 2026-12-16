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
    // In decibels, where 10 less sounds about half as loud. The owner found -10 to -20 too loud and too much alike (2026-12-15).
    private const float WhistleLoudest = -17, WhistleLeast = -43;
    // The files are 15 dB softer than the whistle's, so this is no stronger than his faintest.
    private const float StepLoudness = -24;
    // Blows and dogs: between his loud whistle and his faint one.
    private const float DeedLoudness = -26;
    private const double FadeSeconds = 0.05;
    // Engines go on for minutes, so they are the softest of all.
    private const float MotorcycleLoudness = -34, BusLoudness = -37;
    private readonly AudioStreamPlayer _engine = new() { VolumeDb = MotorcycleLoudness };
    private readonly string _customFolder = customFolder ?? ProjectSettings.GlobalizePath("res://sounds/custom");
    private readonly Dictionary<string, AudioStream> _sounds = [];
    private readonly AudioStreamPlayer3D[] _whistles = new AudioStreamPlayer3D[3];
    private readonly AudioStreamPlayer[] _steps = new AudioStreamPlayer[2];
    private readonly AudioStreamPlayer[] _deeds = new AudioStreamPlayer[3];
    private int _nextDeed;
    private int _nextWhistle, _nextStep, _stepSound;

    /// <summary>The player that whistled last.</summary>
    public AudioStreamPlayer3D? LastWhistle { get; private set; }

    /// <summary>The player that made the last footstep.</summary>
    public AudioStreamPlayer? LastStep { get; private set; }

    /// <summary>The player that made the last sound of a blow or a dog.</summary>
    public AudioStreamPlayer? LastDeed { get; private set; }

    public override void _Ready()
    {
        AddChild(_engine);
        for (int i = 0; i < _deeds.Length; i++)
            AddChild(_deeds[i] = new AudioStreamPlayer { VolumeDb = DeedLoudness });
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
                     from ground in new[] { "road", "leaves" } from i in Enumerable.Range(1, 4) select $"step-{ground}-{i}")
                     .Concat(["whip", "nine-tails", "chili", "struggle", "bark-1", "bark-2", "growl", "bone", "hoof-1", "hoof-2", "motorcycle", "bus", "coin", "glass", "stamp"]))
            _sounds[name] = Load(name);
        foreach (string name in new[] { "motorcycle", "bus" })
            if (_sounds[name] is AudioStreamWav wav)
                (wav.LoopMode, wav.LoopEnd) = (AudioStreamWav.LoopModeEnum.Forward, (int)(wav.GetLength() * wav.MixRate));
    }

    /// <summary>The engine that runs now.</summary>
    public AudioStreamPlayer Engine => _engine;

    /// <summary>Stops everything that goes on by itself.</summary>
    public void Quiet() => _engine.Stop();

    /// <summary>Lets the engine run that Juan rides behind, or none.</summary>
    public void Run(RidingShown? on)
    {
        string? name = on switch { { Kind: RideKind.Motorcycle, IsEngineOff: false } => "motorcycle", { Kind: RideKind.Bus, BrokenFor: <= 0 } => "bus", _ => null };
        if (name is null)
        {
            if (_engine.Playing)
                _engine.Stop();
            return;
        }

        _engine.PitchScale = name == "bus" ? 1 : Mathf.Lerp(_engine.PitchScale, 0.8f + 0.03f * (float)Math.Abs(on!.Speed), 0.06f);
        if (_engine.Playing && _engine.Stream == _sounds[name])
            return;
        (_engine.Stream, _engine.VolumeDb) = (_sounds[name], name == "bus" ? BusLoudness : MotorcycleLoudness);
        _engine.Play();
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
                LastWhistle.VolumeDb = Mathf.Lerp(WhistleLeast, WhistleLoudest, (float)note.Loudness);
                Start(LastWhistle, $"whistle-{note.Note + 1}");
                break;
            case Footstep step:
                AudioStreamPlayer foot = LastStep = _steps[_nextStep++ % _steps.Length];
                foot.VolumeDb = StepLoudness;
                foot.Stream = _sounds[step.IsHoof ? $"hoof-{_stepSound++ % 2 + 1}" : $"step-{(step.On == Terrain.Jungle ? "leaves" : "road")}-{_stepSound++ % 4 + 1}"];
                foot.Play();
                break;
            case Struck blow:
                Do(blow.Kind switch { DefenseKind.Whip => "whip", DefenseKind.CatONineTails => "nine-tails", DefenseKind.Chili => "chili", _ => "struggle" });
                break;
            case AttackLanded or Escaped:
                Do("struggle");
                break;
            case StruckTooSoon:
                Do("whip");
                break;
            case DogDid { Deed: DogDeed.Attacked or DogDeed.Joined or DogDeed.CameBack } deed:
                Do($"bark-{deed.Dog.Look % 2 + 1}");
                break;
            case DogsGrowl:
                Do("growl");
                break;
        }
    }

    /// <summary>One of his bones falls into the sack.</summary>
    public void CountBone() => Do("bone");

    /// <summary>Plays one sound, as loud as a blow or a dog.</summary>
    public void Do(string name)
    {
        LastDeed = _deeds[_nextDeed++ % _deeds.Length];
        LastDeed.Stream = _sounds[name];
        LastDeed.Play();
    }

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
