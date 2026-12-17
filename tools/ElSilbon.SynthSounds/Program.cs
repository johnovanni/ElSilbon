using ElSilbon.Core;

// Makes every sound in the game. Run it from the project folder:
//   dotnet run --project tools/ElSilbon.SynthSounds -- src/ElSilbon.Game/sounds
const int Rate = 44100;
string folder = args.Length > 0 ? args[0] : "src/ElSilbon.Game/sounds";
Directory.CreateDirectory(folder);

// Do, re, mi, fa, sol, la, si.
double[] scale = [523.25, 587.33, 659.25, 698.46, 783.99, 880, 987.77];
for (int i = 0; i < scale.Length; i++)
    Save($"whistle-{i + 1}", Whistle(scale[i], new SeededRandom((ulong)(10 + i))));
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
