namespace ElSilbon.Core;

/// <summary>The night grows a little darker as he comes near (the owner's wish, 2026-12-28).</summary>
public static class Darkening
{
    /// <returns>How much of the moonlight is left: 1 is all of it.</returns>
    public static double Of(double distance, GameBalance balance) 
    {
        double near = Math.Clamp((balance.DarkensFrom - distance) / (balance.DarkensFrom - balance.DarkestAt), 0, 1);
        return 1 - (1 - balance.DarkestLight) * near * near * (3 - 2 * near);
    }
}
