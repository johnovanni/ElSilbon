namespace ElSilbon.Game.Views;

/// <summary>What drink does to the eyes. Only the scene is blurred, never words or signs. It changes evenly.</summary>
/// <param name="Far">How soft distant things are, from 0 to 1.</param>
/// <param name="Soft">How soft everything is, from 0 to 1.</param>
/// <param name="Halo">How far the moon and the lamps shine, from 0 to 1.</param>
/// <param name="Double">How strong the second picture is, from 0 to 1.</param>
public readonly record struct Haze(float Far, float Soft, float Halo, float Double)
{
    public const double FarFrom = 30, SoftFrom = 50, DoubleFrom = 70;

    // How much is left for somebody who asked for less.
    private const float LessSway = 0.2f, LessBlur = 0.3f;

    /// <summary>For somebody whom blur makes unwell.</summary>
    public Haze Less() => new(Far * LessBlur, Soft * LessBlur, Halo, Double * LessBlur);

    public static Haze Of(double drunk) => new(
        // When everything is soft, blurring what is far away would only cost time.
        drunk >= SoftFrom + 6 ? 0 : Part(drunk, FarFrom, SoftFrom), Part(drunk, SoftFrom, DoubleFrom), Part(drunk, SoftFrom - 10, DoubleFrom), Part(drunk, DoubleFrom, DoubleFrom + 15));

    /// <summary>How the head swims: turned and tilted, in radians. Slowly, and never fast enough to make anyone dizzy at a desk.</summary>
    public static (double Turn, double Tilt) Sway(double drunk, double seconds, bool isLess = false)
    {
        double much = Math.Clamp((drunk - 10) / 90, 0, 1) * (isLess ? LessSway : 1);
        return (much * 0.035 * Math.Sin(seconds * 0.43), much * 0.075 * Math.Sin(seconds * 0.61));
    }

    private static float Part(double drunk, double from, double to) => (float)Math.Clamp((drunk - from) / (to - from), 0, 1);
}
