namespace ElSilbon.Core;

public enum VillageChoice { Dance, Verses, Cup, Hammock, Eat, Chili, Whip, Arepa, Walk, RideOn, Horse, Mule, Boat }

/// <summary>What has happened in one village. It is remembered when Juan comes back.</summary>
public sealed class VillagePast
{
    /// <summary>The host has offered the first cup.</summary>
    public bool WasWelcomed { get; internal set; }

    public int Cups { get; internal set; }

    public bool HasDanced { get; internal set; }

    public bool HasSung { get; internal set; }

    /// <summary>Juan has eaten here, and a cup is only half as strong.</summary>
    public bool HasEaten { get; internal set; }

    internal PastSave Save() => new(WasWelcomed, Cups, HasDanced, HasSung, HasEaten);

    internal static VillagePast From(PastSave save) =>
        new() { WasWelcomed = save.WasWelcomed, Cups = save.Cups, HasDanced = save.HasDanced, HasSung = save.HasSung, HasEaten = save.HasEaten };
}

/// <summary>One thing to do in a village: what it costs, what it gives, and why it can't be had.</summary>
public abstract class VillageActivity(VillageStop at)
{
    protected VillageStop At => at;

    protected Game Game => at.Game;

    protected GameBalance Balance => at.Game.Balance;

    public abstract VillageChoice Kind { get; }

    public abstract string Name { get; }

    /// <summary>Minutes of the night for somebody who is sober.</summary>
    protected virtual int SoberMinutes => 0;

    /// <summary>Minutes of the night. A drunk man takes longer for everything.</summary>
    public virtual int Minutes => (int)Math.Round(SoberMinutes * Game.Drink.TimeFactor, MidpointRounding.AwayFromZero);

    /// <summary>Reales.</summary>
    public virtual int Price => 0;

    /// <summary>What it is good for, in a few words.</summary>
    public abstract string Gives { get; }

    /// <summary>Points for taking part that it can give.</summary>
    public virtual int Points => 0;

    /// <summary>How much drunker it makes Juan.</summary>
    public virtual double Drunk => 0;

    /// <summary>What stands in the way, apart from money. Null if nothing does.</summary>
    protected virtual string? Obstacle => null;

    /// <summary>Nobody helps a man into the saddle who can't stand.</summary>
    protected string? TooDrunk => Game.Drink.MayFall ? "TOO DRUNK TO RIDE. SLEEP FIRST" : null;

    /// <summary>Juan goes on with it, and the night is saved first.</summary>
    public virtual bool IsLeaving => false;

    /// <summary>Why it can't be had now, or null.</summary>
    public string? WhyNot => Obstacle ?? (Price > Game.Belongings.Money ? $"YOU HAVE ONLY {Game.Belongings.Money} REALES" : null);

    /// <summary>It is paid for, and its time has passed.</summary>
    /// <returns>What to say.</returns>
    internal abstract string Do();
}

public sealed class DanceJoropo(VillageStop at) : VillageActivity(at)
{
    public override VillageChoice Kind => VillageChoice.Dance;

    public override string Name => "DANCE THE JOROPO";

    protected override int SoberMinutes => Balance.DanceMinutes;

    public override int Points => Balance.DancePoints * Balance.DanceSteps;

    public override string Gives => $"up to +{Points}, and friends among musicians";

    protected override string? Obstacle => At.Past.HasDanced ? "YOU HAVE DANCED HERE ALREADY" : null;

    internal override string Do()
    {
        At.Past.HasDanced = true;
        At.StartDance();
        return "";
    }
}

public sealed class SingVerses(VillageStop at) : VillageActivity(at)
{
    public override VillageChoice Kind => VillageChoice.Verses;

    public override string Name => "ANSWER THE SINGER'S VERSES";

    protected override int SoberMinutes => Balance.VerseMinutes;

    public override int Points => Balance.VersePoints * Balance.VerseRounds;

