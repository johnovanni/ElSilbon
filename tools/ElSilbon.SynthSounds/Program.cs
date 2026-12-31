using ElSilbon.Core;

// Makes every sound in the game. Run it from the project folder:
//   dotnet run --project tools/ElSilbon.SynthSounds -- src/ElSilbon.Game/sounds
const int Rate = 44100;
string folder = args.Length > 0 ? args[0] : "src/ElSilbon.Game/sounds";
Directory.CreateDirectory(folder);

// Do, re, mi, fa, sol, la, si.
double[] scale = [523.25, 587.33, 659.25, 698.46, 783.99, 880, 987.77];
for (int i = 0; i < scale.Length; i++)
{
    Save($"whistle-{i + 1}", Whistle(scale[i], new SeededRandom((ulong)(10 + i))));
    Save($"whistle-low-{i + 1}", Whistle(scale[i] / 2, new SeededRandom((ulong)(81 + i))));
}

// He counts to himself on the same seven notes, two octaves lower: whispered, and then grunted.
for (int i = 0; i < scale.Length; i++)
{
    Save($"count-whisper-{i + 1}", Mutter(new SeededRandom((ulong)(90 + i)), scale[i] / 4, i, 0.3, 1));
    Save($"count-grunt-{i + 1}", Mutter(new SeededRandom((ulong)(100 + i)), scale[i] / 4, i, 1, 0.12));
}

for (int i = 1; i <= 4; i++)
{
    Save($"step-road-{i}", Step(new SeededRandom((ulong)(30 + i)), 0.13, 0.10, 0.32));
    Save($"step-leaves-{i}", Step(new SeededRandom((ulong)(40 + i)), 0.26, 0.45, 0.30));
}

Save("whip", Crack(new SeededRandom(60), 0.28, 1));
Save("garrocha", Knock(new SeededRandom(61)));
Save("chili", Puff(new SeededRandom(62)));
Save("struggle", Step(new SeededRandom(63), 0.3, 0.6, 0.4));
Save("bark-1", Bark(new SeededRandom(64), 310));
Save("bark-2", Bark(new SeededRandom(65), 250));
Save("growl", Growl(new SeededRandom(66)));
Save("bone", Bone(new SeededRandom(67)));
Save("hoof-1", Step(new SeededRandom(68), 0.2, 0.12, 0.34));
Save("hoof-2", Step(new SeededRandom(69), 0.2, 0.2, 0.28));
Save("river", River(new SeededRandom(70)));
Save("coin", Chime(0.35, 2100, 3150));
Save("glass", Chime(0.4, 1250, 2080));
Save("stamp", Step(new SeededRandom(72), 0.16, 0.05, 0.45));
Save("rain", Rain(new SeededRandom(79)));
Save("thunder", Thunder(new SeededRandom(80)));
Save("harp", Harp());
Save("animal-toad", Toad());
Save("animal-potoo", Potoo());
Save("animal-pauraque", Pauraque(new SeededRandom(75)));
Save("animal-thickknee", ThickKnee(new SeededRandom(76)));
Save("animal-howler", Howler(new SeededRandom(77)));
Save("animal-chachalaca", Chachalaca(new SeededRandom(78)));

// The animals are made from descriptions of their calls (docs/culture.md), not from recordings.
// A long even trill, like a small motor far away.
static double[] Toad() => Voice(2.6, t => 610 + 12 * Math.Min(1, t), t => Math.Pow(0.5 + 0.5 * Math.Sin(2 * Math.PI * 17 * t), 2) * Math.Min(1, t / 0.3) * Math.Min(1, (2.6 - t) / 0.4), [1, 0.25], 0.5);

