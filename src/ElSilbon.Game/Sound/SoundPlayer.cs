using ElSilbon.Core;
using ElSilbon.Game.Painting;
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
    // At least 6 dB below his loudest whistle.
    private const float AnimalLoudness = -25;
    // He mutters: well under his loudest whistle, and over the bones.
    private const float CountLoudness = -24;
    private const double WhistlesFor = 0.7;
    private const double FadeSeconds = 0.05;
    private const double AnimalFadeSeconds = 0.2;
    // The river goes on for minutes, so it is the softest of all.
    private const float RiverLoudness = -38;
    // Rain covers his whistle no more than the river does. Thunder comes seldom, and is low.
    private const float RainLoudness = -37, ThunderLoudness = -26;
    // Under the talk of a village.
    private const float HarpLoudness = -29;
    private const double TrySeconds = 2.2;
    private readonly AudioStreamPlayer _harp = new();
    private int _tries;
    private readonly AudioStreamPlayer _rain = new() { VolumeDb = RainLoudness };
    private readonly AudioStreamPlayer _thunder = new() { VolumeDb = ThunderLoudness };
    private readonly AudioStreamPlayer _river = new() { VolumeDb = RiverLoudness };
    private readonly string _customFolder = customFolder ?? ProjectSettings.GlobalizePath("res://sounds/custom");
    private readonly Dictionary<string, AudioStream> _sounds = [];
    private readonly AudioStreamPlayer3D[] _whistles = new AudioStreamPlayer3D[3];
    private readonly AudioStreamPlayer[] _steps = new AudioStreamPlayer[2];
    private readonly AudioStreamPlayer[] _deeds = new AudioStreamPlayer[3];
    private int _nextDeed;
    private readonly AudioStreamPlayer3D _animal = new()
    {
        AttenuationModel = AudioStreamPlayer3D.AttenuationModelEnum.Disabled, MaxDistance = 0, AttenuationFilterCutoffHz = 20500, VolumeDb = AnimalLoudness,
    };
    private readonly AudioStreamPlayer3D _counting = new()
    {
        AttenuationModel = AudioStreamPlayer3D.AttenuationModelEnum.Disabled, MaxDistance = 0, AttenuationFilterCutoffHz = 20500, VolumeDb = CountLoudness,
    };
    private Tween? _countingFades;
    // Since his last note. Between the notes of a tune there is less than half a second.
    private double _sinceWhistle = 99;
    private Tween? _animalFades;
    private int _nextWhistle, _nextStep, _stepSound;

    /// <summary>The voices of the night, one at a time.</summary>
    public AudioStreamPlayer3D Animals => _animal;

    /// <summary>The player that whistled last.</summary>
    public AudioStreamPlayer3D? LastWhistle { get; private set; }

    /// <summary>The player that made the last footstep.</summary>
    public AudioStreamPlayer? LastStep { get; private set; }

    /// <summary>The player that made the last sound of a blow or a dog.</summary>
    public AudioStreamPlayer? LastDeed { get; private set; }

    private static Settings Wanted => Preferences.Now;

    public AudioStreamPlayer Harp => _harp;

    /// <summary>Seconds into the tune, or null if the harp doesn't play.</summary>
    public double? HarpAt => _harp.Playing && !_harp.StreamPaused ? _harp.GetPlaybackPosition() % HarpTune.Seconds : null;

    /// <summary>The harp of the village, round and round.</summary>
    public void StartHarp(double from)
    {
        _harp.VolumeDb = Preferences.Loudness(HarpLoudness, Wanted.Animals);
        _harp.Play((float)from);
    }

    public void StopHarp() => _harp.Stop();

    /// <summary>For the settings: a little of it, as loud as it is now.</summary>
    public void TryMusic() => Try(_harp, HarpLoudness, Wanted.Animals);

    public void TryWater() => Try(_river, RiverLoudness, Wanted.Water);

    private void Try(AudioStreamPlayer player, float asMade, int steps)
    {
        // One at a time, or neither could be judged.
        _harp.Stop();
        _river.Stop();
        player.VolumeDb = Preferences.Loudness(asMade, steps);
        player.Play();
        int mine = ++_tries;
        GetTree().CreateTimer(TrySeconds).Timeout += () =>
        {
            if (IsInstanceValid(this) && mine == _tries)
                player.Stop();
        };
    }

    public override void _Ready()
    {
        AddChild(_harp);
        AddChild(_river);
        AddChild(_rain);
        AddChild(_thunder);
        AddChild(_animal);
        AddChild(_counting);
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
        foreach (string name in Enumerable.Range(1, 7).SelectMany(i => new[] { $"whistle-{i}", $"whistle-low-{i}", $"count-whisper-{i}", $"count-grunt-{i}" }).Concat(
                     from ground in new[] { "road", "leaves" } from i in Enumerable.Range(1, 4) select $"step-{ground}-{i}")
                     .Concat(["whip", "garrocha", "chili", "struggle", "bark-1", "bark-2", "growl", "bone", "hoof-1", "hoof-2", "river", "coin", "glass", "stamp", "rain", "thunder", "harp"])
                     .Concat(Enum.GetValues<AnimalKind>().Select(AnimalPainter.NameOf)))
            _sounds[name] = Load(name);
        foreach (string name in new[] { "river", "rain", "harp" })
            if (_sounds[name] is AudioStreamWav wav)
                (wav.LoopMode, wav.LoopEnd) = (AudioStreamWav.LoopModeEnum.Forward, (int)(wav.GetLength() * wav.MixRate));
        (_river.Stream, _rain.Stream, _thunder.Stream, _harp.Stream) = (_sounds["river"], _sounds["rain"], _sounds["thunder"], _sounds["harp"]);
    }

    /// <summary>The water along the boat.</summary>
    public AudioStreamPlayer River => _river;

    public AudioStreamPlayer Rain => _rain;

    public AudioStreamPlayer Thunder => _thunder;

    /// <param name="how">From 0, when it is dry, to 1.</param>
    public void LetItRain(double how)
    {
        if (how <= 0)
        {
            _rain.Stop();
            return;
        }

        _rain.VolumeDb = Preferences.Loudness(RainLoudness, Wanted.Water) + Mathf.LinearToDb((float)Math.Max(0.01, how));
        if (!_rain.Playing)
            _rain.Play();
    }

    /// <summary>Stops everything that goes on by itself.</summary>
    public void Quiet()
    {
        _harp.Stop();
        _rain.Stop();
        _thunder.Stop();
        _river.Stop();
        _animal.Stop();
        _counting.Stop();
    }

    /// <summary>Lets the water run along the boat that Juan sits in, or along none.</summary>
    public void Run(RidingShown? on)
    {
        bool runs = on is { Kind: RideKind.Boat, StuckFor: <= 0 };
        _river.VolumeDb = Preferences.Loudness(RiverLoudness, Wanted.Water);
        if (runs == _river.Playing)
            return;
        if (runs)
            _river.Play();
        else
            _river.Stop();
    }

    /// <summary>How much one ear gets more than the other.</summary>
    private static float Panning => Wanted.SameInBothEars ? 0 : 1;

    public AudioStream SoundCalled(string name) => _sounds[name];

    public void Play(GameEvent e, Vec2 player, double heading)
    {
        switch (e)
        {
            case AnimalCalls call:
                _animalFades?.Kill();
                _animal.Position = Space.ToGodot(player + Vec2.FromHeading(player.HeadingTo(call.From)) * WhistleDistance, 1.65);
                _animal.VolumeDb = Preferences.Loudness(AnimalLoudness, Wanted.Animals);
                _animal.PanningStrength = Panning;
                Start(_animal, AnimalPainter.NameOf(call.Kind));
                break;
            case WhistleNote note:
                // Nothing covers his whistle: an animal that is still calling stops.
                if (_animal.Playing)
                    HushAnimals();
                _sinceWhistle = 0;
                if (_counting.Playing)
                {
                    _countingFades?.Kill();
                    _countingFades = CreateTween();
                    _countingFades.TweenProperty(_counting, "volume_db", -60, FadeSeconds);
                    _countingFades.TweenCallback(Callable.From(_counting.Stop));
                }

                // When he whistles fast, one note ends as the next begins.
                if (LastWhistle is { Playing: true } before && note.Seconds < 0.4)
                    CreateTween().TweenProperty(before, "volume_db", -60, FadeSeconds);
                LastWhistle = _whistles[_nextWhistle++ % _whistles.Length];
                LastWhistle.Position = Space.ToGodot(player + Vec2.FromHeading(heading + note.Bearing) * WhistleDistance, 1.65);
                LastWhistle.VolumeDb = Preferences.Loudness(Mathf.Lerp(WhistleLeast, WhistleLoudest, (float)note.Loudness), Wanted.Whistle);
                LastWhistle.PanningStrength = Panning;
                Start(LastWhistle, $"whistle-{(Wanted.LowWhistle ? "low-" : "")}{note.Note + 1}");
                break;
            case Core.Thunder:
                _thunder.VolumeDb = Preferences.Loudness(ThunderLoudness, Wanted.Water);
                _thunder.Play();
                break;
            case AnimalsFallSilent:
                HushAnimals();
                break;
            case Footstep step:
                AudioStreamPlayer foot = LastStep = _steps[_nextStep++ % _steps.Length];
                foot.VolumeDb = Preferences.Loudness(StepLoudness, Wanted.Steps);
                foot.Stream = _sounds[step.IsHoof ? $"hoof-{_stepSound++ % 2 + 1}" : $"step-{(step.On == Terrain.Jungle ? "leaves" : "road")}-{_stepSound++ % 4 + 1}"];
                foot.Play();
                break;
            case Struck blow:
                Do(blow.Kind switch { DefenseKind.Whip => "whip", DefenseKind.Garrocha => "garrocha", DefenseKind.Chili => "chili", _ => "struggle" });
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
            case Stumbled or Rustled:
                Do("struggle");
                break;
            case DogsGrowl:
                Do("growl");
                break;
        }
    }

    private void HushAnimals()
    {
        _animalFades?.Kill();
        _animalFades = CreateTween();
        _animalFades.TweenProperty(_animal, "volume_db", -60, AnimalFadeSeconds);
        _animalFades.TweenCallback(Callable.From(_animal.Stop));
    }

    /// <summary>His voice when he counts.</summary>
    public AudioStreamPlayer3D Counting => _counting;

    /// <summary>The last number he has said, as the name of its sound.</summary>
    public string? LastCount { get; private set; }

    /// <summary>Lets time go by. The night has its own, for it can stand still.</summary>
    public void Pass(double dt) => _sinceWhistle += dt;

    /// <summary>One of his bones falls into the bag, and he mutters its number: seven whispered, then seven grunted, on the notes of his whistle.</summary>
    /// <param name="from">Where he sits.</param>
    public void CountBone(int number, Vec2 from, Vec2 player)
    {
        Do("bone");
        // He has one mouth, and nothing may cover his whistle.
        if (_sinceWhistle < WhistlesFor)
            return;
        LastCount = $"count-{((number - 1) / 7 % 2 == 0 ? "whisper" : "grunt")}-{(number - 1) % 7 + 1}";
        _countingFades?.Kill();
        _counting.Position = Space.ToGodot(player + Vec2.FromHeading(player.HeadingTo(from)) * WhistleDistance, 1.3);
        _counting.VolumeDb = Preferences.Loudness(CountLoudness, Wanted.Whistle);
        _counting.PanningStrength = Panning;
        Start(_counting, LastCount);
    }

    /// <summary>Plays one sound, as loud as a blow or a dog.</summary>
    public void Do(string name)
    {
        LastDeed = _deeds[_nextDeed++ % _deeds.Length];
        LastDeed.Stream = _sounds[name];
        LastDeed.VolumeDb = Preferences.Loudness(DeedLoudness, Wanted.Steps);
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
