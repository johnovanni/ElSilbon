namespace ElSilbon.Core;

/// <summary>Turns key presses into blows, one at a time.</summary>
public sealed class Defending(Belongings have, GameBalance balance)
{
    private readonly Dictionary<DefenseKind, Defense> _ways = new Defense[]
    {
        new Struggle(balance), new Whip(balance), new CatONineTails(balance), new Chili(balance),
    }.ToDictionary(d => d.Kind);

    private double _busy, _busyFrom = 1;

    public bool IsReady => _busy <= 1e-9;

    /// <summary>From 0, just struck, to 1, ready.</summary>
    public double Readiness => IsReady ? 1 : 1 - _busy / _busyFrom;

    public void Step(double dt) => _busy = Math.Max(0, _busy - dt);

    /// <param name="fight">Null while he hasn't taken hold.</param>
    public IReadOnlyList<GameEvent> Press(PlayerActions pressed, Silbon him, Fight? fight, double distance)
    {
        var events = new List<GameEvent>();
        if (pressed.HasFlag(PlayerActions.Whip) && !have.TakeInHand(DefenseKind.Whip))
            events.Add(new Refused("YOU HAVE NO WHIP"));
        if (pressed.HasFlag(PlayerActions.CatONineTails) && !have.TakeInHand(DefenseKind.CatONineTails))
            events.Add(new Refused("YOU HAVE NO CAT-O'-NINE-TAILS"));
        if (!IsReady)
            return events;
        if (pressed.HasFlag(PlayerActions.Chili))
            Use(have.Chili > 0 ? _ways[DefenseKind.Chili] : null, "YOU HAVE NO CHILI");
        else if (pressed.HasFlag(PlayerActions.Strike))
            Use(_ways[have.InHand], "");
        return events;

        void Use(Defense? way, string without)
        {
            if (way is null || (fight is null && !(distance <= way.Reach)))
            {
                events.Add(new Refused(way is null ? without
                    : way.Reach is { } reach ? $"HE IS TOO FAR AWAY. {Name(way.Kind)} REACHES {reach:0} METERS" : $"{Name(way.Kind)} ONLY WORKS WHEN HE HOLDS YOU"));
                return;
            }

            bool timed = way.IsTimed && fight is { IsInRing: true };
            double times = timed ? balance.TimedFactor : 1;
            fight?.Loosen(way.Grip * times);
            him.Frighten(way.Courage * times);
            _busy = _busyFrom = way.Seconds;
            events.Add(new Struck(way.Kind, timed, him.Courage));
            if (way.Spend(have) is { } words)
                events.Add(new Told(words));
        }
    }

    private static string Name(DefenseKind kind) => kind switch
    {
        DefenseKind.Whip => "THE WHIP",
        DefenseKind.CatONineTails => "THE CAT-O'-NINE-TAILS",
        DefenseKind.Chili => "CHILI",
        _ => "STRUGGLING",
    };
}