// Slow notes that wail and fall, each lower and softer than the one before.
static double[] Potoo()
{
    double[] starts = [0, 1.0, 1.75, 2.35, 2.85], lengths = [0.85, 0.6, 0.48, 0.4, 0.4], pitches = [900, 760, 650, 565, 500];
    int At(double t) => Math.Max(0, Array.FindLastIndex(starts, s => s <= t));
    return Voice(3.3, t => pitches[At(t)] * (1.04 - 0.16 * (t - starts[At(t)]) / lengths[At(t)]),
        t => At(t) is var i && t - starts[i] < lengths[i] ? Math.Sin(Math.PI * (t - starts[i]) / lengths[i]) * (1 - 0.13 * i) : 0, [1, 0.12], 0.55);
}

// Two soft clucks and a rough whistle that goes up and comes down.
static double[] Pauraque(SeededRandom random)
{
    double[] sound = Voice(1.5, t => t < 0.6 ? 900 : 1150 + 1000 * Math.Sin(Math.PI * Math.Clamp((t - 0.6) / 0.85, 0, 1)),
        t => t is < 0.09 or (> 0.25 and < 0.34) ? 0.35 : t is > 0.6 and < 1.45 ? Math.Sin(Math.PI * (t - 0.6) / 0.85) * (0.75 + 0.25 * Math.Sin(2 * Math.PI * 55 * t)) : 0, [1, 0.2, 0.08], 0.5);
    return Roughen(sound, random, 0.15, 0.5);
}

// A fast loud cackle that rises and dies away.
static double[] ThickKnee(SeededRandom random)
{
    double[] sound = Voice(2.3, t => 1000 + 330 * Math.Sin(Math.PI * t / 2.3) - 500 * (t * 7.5 % 1) * 0.35,
        t => Math.Pow(Math.Max(0, Math.Sin(Math.PI * Math.Min(1, t * 7.5 % 1 / 0.7))), 0.7) * Math.Sin(Math.PI * Math.Min(1, (t + 0.25) / 2.55)), [1, 0.5, 0.3], 0.5);
    return Roughen(sound, random, 0.25, 0.5);
}

// A deep roar that swells and sinks.
static double[] Howler(SeededRandom random)
{
    double[] sound = Voice(3.4, t => 150 + 55 * Math.Sin(Math.PI * t / 3.4) + 6 * Math.Sin(2 * Math.PI * 9 * t),
        t => Math.Pow(Math.Sin(Math.PI * t / 3.4), 1.3) * (0.8 + 0.2 * Math.Sin(2 * Math.PI * 31 * t)), [0.7, 1, 0.9, 0.7, 0.5, 0.3], 0.5);
    return Roughen(sound, random, 0.9, 0.55);
}

// Gua-cha-ra-ca, gua-cha-ra-ca: a low hoarse voice, and a higher one that answers.
static double[] Chachalaca(SeededRandom random)
{
    double[] sound = Voice(2.7, t => ((int)(t / 0.68) % 2 == 0 ? 430 : 640) * (1 + 0.16 * Math.Sin(Math.PI * (t / 0.17 % 1))),
        t => Math.Pow(Math.Max(0, Math.Sin(Math.PI * Math.Min(1, t / 0.17 % 1 / 0.8))), 0.6) * Math.Min(1, (2.7 - t) / 0.2), [0.7, 1, 0.8, 0.55, 0.35], 0.5);
    return Roughen(sound, random, 0.5, 0.5);
}

// A tone with overtones, whose pitch and strength follow the time.
static double[] Voice(double seconds, Func<double, double> pitch, Func<double, double> strength, double[] overtones, double peak)
{
    var sound = new double[(int)(seconds * Rate)];
    double phase = 0, level = 0;
    for (int i = 0; i < sound.Length; i++)
    {
        double t = i / (double)Rate;
        phase += 2 * Math.PI * pitch(t) / Rate;
        // Nothing starts or stops with a click.
        level += 0.01 * (strength(t) * Math.Min(1, (seconds - t) / 0.03) - level);
        for (int k = 0; k < overtones.Length; k++)
            sound[i] += level * overtones[k] * Math.Sin((k + 1) * phase);
    }

    return Level(sound, peak);
}

