namespace ElSilbon.Core;

public enum DefenseKind { Struggle, Whip, CatONineTails, Chili }

/// <summary>One way to fight him.</summary>
public abstract class Defense
{
    public abstract DefenseKind Kind { get; }

    /// <summary>Until Juan can do the next thing.</summary>
    public abstract double Seconds { get; }

    /// <summary>What it takes from his grip.</summary>
    public abstract double Grip { get; }

    /// <summary>What it takes from his courage.</summary>
    public abstract double Courage { get; }

    /// <summary>How far away it works, in meters. Null: only while he holds Juan.</summary>
    public virtual double? Reach => null;

    /// <summary>Whether it counts double in the ring.</summary>
    public virtual bool IsTimed => false;

    /// <summary>Uses some of it up.</summary>
    /// <returns>Words, if there is something to say about it.</returns>
    public virtual string? Spend(Belongings have) => null;
}

public sealed class Struggle(GameBalance b) : Defense
{
    public override DefenseKind Kind => DefenseKind.Struggle;

    public override double Seconds => b.StruggleSeconds;

    public override double Grip => b.StruggleGrip;

    public override double Courage => b.StruggleCourage;
}

public sealed class Whip(GameBalance b) : Defense
{
    public override DefenseKind Kind => DefenseKind.Whip;

    public override double Seconds => b.WhipSeconds;

    public override double Grip => b.WhipGrip;

    public override double Courage => b.WhipCourage;

    public override double? Reach => b.WhipReach;

    public override bool IsTimed => true;
}

public sealed class CatONineTails(GameBalance b) : Defense
{
    public override DefenseKind Kind => DefenseKind.CatONineTails;

    public override double Seconds => b.CatSeconds;

    public override double Grip => b.CatGrip;

    public override double Courage => b.CatCourage;

    public override string? Spend(Belongings have) => have.WearCatONineTails() ? "THE CAT-O'-NINE-TAILS IS WORN OUT" : null;
}

public sealed class Chili(GameBalance b) : Defense
{
    public override DefenseKind Kind => DefenseKind.Chili;

    public override double Seconds => b.ChiliSeconds;

    public override double Grip => b.ChiliGrip;

    public override double Courage => b.ChiliCourage;

    public override double? Reach => b.ChiliReach;

    public override string? Spend(Belongings have)
    {
        have.SpendChili();
        return null;
    }
}
