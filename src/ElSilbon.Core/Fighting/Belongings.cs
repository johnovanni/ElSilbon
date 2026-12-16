namespace ElSilbon.Core;

/// <summary>What Juan carries.</summary>
/// <param name="isArmed">With the whip and the arepas of a short night. Otherwise there is only money.</param>
public sealed class Belongings(GameBalance balance, bool isArmed = true)
{
    public bool HasWhip { get; private set; } = isArmed;

    /// <summary>How many strikes the cat-o'-nine-tails has left. 0 is none, or worn out.</summary>
    public int CatStrikes { get; private set; }

    public int Chili { get; private set; }

    /// <summary>Corn cakes, for making friends with dogs.</summary>
    public int Arepas { get; private set; } = isArmed ? balance.ArepasAtStart : 0;

    /// <summary>Bolívares.</summary>
    public int Money { get; private set; } = balance.MoneyAtStart;

    /// <summary>The whip, the cat-o'-nine-tails, or bare hands to struggle with.</summary>
    public DefenseKind InHand { get; private set; } = isArmed ? DefenseKind.Whip : DefenseKind.Struggle;

    /// <returns>How many there was room for.</returns>
    public int AddChili(int count)
    {
        int taken = Math.Min(count, balance.ChiliMost - Chili);
        Chili += taken;
        return taken;
    }

    public void SpendChili() => Chili--;

    public void AddMoney(int bolivares) => Money += bolivares;

    /// <returns>False if there isn't enough. Then nothing is paid.</returns>
    public bool Pay(int bolivares)
    {
        if (bolivares > Money)
            return false;
        Money -= bolivares;
        return true;
    }

    public void AddWhip() => (HasWhip, InHand) = (true, InHand == DefenseKind.Struggle ? DefenseKind.Whip : InHand);

    public void AddArepas(int count) => Arepas += count;

    public void SpendArepa() => Arepas--;

    public void TakeCatONineTails() => (CatStrikes, InHand) = (balance.CatStrikes, DefenseKind.CatONineTails);

    /// <returns>True when that was its last strike. Then the whip is in hand again.</returns>
    public bool WearCatONineTails()
    {
        CatStrikes--;
        if (CatStrikes > 0)
            return false;
        InHand = HasWhip ? DefenseKind.Whip : DefenseKind.Struggle;
        return true;
    }

    /// <returns>False if Juan doesn't have it.</returns>
    public bool TakeInHand(DefenseKind kind)
    {
        if (kind == DefenseKind.Whip ? !HasWhip : CatStrikes == 0)
            return false;
        InHand = kind;
        return true;
    }

    public void LoseWeapons() => (HasWhip, CatStrikes, Chili, InHand) = (false, 0, 0, DefenseKind.Struggle);
}