    public override string Gives => $"up to +{Points} points";

    protected override string? Obstacle => At.Past.HasSung ? "THE SINGER HAS HEARD YOU ALREADY" : null;

    internal override string Do()
    {
        At.Past.HasSung = true;
        At.StartVerses(false);
        return "";
    }
}

/// <summary>It gives nothing. That is the point of the story.</summary>
public sealed class AnotherCup(VillageStop at) : VillageActivity(at)
{
    public override VillageChoice Kind => VillageChoice.Cup;

    public override string Name => At.Past.Cups == 0 ? "ASK FOR A CUP" : "ONE MORE CUP";

    protected override int SoberMinutes => Balance.CupMinutes;

    public override double Drunk => Balance.CupStrength * (At.Past.HasEaten ? Balance.FedCupFactor : 1);

    public override string Gives => "strong spirits, and nothing else";

    protected override string? Obstacle => Game.Drink.IsTooMuch ? "\"ENOUGH, JUAN.\" THERE IS A HAMMOCK" : null;

    internal override string Do() => At.DrinkCup();
}

public sealed class RestInHammock(VillageStop at) : VillageActivity(at)
{
    public override VillageChoice Kind => VillageChoice.Hammock;

    public override string Name => "SLEEP IN A HAMMOCK";

    // Nobody sleeps slowly.
    public override int Minutes => Balance.HammockMinutes;

    public override string Gives => $"only time makes you sober: -{Balance.HammockMinutes / Balance.MinutesPerDrunkPoint:0}";

    protected override string? Obstacle => Game.Drink.Level <= 0 ? "YOU ARE SOBER AND AWAKE" : null;

    internal override string Do() => Game.Drink.Level <= 0 ? "YOU WAKE WITH A CLEAR HEAD" : $"YOU WAKE AT {Game.Clock.Text}, A LITTLE CLEARER";
}

public sealed class Eat(VillageStop at) : VillageActivity(at)
{
    public override VillageChoice Kind => VillageChoice.Eat;

    public override string Name => "EAT WITH THE FAMILY";

    protected override int SoberMinutes => Balance.EatMinutes;

    public override int Price => Balance.EatPrice;

    public override string Gives => "a cup is only half as strong here";

    protected override string? Obstacle => At.Past.HasEaten ? "YOU HAVE EATEN HERE" : null;

    internal override string Do()
    {
        At.Past.HasEaten = true;
        return "CORN BREAD, CHEESE AND COFFEE. A CUP IS HALF AS STRONG NOW";
    }
}

public sealed class BuyChili(VillageStop at) : VillageActivity(at)
{
    public override VillageChoice Kind => VillageChoice.Chili;

    public override string Name => "CHILI";

    public override int Price => Balance.ChiliPrice;

    public override string Gives => $"blinds him. You have {Game.Belongings.Chili} of {Balance.ChiliMost}";

    protected override string? Obstacle => Game.Belongings.Chili >= Balance.ChiliMost ? $"YOU CAN'T CARRY MORE THAN {Balance.ChiliMost} CHILI" : null;

    internal override string Do()
    {
        Game.Belongings.AddChili(1);
        return $"YOU HAVE {Game.Belongings.Chili} CHILI";
    }
}

public sealed class BuyWhip(VillageStop at) : VillageActivity(at)
{
    public override VillageChoice Kind => VillageChoice.Whip;

    public override string Name => "WHIP";

    public override int Price => Balance.WhipPrice;

    public override string Gives => "to strike his hands away";

    protected override string? Obstacle => Game.Belongings.HasWhip ? "YOU HAVE A WHIP" : null;

    internal override string Do()
    {
        Game.Belongings.AddWhip();
        return "THE WHIP IS YOURS";
    }
}

public sealed class BuyArepa(VillageStop at) : VillageActivity(at)
{
    public override VillageChoice Kind => VillageChoice.Arepa;

    public override string Name => "AREPA (corn cake)";

