namespace ElSilbon.Core;

/// <summary>Turns key presses into blows, one at a time.</summary>
public sealed class Defending(Belongings have, GameBalance balance)
{
    private readonly Dictionary<DefenseKind, Defense> _ways = new Defense[]
    {
        new Struggle(balance), new Whip(balance), new Garrocha(balance), new Chili(balance),
    }.ToDictionary(d => d.Kind);

    private double _busy;

    /// <summary>At Juan's own door bare hands do more.</summary>
    public bool IsAtHome { get; set; }

    /// <summary>Ready for the next chili, or for the next blow in the open.</summary>
    public bool IsReady => _busy <= 1e-9;

    public void Step(double dt) => _busy = Math.Max(0, _busy - dt);

    /// <param name="fight">Null while he hasn't taken hold.</param>
    /// <param name="juan">Where Juan stands, who pushes him away from there.</param>
    public IReadOnlyList<GameEvent> Press(PlayerActions pressed, Silbon him, Fight? fight, double distance, Vec2 juan)
    {
        var events = new List<GameEvent>();
        if (pressed.HasFlag(PlayerActions.Whip) && !have.TakeInHand(DefenseKind.Whip))
            events.Add(new Refused("YOU HAVE NO WHIP"));
        if (pressed.HasFlag(PlayerActions.Garrocha) && !have.TakeInHand(DefenseKind.Garrocha))
            events.Add(new Refused("YOU HAVE NO GARROCHA"));
        if (fight is not null)
            AnswerHim(pressed, him, fight, events);
        if (pressed.HasFlag(PlayerActions.Chili) && IsReady)
            Use(have.Chili > 0 ? _ways[DefenseKind.Chili] : null, him, fight, distance, juan, events);
        else if (pressed.HasFlag(PlayerActions.Strike) && fight is not null)
            events.Add(new Refused("IN A FIGHT, USE THE ARROWS  (OR W A S D)"));
        else if (pressed.HasFlag(PlayerActions.Strike) && IsReady)
            Use(_ways[have.InHand], him, fight, distance, juan, events);
        return events;
    }

    /// <summary>At Juan's own door every right answer does at least what bare hands do there, so a weapon is never worse.</summary>
    private (double Grip, double Courage) AtHome((double Grip, double Courage) does) =>
        IsAtHome ? (Math.Max(does.Grip, balance.HomeStruggleGrip), Math.Max(does.Courage, balance.HomeStruggleCourage)) : does;

    private (double Grip, double Courage) AtHome(double grip, double courage) => AtHome((grip, courage));

    private void AnswerHim(PlayerActions pressed, Silbon him, Fight fight, List<GameEvent> events)
    {
        Answer[] given = [.. Answers.In(pressed)];
        if (given.Length == 0)
            return;
        Attack? attack = fight.Now;
        // Several at once would always be right, so they are always wrong.
        Answer answer = given.Length == 1 ? given[0] : given.First(a => a != attack?.Wanted);
        bool strikes = answer is Answer.StrikeLeft or Answer.StrikeRight;
        Defense way = _ways[have.InHand];
        Outcome outcome = fight.Try(answer);
        switch (outcome)
        {
            case Outcome.Right when strikes:
                (double loosens, double frightens) = AtHome(way.Grip, way.Courage);
                fight.Loosen(loosens);
                him.Frighten(frightens);
                events.Add(new Struck(way.Kind, him.Courage, attack!.Side));
                break;
            case Outcome.Right:
                bool ducks = answer == Answer.Duck;
                // Without a weapon in Juan's hand, ducking and pushing impress him no more than bare hands do.
                (double grip, double courage) = AtHome(way.Kind == DefenseKind.Struggle ? (way.Grip, way.Courage)
                    : ducks ? (balance.DuckGrip, balance.DuckCourage) : (balance.PushGrip, balance.PushCourage));
                fight.Loosen(grip);
                him.Frighten(courage);
                events.Add(new Escaped(attack!, him.Courage));
                break;
            case Outcome.Wrong:
                him.TakeHeart(balance.ClosedCourage);
                events.Add(new AttackLanded(attack!, answer, way.Kind));
                break;
            case Outcome.TooSoon or Outcome.Fooled:
                events.Add(new StruckTooSoon(answer, outcome == Outcome.Fooled, way.Kind));
                break;
        }

        if (strikes && (outcome is Outcome.Right or Outcome.Wrong) && way.Spend(have) is { } words)
            events.Add(new Told(words));
    }

    /// <summary>Uses something that works from a distance.</summary>
    private void Use(Defense? way, Silbon him, Fight? fight, double distance, Vec2 juan, List<GameEvent> events)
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
        bool falls = fight is null && way.PushesBack is { } push && him.FallBack(juan, push.Meters, push.Seconds);
        _busy = way.Seconds;
        events.Add(new Struck(way.Kind, him.Courage, IsFight: fight is not null, IsPushedBack: falls));
        if (way.Spend(have) is { } words)
            events.Add(new Told(words));
    }

    private static string Name(DefenseKind kind) => kind switch
    {
        DefenseKind.Whip => "THE WHIP",
        DefenseKind.Garrocha => "THE GARROCHA",
        DefenseKind.Chili => "CHILI",
        _ => "STRUGGLING",
    };
}
