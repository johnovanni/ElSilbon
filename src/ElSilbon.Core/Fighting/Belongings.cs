namespace ElSilbon.Core;

/// <summary>What Juan carries.</summary>
public sealed class Belongings(GameBalance balance)
{
    public bool HasWhip { get; private set; } = true;

    /// <summary>How many strikes the cat-o'-nine-tails has left. 0 is none, or worn out.</summary>
    public int CatStrikes { get; private set; }

    public int Chili { get; private set; }

    /// <summary>Corn cakes, for making friends with dogs.</summary>
    public int Arepas { get; private set; } = balance.ArepasAtStart;

    /// <summary>The whip, the cat-o'-nine-tails, or bare hands to struggle with.</summary>
    public DefenseKind InHand { get; private set; } = DefenseKind.Whip;

    /// <returns>How many there was room for.</returns>
    public int AddChili(int count)
    {
        int taken = Math.Min(count, balance.ChiliMost - Chili);
        Chili += taken;
        return taken;
    }

    public void SpendChili() => Chili--;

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
