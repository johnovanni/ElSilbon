namespace ElSilbon.Core;

/// <summary>Comes straight at the player, faster and faster.</summary>
internal sealed class Hunting(double alreadyHunted) : SilbonState
{
    private double _hunted = alreadyHunted;

    public override SilbonStateKind Kind => SilbonStateKind.Hunting;

    public override SilbonState Step(Silbon him, SilbonSenses senses, double dt)
    {
        GameBalance b = him.Balance;
        double distance = him.DistanceTo(senses);
        if (senses.InVillage || senses.OnWater || senses.Escorted)
            return new Withdrawing(him);
        if (senses.Hidden)
            return new Searching(_hunted);
        if (distance > him.HuntDistance(senses) + b.GiveUpExtra)
            return new Stalking();
        double speed = Math.Min(b.HuntMost, b.HuntStart + b.HuntGain * _hunted) * (1 + b.HisSpeedMore * senses.Drunk);
        if (him.World.TerrainAt(him.Position) is Terrain.Jungle or Terrain.ThickJungle)
            speed *= b.JungleSpeedFactor;
        him.Go(senses.Player, speed, dt);
        _hunted += dt;
        return this;
    }
}
