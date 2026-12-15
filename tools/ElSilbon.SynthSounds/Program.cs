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
