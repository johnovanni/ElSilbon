namespace ElSilbon.Core;

/// <summary>Turns key presses into blows, one at a time.</summary>
public sealed class Defending(Belongings have, GameBalance balance)
{
    private readonly Dictionary<DefenseKind, Defense> _ways = new Defense[]
    {
        new Struggle(balance), new Whip(balance), new CatONineTails(balance), new Chili(balance),
    }.ToDictionary(d => d.Kind);

    private double _busy;

    /// <summary>Ready for the next chili, or for the next blow in the open.</summary>
    public bool IsReady => _busy <= 1e-9;

    public void Step(double dt) => _busy = Math.Max(0, _busy - dt);

    /// <param name="fight">Null while he hasn't taken hold.</param>
    public IReadOnlyList<GameEvent> Press(PlayerActions pressed, Silbon him, Fight? fight, double distance)
    {
        var events = new List<GameEvent>();
        if (pressed.HasFlag(PlayerActions.Whip) && !have.TakeInHand(DefenseKind.Whip))
            events.Add(new Refused("YOU HAVE NO WHIP"));
        if (pressed.HasFlag(PlayerActions.CatONineTails) && !have.TakeInHand(DefenseKind.CatONineTails))
            events.Add(new Refused("YOU HAVE NO CAT-O'-NINE-TAILS"));
        if (fight is not null)
            StrikeHands(pressed, him, fight, events);
        if (pressed.HasFlag(PlayerActions.Chili) && IsReady)
            Use(have.Chili > 0 ? _ways[DefenseKind.Chili] : null, him, fight, distance, events);
        else if (pressed.HasFlag(PlayerActions.Strike) && fight is not null)
            events.Add(new Refused("STRIKE WITH ← OR →  (A OR D)"));
        else if (pressed.HasFlag(PlayerActions.Strike) && IsReady)
            Use(_ways[have.InHand], him, fight, distance, events);
        return events;
    }

    private void StrikeHands(PlayerActions pressed, Silbon him, Fight fight, List<GameEvent> events)
    {
        (bool left, bool right) = (pressed.HasFlag(PlayerActions.StrikeLeft), pressed.HasFlag(PlayerActions.StrikeRight));
        if (!left && !right)
            return;
        Side? hand = fight.Reaching;
        // Both at once would always be right, so it is always wrong.
        Side at = left && right ? (hand == Side.Left ? Side.Right : Side.Left) : left ? Side.Left : Side.Right;
        Defense way = _ways[have.InHand];
        Blow blow = fight.Strike(at);
        switch (blow)
        {
            case Blow.Hit:
                fight.Loosen(way.Grip);
                him.Frighten(way.Courage);
                events.Add(new Struck(way.Kind, him.Courage, at));
                break;
            case Blow.WrongSide:
                him.TakeHeart(balance.ClosedCourage);
                events.Add(new HandClosed(hand!.Value, true));
                break;
            case Blow.TooSoon:
                events.Add(new StruckTooSoon(at));
                break;
        }

        if (blow is Blow.Hit or Blow.WrongSide && way.Spend(have) is { } words)
            events.Add(new Told(words));
    }

    /// <summary>Uses something that works from a distance.</summary>
    private void Use(Defense? way, Silbon him, Fight? fight, double distance, List<GameEvent> events)
    {
        if (way is null || (fight is null && !(distance <= way.Reach)))
        {
            events.Add(new Refused(way is null ? "YOU HAVE NO CHILI"
                : way.Reach is { } reach ? $"HE IS TOO FAR AWAY. {Name(way.Kind)} REACHES {reach:0} METERS" : $"{Name(way.Kind)} ONLY WORKS WHEN HE HOLDS YOU"));
            return;
        }

        fight?.Loosen(way.Grip);
        him.Frighten(way.OpenCourage);
        if (way.Blinds > 0)
            him.BlindFor(way.Blinds);
        _busy = way.Seconds;
        events.Add(new Struck(way.Kind, him.Courage, IsFight: fight is not null));
        if (way.Spend(have) is { } words)
            events.Add(new Told(words));
    }

    private static string Name(DefenseKind kind) => kind switch
    {
        DefenseKind.Whip => "THE WHIP",
        DefenseKind.CatONineTails => "THE CAT-O'-NINE-TAILS",
        DefenseKind.Chili => "CHILI",
        _ => "STRUGGLING",
    };
}