// Hoarseness: noise that is as strong as the voice is at that moment.
static double[] Roughen(double[] sound, SeededRandom random, double much, double peak)
{
    double noise = 0, level = 0;
    for (int i = 0; i < sound.Length; i++)
    {
        noise += 0.2 * (random.Range(-1, 1) - noise);
        level += 0.004 * (Math.Abs(sound[i]) - level);
        sound[i] *= 1 + much * 2 * noise;
        sound[i] += much * 1.5 * noise * level;
    }

    return Level(sound, peak);
}

// A short swish and then a snap, or nine small ones.
static double[] Crack(SeededRandom random, double seconds, int tails)
{
    var sound = new double[(int)(seconds * Rate)];
    double air = 0;
    double[] snaps = [.. Enumerable.Range(0, tails).Select(i => 0.12 + i * 0.014 * random.Range(0.6, 1.4))];
    for (int i = 0; i < sound.Length; i++)
    {
        double t = i / (double)Rate, noise = random.Range(-1, 1);
        air += 0.12 * (noise - air);
        sound[i] = air * 1.2 * Math.Exp(-Math.Pow((t - 0.09) / 0.035, 2));
        foreach (double at in snaps)
            if (t >= at)
                sound[i] += noise * Math.Exp(-(t - at) / 0.012) / Math.Sqrt(tails);
        sound[i] *= Math.Min(1, (seconds - t) / 0.03);
    }

    return Level(sound, 0.5);
}

static double[] Puff(SeededRandom random)
{
    var sound = new double[(int)(0.35 * Rate)];
    double soft = 0;
    for (int i = 0; i < sound.Length; i++)
    {
        double t = i / (double)Rate;
        soft += 0.2 * (random.Range(-1, 1) - soft);
        sound[i] = soft * Math.Min(1, t / 0.03) * Math.Exp(-t / 0.08) * Math.Min(1, (0.35 - t) / 0.03);
    }

    return Level(sound, 0.4);
}

// A falling buzz, with breath in it.
static double[] Bark(SeededRandom random, double pitch)
{
    var sound = new double[(int)(0.22 * Rate)];
    double phase = 0, breath = 0;
    for (int i = 0; i < sound.Length; i++)
    {
        double t = i / (double)Rate;
        phase += 2 * Math.PI * pitch * (1.25 - 1.6 * t) / Rate;
        breath += 0.3 * (random.Range(-1, 1) - breath);
        double voice = Math.Sin(phase) + 0.6 * Math.Sin(2 * phase) + 0.45 * Math.Sin(3 * phase) + 0.25 * Math.Sin(5 * phase);
        sound[i] = (voice + 0.9 * breath) * Math.Min(1, t / 0.012) * Math.Exp(-t / 0.07) * Math.Min(1, (0.22 - t) / 0.03);
    }

    return Level(sound, 0.5);
}

// A low rumble that comes and goes about 24 times a second.
static double[] Growl(SeededRandom random)
{
    var sound = new double[(int)(0.9 * Rate)];
    double phase = 0, breath = 0;
    for (int i = 0; i < sound.Length; i++)
    {
        double t = i / (double)Rate;
        phase += 2 * Math.PI * (105 + 8 * Math.Sin(7 * t)) / Rate;
        breath += 0.08 * (random.Range(-1, 1) - breath);
        double voice = Math.Sin(phase) + 0.7 * Math.Sin(2 * phase) + 0.5 * Math.Sin(3 * phase) + 0.35 * Math.Sin(4 * phase);
        sound[i] = (voice + 4 * breath) * (0.6 + 0.4 * Math.Sin(2 * Math.PI * 24 * t)) * Math.Min(1, t / 0.12) * Math.Min(1, (0.9 - t) / 0.25);
    }

    return Level(sound, 0.4);
}

