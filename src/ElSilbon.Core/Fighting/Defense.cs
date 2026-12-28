namespace ElSilbon.Core;

public enum DefenseKind { Struggle, Whip, Garrocha, Chili }

/// <summary>One way to fight him.</summary>
public abstract class Defense
{
    public abstract DefenseKind Kind { get; }

    /// <summary>In the open, until Juan can do the next thing. In a fight his hands set the pace.</summary>
    public virtual double Seconds => 0;

    /// <summary>What it takes from his grip.</summary>
    public abstract double Grip { get; }

    /// <summary>What it takes from his courage.</summary>
    public abstract double Courage { get; }

    /// <summary>The same, when it is used from a distance.</summary>
    public virtual double OpenCourage => Courage;

    /// <summary>How far away it works, in meters. Null: only while he holds Juan.</summary>
    public virtual double? Reach => null;

    /// <summary>How far it pushes him back in the open, and how long that takes. Null: not at all.</summary>
    public virtual (double Meters, double Seconds)? PushesBack => null;

    /// <summary>For how long he can't see.</summary>
    public virtual double Blinds => 0;

    /// <summary>Uses some of it up.</summary>
    /// <returns>Words, if there is something to say about it.</returns>
    public virtual string? Spend(Belongings have) => null;
}

public sealed class Struggle(GameBalance b) : Defense
{
    public override DefenseKind Kind => DefenseKind.Struggle;

    public override double Grip => b.StruggleGrip;

    public override double Courage => b.StruggleCourage;
}

public sealed class Whip(GameBalance b) : Defense
{
    public override DefenseKind Kind => DefenseKind.Whip;

    public override double Seconds => b.WhipSeconds;

    public override double Grip => b.WhipGrip;

    public override double Courage => b.WhipCourage;

    public override double OpenCourage => b.WhipOpenCourage;

    public override double? Reach => b.WhipReach;
}

/// <summary>The long pole with which plainsmen turn cattle. It keeps him farther off than a whip does, until it splinters.</summary>
public sealed class Garrocha(GameBalance b) : Defense
{
    public override DefenseKind Kind => DefenseKind.Garrocha;

    public override double Grip => b.GarrochaGrip;

    public override double Courage => b.GarrochaCourage;

    public override double OpenCourage => b.GarrochaOpenCourage;

    public override double? Reach => b.GarrochaReach;

    public override double Seconds => b.GarrochaSeconds;

    public override (double Meters, double Seconds)? PushesBack => (b.GarrochaPush, b.GarrochaPushSeconds);

    public override string? Spend(Belongings have) => have.WearGarrocha() ? "THE GARROCHA HAS SPLINTERED" : null;
}

public sealed class Chili(GameBalance b) : Defense
{
    public override DefenseKind Kind => DefenseKind.Chili;

    public override double Seconds => b.ChiliSeconds;

    public override double Grip => b.ChiliGrip;

    public override double Courage => b.ChiliCourage;

    public override double? Reach => b.ChiliReach;

    public override double Blinds => b.BlindSeconds;

    public override string? Spend(Belongings have)
    {
        have.SpendChili();
        return null;
    }
}
