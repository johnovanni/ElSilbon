using System.Globalization;

namespace ElSilbon.Core;

public enum TreasureKind { Jar, Spur, Medal, Purse, Stones, Stirrup, Husks, Toad }

/// <summary>What lies under a bluish light among the trees. Some are only there for somebody who has drunk too much.</summary>
/// <param name="Worth">In points. A false one is worth nothing.</param>
public sealed record Treasure(TreasureKind Kind, int Worth)
{
    public bool IsFalse => Kind >= TreasureKind.Stones;

    /// <summary>What it looks like. To a man who sees a false one at all, it is a jar full of gold.</summary>
    public TreasureKind LooksLike => IsFalse ? TreasureKind.Jar : Kind;

    /// <summary>Drunk, Juan sees everything double.</summary>
    public int SeemsWorth(GameBalance b) => 2 * (IsFalse ? b.JarPoints : Worth);

    public string Prompt => LooksLike switch
    {
        TreasureKind.Jar => "E   TAKE THE GOLD OUT OF THE JAR",
        TreasureKind.Spur => "E   PICK UP THE SILVER SPUR",
        TreasureKind.Medal => "E   PICK UP THE SAINT'S MEDAL",
        _ => "E   PICK UP THE LOST PURSE",
    };

    private string Name => LooksLike switch
    {
        TreasureKind.Jar => "¡MOROCOTAS! (GOLD COINS), a whole jar of them",
        TreasureKind.Spur => "A SILVER SPUR",
        TreasureKind.Medal => "A SAINT'S MEDAL OF SILVER",
        _ => "A FAT PURSE THAT SOMEBODY LOST",
    };

    /// <summary>What the screen says when it is found.</summary>
    internal string Found(bool isDoubtful, GameBalance b) => isDoubtful
        ? $"{Name}!\nJUAN THINKS: {Number(SeemsWorth(b))} POINTS."
        : $"{Name}! {Number(Worth)} POINTS TO CARRY.\nIn the next village they are safe.";

    /// <summary>What it is when Juan's head is clear.</summary>
    internal string Truth => Kind switch
    {
        TreasureKind.Jar => $"THE GOLD COINS ARE REAL: {Number(Worth)} POINTS!",
        TreasureKind.Spur => $"THE SPUR IS REAL: {Number(Worth)} POINTS.",
        TreasureKind.Medal => $"THE MEDAL IS REAL: {Number(Worth)} POINTS.",
        TreasureKind.Purse => $"THE PURSE IS REAL: {Number(Worth)} POINTS.",
        TreasureKind.Stones => "THE GOLD IS ONLY RIVER STONES.",
        TreasureKind.Stirrup => "THE GOLD IS ONLY A RUSTY STIRRUP.",
        TreasureKind.Husks => "THE GOLD IS ONLY DRY CORN HUSKS.",
        _ => "THE GOLD HOPS OUT OF YOUR BAG. IT WAS A TOAD.",
    };

    private static string Number(int points) => points.ToString("N0", CultureInfo.InvariantCulture);
}