    public override int Price => Balance.ArepaPrice;

    public override string Gives => $"makes a dog your friend. You have {Game.Belongings.Arepas}";

    internal override string Do()
    {
        Game.Belongings.AddArepas(1);
        return $"AREPAS: {Game.Belongings.Arepas}";
    }
}

public sealed class WalkOn(VillageStop at) : VillageActivity(at)
{
    public override VillageChoice Kind => VillageChoice.Walk;

    public override bool IsLeaving => true;

    public override string Name => "WALK ON";

    public override string Gives => At.IsLastStretch ? "the last stretch, to your own door" : $"to {At.Next.Name}";

    internal override string Do()
    {
        Game.GetOff();
        At.Leave();
        return "";
    }
}

/// <summary>Juan came on it and goes on with it.</summary>
public sealed class RideOn(VillageStop at) : VillageActivity(at)
{
    public override VillageChoice Kind => VillageChoice.RideOn;

    public override bool IsLeaving => true;

    public override string Name => Game.Rides.Current is Horse ? "RIDE ON, BY HORSE" : "RIDE ON, BY MULE";

    public override string Gives => "it is still with you";

    protected override string? Obstacle => Game.Rides.Current is null ? "YOU CAME ON FOOT" : TooDrunk;

    internal override string Do()
    {
        At.Leave();
        return "";
    }
}

public sealed class TakeHorse(VillageStop at) : VillageActivity(at)
{
    public override VillageChoice Kind => VillageChoice.Horse;

    public override bool IsLeaving => true;

    public override string Name => "A NEIGHBOR'S HORSE";

    public override string Gives => "fastest. It feels him coming. One stretch";

    protected override string? Obstacle => Game.Rides.HorseAt(At.Index) is null ? "NO HORSE TO SPARE HERE" : TooDrunk;

    internal override string Do()
    {
        Horse horse = Game.Rides.HorseAt(At.Index)!;
        Game.GetOff();
        Game.GetOn(horse);
        At.Leave();
        return "";
    }
}

public sealed class HireMule(VillageStop at) : VillageActivity(at)
{
    public override VillageChoice Kind => VillageChoice.Mule;

    public override bool IsLeaving => true;

    public override string Name => "MULE";

    public override int Price => Balance.MulePrice;

    public override string Gives => "steady, for two stretches. Won't move near him";

    protected override string? Obstacle => Game.Rides.MuleAt(At.Index) is null ? "NO MULE TO HIRE HERE" : TooDrunk;

    internal override string Do()
    {
        Mule mule = Game.Rides.MuleAt(At.Index)!;
        Game.GetOff();
        Game.GetOn(mule);
        At.Leave();
        return "";
    }
}

public sealed class TakeBoat(VillageStop at) : VillageActivity(at)
{
    public override VillageChoice Kind => VillageChoice.Boat;

    public override bool IsLeaving => true;

    public override string Name => At.IsLastStretch ? "RIVER BOAT" : $"BOAT TO {At.Next.Name.ToUpperInvariant()}";

    public override int Price => Balance.BoatPrice;

    // The boat doesn't wait for a drunk, and doesn't wait longer because of him.
    public override int Minutes => At.IsLastStretch ? 0 : Game.Rides.MinutesToBoat(At.Index, Game.Clock.Minutes);

    public override string Gives => $"leaves at {GameClock.TextAt(Game.Clock.Minutes + Minutes)}. He can't reach you there";

    protected override string? Obstacle => At.IsLastStretch ? "NO BOAT GOES FARTHER TONIGHT"
        : Game.Drink.MayFall ? "TOO DRUNK FOR THE BOAT. SLEEP FIRST"
        : Minutes >= Game.Clock.MinutesLeft ? "NO MORE BOATS TONIGHT" : null;

    internal override string Do()
    {
        Game.GetOff();
        Game.GetOn(Game.Rides.BoatFrom(At.Index));
        At.Leave();
        return "";
    }
}