// Water along a wooden boat: soft noise that rises and falls, and small laps. Its end goes over into its beginning.
static double[] River(SeededRandom random)
{
    const double seconds = 6, over = 0.8;
    int length = (int)(seconds * Rate), extra = (int)(over * Rate);
    var raw = new double[length + extra];
    double low = 0, lower = 0;
    for (int i = 0; i < raw.Length; i++)
    {
        double t = i / (double)Rate;
        low += 0.09 * (random.Range(-1, 1) - low);
        lower += 0.012 * (low - lower);
        double lap = Math.Pow(Math.Max(0, Math.Sin(2 * Math.PI * t * 0.5)), 6) + 0.6 * Math.Pow(Math.Max(0, Math.Sin(2 * Math.PI * t / 3 + 1)), 8);
        raw[i] = (low - lower) * (0.5 + 1.1 * lap);
    }

    var sound = new double[length];
    for (int i = 0; i < length; i++)
    {
        double into = Math.Min(1, i / (double)extra);
        sound[i] = raw[i] * Math.Sqrt(into) + (i < extra ? raw[length + i] * Math.Sqrt(1 - into) : 0);
    }

    return Level(sound, 0.35);
}

// Rain on leaves: an even hiss with drops in it. Its end goes over into its beginning.
static double[] Rain(SeededRandom random)
{
    const double seconds = 7, over = 1;
    int length = (int)(seconds * Rate), extra = (int)(over * Rate);
    var raw = new double[length + extra];
    double soft = 0, low = 0, drop = 0, tone = 0, phase = 0;
    for (int i = 0; i < raw.Length; i++)
    {
        soft += 0.35 * (random.Range(-1, 1) - soft);
        low += 0.03 * (soft - low);
        if (random.NextDouble() < 70.0 / Rate)
            (drop, tone) = (random.Range(0.3, 1), random.Range(900, 2600));
        drop *= 0.9965;
        phase += 2 * Math.PI * tone / Rate;
        raw[i] = 0.8 * (soft - low) + 0.35 * drop * Math.Sin(phase);
    }

    var sound = new double[length];
    for (int i = 0; i < length; i++)
    {
        double into = Math.Min(1, i / (double)extra);
        sound[i] = raw[i] * Math.Sqrt(into) + (i < extra ? raw[length + i] * Math.Sqrt(1 - into) : 0);
    }

    return Level(sound, 0.4);
}

// Thunder far away: it begins softly, rolls three times and dies. No crack, to frighten nobody.
static double[] Thunder(SeededRandom random)
{
    const double seconds = 4.6;
    var sound = new double[(int)(seconds * Rate)];
    double low = 0, lower = 0, slow = 0;
    for (int i = 0; i < sound.Length; i++)
    {
        double t = i / (double)Rate;
        low += 0.045 * (random.Range(-1, 1) - low);
        lower += 0.03 * (low - lower);
        slow += 0.0006 * (random.Range(-1, 1) - slow);
        double rolls = Math.Exp(-Math.Pow((t - 0.7) / 0.45, 2)) + 0.75 * Math.Exp(-Math.Pow((t - 1.9) / 0.6, 2)) + 0.45 * Math.Exp(-Math.Pow((t - 3.1) / 0.7, 2));
        sound[i] = lower * rolls * (1 + 14 * slow) * Math.Min(1, t / 0.2) * Math.Min(1, (seconds - t) / 0.6);
    }

    return Level(sound, 0.6);
}

// A small harp plays the list in HarpTune. What still sounds at the end goes on at the beginning, so it can be played round and round.
static double[] Harp()
{
    var sound = new double[(int)Math.Round(HarpTune.Seconds * Rate)];
    void Pluck((double At, int Pitch) note, double strength)
    {
        double pitch = HarpTune.Hertz(note.Pitch);
        int from = (int)(note.At * Rate), length = (int)(2.2 * Rate);
        for (int i = 0; i < length; i++)
        {
            double t = i / (double)Rate, tone = 0;
            // The high overtones of a gut string are gone first.
            for (int k = 1; k <= 7 && k * pitch < 9000; k++)
                tone += Math.Sin(2 * Math.PI * k * pitch * t) * Math.Exp(-t * (1.6 + pitch / 500) * (0.6 + 0.5 * k)) / Math.Pow(k, 1.1);
            sound[(from + i) % sound.Length] += strength * tone * Math.Min(1, t / 0.003) * Math.Min(1, (2.2 - t) / 0.2);
        }
    }

    foreach ((double At, int Pitch) note in HarpTune.Melody)
        Pluck(note, 1);
    foreach ((double At, int Pitch) note in HarpTune.Bass)
        Pluck(note, note.Pitch < 48 ? 0.8 : 0.3);
    return Level(sound, 0.5);
}

