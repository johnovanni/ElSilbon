namespace ElSilbon.Core;

/// <summary>What he has tried on Juan this night. He brings his tricks out one by one, and gets quicker each time he is driven off.</summary>
public sealed class Tricks(GameBalance balance, SeededRandom random)
{
    private const int MostRunning = 3;
    private readonly HashSet<AttackKind> _met = [];
    private Attack? _last;
    private int _made, _sameSide, _sameKind;

    /// <summary>How often he was driven off.</summary>
    public int TimesDrivenOff { get; private set; }

    /// <summary>What is left of the time for an attack. 1 at first.</summary>
    public double Pace => Math.Pow(balance.PaceAfterEach, TimesDrivenOff);

    public void DrivenOff() => TimesDrivenOff++;

    public Attack Next()
    {
        AttackKind kind = NextKind();
        Side side = _last is not null && _sameSide >= MostRunning ? Opposite(_last.Side)
            : random.NextDouble() < 0.5 ? Side.Left : Side.Right;
        _sameSide = _last?.Side == side ? _sameSide + 1 : 1;
        _sameKind = _last?.Kind == kind ? _sameKind + 1 : 1;
        _made++;
        // A plain hand needs no introduction.
        return _last = new Attack(kind, side, _met.Add(kind) && kind != AttackKind.Hand);
    }

    internal TricksSave Save() => new([.. _met.Order()], _last?.Kind, _last?.Side ?? Side.Left, _last?.IsFirst ?? false, _made, _sameSide, _sameKind, TimesDrivenOff);

    internal void Restore(TricksSave save)
    {
        _met.Clear();
        _met.UnionWith(save.Met);
        _last = save.LastKind is { } kind ? new Attack(kind, save.LastSide, save.LastWasFirst) : null;
        (_made, _sameSide, _sameKind, TimesDrivenOff) = (save.Made, save.SameSide, save.SameKind, save.TimesDrivenOff);
    }

    private AttackKind NextKind()
    {
        (AttackKind Kind, int After, double Share)[] all =
        [
            (AttackKind.Sack, balance.SackAfter, balance.SackShare),
            (AttackKind.BothHands, balance.BothHandsAfter, balance.BothHandsShare),
            (AttackKind.Trick, balance.TrickAfter, balance.TrickShare),
        ];
        var can = all.Where(a => _made >= a.After).ToArray();
        // A new one comes as soon as it is time for it, but not two new ones in a row.
        if (_last is not { IsFirst: true } && can.FirstOrDefault(a => !_met.Contains(a.Kind)) is { After: >= 0, Share: > 0 } fresh)
            return fresh.Kind;
        double luck = random.NextDouble();
        foreach ((AttackKind kind, _, double share) in can.Where(a => _met.Contains(a.Kind)))
        {
            // Two tricks in a row would only be waiting.
            if (luck < share && !(_last?.Kind == kind && (kind == AttackKind.Trick || _sameKind >= 2)))
                return kind;
            luck -= share;
        }

        return AttackKind.Hand;
    }

    private static Side Opposite(Side side) => side == Side.Left ? Side.Right : Side.Left;
}
