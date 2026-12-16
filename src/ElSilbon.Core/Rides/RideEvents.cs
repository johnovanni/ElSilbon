namespace ElSilbon.Core;

public enum RideDeed { GotOn, GotOff, Afraid, Threw, RanOff, WentHome, OutOfFuel, NotIntoJungle, Fell, BrokeDown, Mended, Arrived }

/// <param name="Where">The village that matters, if one does. Where a broken bus stands, "here".</param>
public sealed record RideDid(RideKind Kind, RideDeed Deed, string Where = "") : GameEvent
{
    public override string? Caption => (Kind, Deed) switch
    {
        (RideKind.Horse, RideDeed.GotOn) => "YOU RIDE THE HORSE.\nWatch its ears: they turn toward him.",
        (RideKind.Motorcycle, RideDeed.GotOn) => "YOU RIDE THE MOTORCYCLE.\nThe engine hides his whistle, and he notices it from farther away.",
        (RideKind.Bus, RideDeed.GotOn) => $"THE BUS LEAVES FOR {Where}.\nHe can't catch it while it moves.",
        (RideKind.Bus, RideDeed.GotOff) when Where != "" => "YOU GET OFF. THE BUS STANDS HERE UNTIL IT IS MENDED",
        (RideKind.Bus, RideDeed.GotOff) => "YOU GET OFF, AND THE BUS GOES ON",
        (_, RideDeed.GotOff) => $"YOU GET OFF. THE {Name} WAITS HERE",
        (_, RideDeed.Afraid) => "THE HORSE GOES NO NEARER TO HIM!\nTurn away from him, or it throws you.",
        (_, RideDeed.Threw) => $"THE HORSE THROWS YOU AND RUNS!\n{WaitsThere}",
        (_, RideDeed.RanOff) => $"YOUR HORSE HAS RUN FROM HIM.\n{WaitsThere}",
        (_, RideDeed.WentHome) => "THE HORSE TURNS BACK FOR HOME. It goes no farther.",
        (_, RideDeed.OutOfFuel) => "OUT OF FUEL. You go on by foot.",
        (_, RideDeed.NotIntoJungle) => "THE MOTORCYCLE CAN'T GO INTO THE JUNGLE",
        (_, RideDeed.Fell) => $"HE PULLS YOU OFF THE {Name}!",
        (_, RideDeed.BrokeDown) => "THE BUS HAS BROKEN DOWN!\nThe driver needs 45 seconds. You can wait inside, or get off and hide.",
        (_, RideDeed.Mended) => "THE BUS GOES ON",
        _ => $"{Where}. The bus goes no farther.",
    };

    public override bool HasPictureSign => true;

    private string Name => Kind.ToString().ToUpperInvariant();

    private string WaitsThere => Where == "" ? "It has gone home." : $"It will be waiting in {Where}.";
}