// A mouth that says no words: a rough throat and breath, shaped by the vowels of uno, dos, tres, cuatro, cinco, seis and siete.
static double[] Mutter(SeededRandom random, double pitch, int number, double throat, double breath)
{
    const double seconds = 0.5;
    (double, double, double)[] u = [(340, 800, 2300)], o = [(480, 900, 2400)], a = [(720, 1250, 2500)], e = [(460, 1800, 2500)], i = [(310, 2150, 2800)];
    ((double, double, double)[] From, (double, double, double)[] To) = number switch { 0 => (u, o), 1 => (o, o), 2 => (e, e), 3 => (a, o), 4 => (i, o), 5 => (e, i), _ => (i, e) };
    var sound = new double[(int)(seconds * Rate)];
    var before = new double[3, 2];
    double phase = 0, hiss = 0;
    for (int n = 0; n < sound.Length; n++)
    {
        double t = n / (double)Rate, noise = random.Range(-1, 1);
        // It leans into the note, and lets it sink at the end.
        phase += pitch * (1 - 0.06 * Math.Exp(-t / 0.03) - 0.10 * Math.Pow(Math.Max(0, t - 0.39) / 0.11, 2)) / Rate;
        double voice = 0;
        for (int k = 1; k * pitch < 3500; k++)
            voice += Math.Sin(2 * Math.PI * k * phase) / k;
        // Every second swing is weaker, as in a hoarse voice, but not so much that the note is lost.
        voice *= 1 + 0.10 * Math.Sin(Math.PI * phase) + 0.12 * noise;
        hiss += 0.6 * (noise - hiss);
        double source = throat * voice + breath * hiss * 2.2, turn = Math.Clamp((t - 0.17) / 0.12, 0, 1), said = 0;
        (double, double, double) x = From[0], y = To[0];
        double[] tones = [x.Item1 + (y.Item1 - x.Item1) * turn, x.Item2 + (y.Item2 - x.Item2) * turn, x.Item3 + (y.Item3 - x.Item3) * turn];
        double[] strong = [1, 0.7, 0.35], wide = [90, 130, 200];
        for (int f = 0; f < 3; f++)
        {
            double keeps = Math.Exp(-Math.PI * wide[f] / Rate), now = (1 - keeps) * source + 2 * keeps * Math.Cos(2 * Math.PI * tones[f] / Rate) * before[f, 0] - keeps * keeps * before[f, 1];
            (before[f, 1], before[f, 0]) = (before[f, 0], now);
            said += strong[f] * now;
        }

        // Some numbers have two beats.
        double beat = number is 0 or 3 or 4 or 6 ? 1 - 0.45 * Math.Exp(-Math.Pow((t - 0.22) / 0.03, 2)) : 1;
        sound[n] = said * beat * Math.Min(1, t / 0.035) * Math.Pow(Math.Min(1, (seconds - t) / 0.14), 1.5);
    }

    return Level(sound, 0.7);
}

// Two clear tones that fade.
static double[] Chime(double seconds, double low, double high)
{
    var sound = new double[(int)(seconds * Rate)];
    for (int i = 0; i < sound.Length; i++)
    {
        double t = i / (double)Rate;
        sound[i] = Math.Min(1, t / 0.002) * Math.Exp(-t / 0.09) * (Math.Sin(2 * Math.PI * low * t) + 0.6 * Math.Sin(2 * Math.PI * high * t)) * Math.Min(1, (seconds - t) / 0.03);
    }

    return Level(sound, 0.3);
}

