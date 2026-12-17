namespace ElSilbon.Core;

public enum RideDeed { GotOn, GotOff, Afraid, Threw, RanOff, WontMove, MovesAgain, WentHome, Fell, Grounded, Floats, Arrived }

/// <param name="Where">The village that matters, if one does.</param>
/// <param name="Seconds">How long a boat is stuck.</param>
/// <param name="IsLast">No boat goes on from here.</param>
public sealed record RideDid(RideKind Kind, RideDeed Deed, string Where = "", int Seconds = 0, bool IsLast = false) : GameEvent
{
    public override string? Caption => (Kind, Deed) switch
    {
        (RideKind.Horse, RideDeed.GotOn) => "YOU RIDE THE HORSE.\nWatch its ears: they turn toward him.",
        (RideKind.Mule, RideDeed.GotOn) => "YOU RIDE THE MULE.\nIt is slower than a horse, and afraid of nobody. But near him it won't take a step.",
        (RideKind.Boat, RideDeed.GotOn) => $"THE BOAT SETS OFF FOR {Where}.\nHe can't reach you on the water.",
        (RideKind.Boat, RideDeed.GotOff) => "THE BOATMAN PUTS YOU ASHORE, AND GOES ON",
        (_, RideDeed.GotOff) => $"YOU GET OFF. THE {Name} WAITS HERE",
        (_, RideDeed.Afraid) => "THE HORSE GOES NO NEARER TO HIM!\nTurn away from him, or it throws you.",
        (_, RideDeed.Threw) => $"THE HORSE THROWS YOU AND RUNS!\n{WaitsThere}",
        (_, RideDeed.RanOff) => $"YOUR HORSE HAS RUN FROM HIM.\n{WaitsThere}",
        (_, RideDeed.WontMove) => "THE MULE STANDS LIKE A ROCK. HE IS NEAR!\nGet off with E, and hide.",
        (_, RideDeed.MovesAgain) => "THE MULE WALKS ON AGAIN",
        (_, RideDeed.WentHome) => $"THE {Name} TURNS BACK FOR HOME. It goes no farther.",
        (_, RideDeed.Fell) => $"HE PULLS YOU OFF THE {Name}!",
        (_, RideDeed.Grounded) => $"THE BOAT HAS RUN ONTO A SANDBANK!\nThe boatman needs {Seconds} seconds to push it free.",
        (_, RideDeed.Floats) => "THE BOAT IS FREE AGAIN",
        _ => $"{Where}. The boat lands here. {(IsLast ? "None goes farther tonight." : "Another leaves every hour.")}",
    };

    public override bool HasPictureSign => true;

    private string Name => Kind.ToString().ToUpperInvariant();

    private string WaitsThere => Where == "" ? "It has gone home." : $"It will be waiting in {Where}.";
}
