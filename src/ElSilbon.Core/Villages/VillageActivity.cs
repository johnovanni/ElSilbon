namespace ElSilbon.Core;

public enum VillageChoice { Drink, Dance, Eat, Chili, Whip, Arepa, Walk, RideOn, Horse, Motorcycle, Bus }

/// <summary>What has happened in one village. It is remembered when Juan comes back.</summary>
public sealed class VillagePast
{
    public int Drinks { get; internal set; }

    public bool HasDanced { get; internal set; }
}

/// <summary>One thing to do in a village: what it costs, what it gives, and why it can't be had.</summary>
public abstract class VillageActivity(VillageStop at)
{
    protected VillageStop At => at;

    protected Game Game => at.Game;

    protected GameBalance Balance => at.Game.Balance;

    public abstract VillageChoice Kind { get; }

    public abstract string Name { get; }

    /// <summary>Minutes of the night.</summary>
    public virtual int Minutes => 0;

    /// <summary>Bolívares.</summary>
    public virtual int Price => 0;

    /// <summary>What it is good for, in a few words.</summary>
    public abstract string Gives { get; }

    /// <summary>Party points it gives, or can give.</summary>
    public virtual int Points => 0;

    /// <summary>How much drunker it makes Juan.</summary>
    public virtual double Drunk => 0;

    /// <summary>What stands in the way, apart from money. Null if nothing does.</summary>
    protected virtual string? Obstacle => null;

    /// <summary>Why it can't be had now, or null.</summary>
    public string? WhyNot => Obstacle ?? (Price > Game.Belongings.Money ? $"YOU HAVE ONLY {Game.Belongings.Money} BOLÍVARES" : null);

    /// <summary>It is paid for, and its time has passed.</summary>
    /// <returns>What to say.</returns>
    internal abstract string Do();
}

public sealed class Drink(VillageStop at) : VillageActivity(at)
{
    public override VillageChoice Kind => VillageChoice.Drink;

    public override string Name => "ONE MORE DRINK";

    public override int Minutes => Balance.DrinkMinutes;

    public override int Points => At.Past.Drinks < Balance.DrinkPoints.Count ? Balance.DrinkPoints[At.Past.Drinks] : 0;

    public override double Drunk => Balance.DrinkStrength;

    public override string Gives => $"+{Points} party points";

    protected override string? Obstacle => At.Past.Drinks >= Balance.DrinkPoints.Count ? "THEY POUR NO MORE FOR YOU HERE" : null;

    internal override string Do()
    {
        int points = Points;
        At.Past.Drinks++;
        Game.Score.Carry(points);
        Game.Drink.Add(Drunk);
        if (!Game.Drink.IsAsleep)
            return $"¡SALUD! (Cheers!)  +{points} POINTS TO CARRY";
        Game.Drink.Wake();
        Game.PassInVillage(Balance.SleepMinutes);
        return $"+{points} POINTS, AND YOU FALL ASLEEP. YOU WAKE AT {Game.Clock.Text}";
    }
}

public sealed class DanceJoropo(VillageStop at) : VillageActivity(at)
{
    public override VillageChoice Kind => VillageChoice.Dance;

    public override string Name => "DANCE THE JOROPO";

    public override int Minutes => Balance.DanceMinutes;

    public override int Points => Balance.DancePoints * Balance.DanceSteps;

    public override string Gives => $"up to +{Points} party points";

    protected override string? Obstacle => At.Past.HasDanced ? "YOU HAVE DANCED HERE ALREADY" : null;

    internal override string Do()
    {
        At.Past.HasDanced = true;
        At.StartDance();
        return "";
    }
}

public sealed class Eat(VillageStop at) : VillageActivity(at)
{
    public override VillageChoice Kind => VillageChoice.Eat;

    public override string Name => "EAT, AND DRINK COFFEE";

    public override int Minutes => Balance.EatMinutes;

    public override int Price => Balance.EatPrice;

    public override double Drunk => -Balance.EatSobers;

    public override string Gives => "makes you less drunk";

    protected override string? Obstacle => Game.Drink.Level <= 0 ? "YOU ARE SOBER" : null;

    internal override string Do()
    {
        Game.Drink.Add(Drunk);
        return "HOT COFFEE AND A CORN CAKE. YOUR HEAD IS CLEARER";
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

    public override string Name => Game.Rides.Current is Horse ? "RIDE ON, BY HORSE" : "RIDE ON, BY MOTORCYCLE";

    public override string Gives => Game.Rides.Current is Motorcycle motorcycle ? FormattableString.Invariant($"fuel for {motorcycle.Fuel / 1000:0.0} km") : "it is still yours";

    protected override string? Obstacle => Game.Rides.Current is null ? "YOU CAME ON FOOT" : null;

    internal override string Do()
    {
        At.Leave();
        return "";
    }
}

public sealed class TakeHorse(VillageStop at) : VillageActivity(at)
{
    public override VillageChoice Kind => VillageChoice.Horse;

    public override string Name => "HORSE";

    public override string Gives => "fast. Feels him coming. One stretch";

    protected override string? Obstacle => Game.Rides.HorseAt(At.Index) is null ? "NO HORSE HERE" : null;

    internal override string Do()
    {
        Horse horse = Game.Rides.HorseAt(At.Index)!;
        Game.GetOff();
        Game.GetOn(horse);
        At.Leave();
        return "";
    }
}

public sealed class RentMotorcycle(VillageStop at) : VillageActivity(at)
{
    public override VillageChoice Kind => VillageChoice.Motorcycle;

    public override string Name => "MOTORCYCLE";

    public override int Price => Balance.MotorcyclePrice;

    public override string Gives => FormattableString.Invariant($"fastest, {Balance.FuelMeters / 1000:0} km. Too loud to hear him");

    protected override string? Obstacle => Game.Rides.MotorcycleAt(At.Index) is null ? "NO MOTORCYCLE HERE" : null;

    internal override string Do()
    {
        Motorcycle motorcycle = Game.Rides.MotorcycleAt(At.Index)!;
        Game.GetOff();
        Game.GetOn(motorcycle);
        At.Leave();
        return "";
    }
}

public sealed class TakeBus(VillageStop at) : VillageActivity(at)
{
    public override VillageChoice Kind => VillageChoice.Bus;

    public override string Name => At.IsLastStretch ? "BUS" : $"BUS TO {At.Next.Name.ToUpperInvariant()}";

    public override int Price => Balance.BusPrice;

    public override int Minutes => At.IsLastStretch ? 0 : Game.Rides.MinutesToBus(At.Index, Game.Clock.Minutes);

    public override string Gives => $"leaves at {GameClock.TextAt(Game.Clock.Minutes + Minutes)}. He can't stop it";

    protected override string? Obstacle => At.IsLastStretch ? "NO BUS GOES FARTHER THAN THIS"
        : Minutes >= Game.Clock.MinutesLeft ? "NO MORE BUSES TONIGHT" : null;

    internal override string Do()
    {
        Game.GetOff();
        Game.GetOn(Game.Rides.BusFrom(At.Index));
        At.Leave();
        return "";
    }
}