// A hard pole on something that gives: wood first, and then a thud.
static double[] Knock(SeededRandom random)
{
    var sound = new double[(int)(0.28 * Rate)];
    double low = 0;
    for (int i = 0; i < sound.Length; i++)
    {
        double t = i / (double)Rate;
        low += 0.05 * (random.Range(-1, 1) - low);
        sound[i] = (Math.Sin(2 * Math.PI * 410 * t) * Math.Exp(-t / 0.022) + 5 * low * Math.Exp(-t / 0.06)) * Math.Min(1, t / 0.001) * Math.Min(1, (0.28 - t) / 0.03);
    }

    return Level(sound, 0.5);
}

// A dry knock.
static double[] Bone(SeededRandom random)
{
    var sound = new double[(int)(0.12 * Rate)];
    for (int i = 0; i < sound.Length; i++)
    {
        double t = i / (double)Rate;
        sound[i] = (Math.Sin(2 * Math.PI * 900 * t) + 0.6 * Math.Sin(2 * Math.PI * 1730 * t) + 0.2 * random.Range(-1, 1)) * Math.Exp(-t / 0.016) * Math.Min(1, (0.12 - t) / 0.02);
    }

    return Level(sound, 0.4);
}

// A breathy human whistle: nearly a pure tone, sliding up into each note, with a slow waver.
static double[] Whistle(double pitch, SeededRandom random)
{
    var sound = new double[(int)(0.45 * Rate)];
    double phase = 0, breath = 0;
    for (int i = 0; i < sound.Length; i++)
    {
        double t = i / (double)Rate;
        double slide = 1 - 0.035 * Math.Exp(-t / 0.02), waver = 1 + 0.004 * Math.Sin(2 * Math.PI * 5 * t);
        phase += 2 * Math.PI * pitch * slide * waver / Rate;
        breath += 0.25 * (random.Range(-1, 1) - breath);
        double shape = Math.Min(1, t / 0.05) * Math.Min(1, (0.45 - t) / 0.11);
        sound[i] = shape * (Math.Sin(phase) + 0.07 * Math.Sin(2 * phase) + 0.10 * breath);
    }

    return Level(sound, 0.7);
}

// A soft thump with grit or leaves in it.
static double[] Step(SeededRandom random, double seconds, double rustle, double peak)
{
    var sound = new double[(int)(seconds * Rate)];
    double low = 0, high = 0;
    for (int i = 0; i < sound.Length; i++)
    {
        double t = i / (double)Rate, noise = random.Range(-1, 1);
        low += 0.02 * (noise - low);
        high = 0.6 * high + 0.4 * noise;
        double thump = Math.Exp(-t / 0.025) * (low * 9 + 0.5 * Math.Sin(2 * Math.PI * 85 * t));
        double leaves = rustle * high * Math.Exp(-Math.Pow((t - seconds * 0.35) / (seconds * 0.22), 2)) * (0.5 + 0.5 * random.NextDouble());
        sound[i] = Math.Min(1, t / 0.004) * Math.Min(1, (seconds - t) / 0.02) * (thump + leaves);
    }

    return Level(sound, peak);
}

static double[] Level(double[] sound, double peak)
{
    double most = sound.Max(Math.Abs);
    return [.. sound.Select(x => x * peak / most)];
}

void Save(string name, double[] sound)
{
    using var file = new BinaryWriter(File.Create(Path.Combine(folder, name + ".wav")));
    int bytes = sound.Length * 2;
    file.Write("RIFF"u8);
    file.Write(36 + bytes);
    file.Write("WAVEfmt "u8);
    file.Write(16);
    file.Write((short)1);
    file.Write((short)1);
    file.Write(Rate);
    file.Write(Rate * 2);
    file.Write((short)2);
    file.Write((short)16);
    file.Write("data"u8);
    file.Write(bytes);
    foreach (double x in sound)
        file.Write((short)(x * 32767));
}
