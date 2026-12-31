namespace ElSilbon.Core;

/// <summary>The treasures off the way, and what Juan takes them for.</summary>
public sealed partial class Game
{
    private readonly List<Find> _inDoubt = [];
    private readonly HashSet<Find> _safeInDoubt = [];
    private bool _knowsTheLight;

    /// <summary>What he found with his head full of drink. Nobody knows yet what it is.</summary>
    public IReadOnlyList<Find> InDoubt => _inDoubt;

    /// <summary>What Juan thinks that he carries, in points. It isn't counted anywhere.</summary>
    public int Thinks => _inDoubt.Sum(f => f.Treasure!.SeemsWorth(Balance));

    /// <summary>The toad that has just left his bag: where it is, and for how long already.</summary>
    public (Vec2 Place, double Since)? Toad { get; private set; }

    /// <summary>What the end of the night has shown of what he still had in doubt.</summary>
    public string LastTruth { get; private set; } = "";

    /// <summary>It is there for Juan, as drunk or sober as he is.</summary>
    public bool IsThere(Find find) => !find.IsTaken && (find.Treasure is not { IsFalse: true } || Drink.IsClumsy);

    private void TakeTreasure(Find find)
    {
        Treasure treasure = find.Treasure!;
        if (Drink.IsClumsy)
            _inDoubt.Add(find);
        else
            Score.Carry(treasure.Worth);
        _events.Add(new Told(treasure.Found(Drink.IsClumsy, Balance)));
    }

    /// <summary>With a clear head he looks into his bag. Not in the middle of a fight.</summary>
    private void StepTreasures(double dt)
    {
        if (Toad is { } toad)
            Toad = toad.Since + dt >= Balance.ToadSeconds ? null : (toad.Place + (toad.Place - Player.Position).Normalized() * (1.1 * dt), toad.Since + dt);
        if (_inDoubt.Count > 0 && !Drink.IsClumsy && Fight is null)
            _events.Add(new Told($"YOUR HEAD IS CLEAR. {TellTruth()}"));
        // Looking now and then is enough.
        if (_knowsTheLight || _played % 0.25 >= StepSeconds || Fight is not null || _encounter is not null)
            return;
        _knowsTheLight = Finds.Any(f => f.Treasure is not null && IsThere(f) && f.Position.DistanceTo(Player.Position) <= Balance.LightToldWithin
            && Math.Abs(Vec2.WrapAngle(Player.Position.HeadingTo(f.Position) - Player.Heading)) < 0.7);
        if (_knowsTheLight)
            _events.Add(new Told("A BLUISH LIGHT AMONG THE TREES.\nPeople say such a light hangs over buried gold."));
    }

    /// <summary>What is real becomes points, and what isn't becomes what it always was.</summary>
    private string TellTruth()
    {
        string truth = string.Join(" ", _inDoubt.OrderBy(f => f.Treasure!.IsFalse).Select(f => f.Treasure!.Truth).Distinct());
        foreach (Find find in _inDoubt)
        {
            if (_safeInDoubt.Contains(find))
                Score.KeepNow(find.Treasure!.Worth);
            else
                Score.Carry(find.Treasure!.Worth);
        }

        if (Village is null && _inDoubt.Any(f => f.Treasure!.Kind == TreasureKind.Toad))
            Toad = (Player.Position + Vec2.FromHeading(Player.Heading + 0.25) * 3, 0);
        _inDoubt.Clear();
        _safeInDoubt.Clear();
        return truth;
    }

    /// <summary>Somebody in the village looks at what Juan holds out to them.</summary>
    /// <returns>What they say, or nothing if there is nothing to look at.</returns>
    internal string ShowTreasures()
    {
        if (_inDoubt.Count == 0)
            return "";
        string says = _inDoubt.Any(f => f.Treasure!.IsFalse) ? "\"ESO NO VALE NADA, COMPADRE.\" (That is worth nothing, friend.)" : "\"ESO SÍ VALE, COMPADRE.\" (That is worth something, friend.)";
        return $"{says} {TellTruth()}";
    }

    /// <summary>The night ended before anybody could read it in the village.</summary>
    internal void TellAtTheEnd(string truth) => LastTruth = truth;

    internal void Say(string words) => _events.Add(new Told(words));

    /// <summary>The night is over, and he sees what he has.</summary>
    private void SettleTreasures()
    {
        if (_inDoubt.Count > 0)
            LastTruth = TellTruth();
    }
}
