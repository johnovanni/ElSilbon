namespace ElSilbon.Core;

/// <summary>A reply says why a key did nothing, and a blow what it did to him. Both are only of use at once, and only the last one.</summary>
public enum MessageWeight { News, Reply, Blow, Matters }

/// <summary>
/// The one line where messages are read, one at a time (ES-027). Each stays until it can have been read. What matters goes first, and what it interrupts comes back.
/// </summary>
public sealed class MessageLine
{
    public const double LettersPerSecond = 18, ShortestRead = 2, LongestRead = 5;

    /// <summary>News that has waited longer than this is no news any more.</summary>
    private const double NewsWaits = 9;
    private readonly List<Message> _waiting = [];
    private Message? _now;

    /// <summary>The message to be read now, or nothing.</summary>
    public string Now => _now?.Words ?? "";

    /// <summary>In seconds, without hurry.</summary>
    public static double TimeToRead(string words) => Math.Clamp(words.Length / LettersPerSecond, ShortestRead, LongestRead);

    /// <param name="seconds">How long it stays when nothing else waits.</param>
    public void Tell(string words, double seconds, MessageWeight weight = MessageWeight.News)
    {
        if (_now?.Words == words)
        {
            _now.Seconds = Math.Max(_now.Seconds, _now.Shown + seconds);
            return;
        }

        // Of the replies only the last is of any use.
        _waiting.RemoveAll(m => m.Words == words || (IsForNow(weight) && m.Weight == weight));
        if (IsForNow(weight) && _now?.Weight == weight)
            _now = null;
        _waiting.Add(new Message(words, weight) { Seconds = Math.Max(seconds, TimeToRead(words)) });
        Choose();
    }

    public void Pass(double dt)
    {
        if (_now is not null)
            _now.Shown += dt;
        foreach (Message message in _waiting)
            message.Waited += dt;
        _waiting.RemoveAll(m => m.Weight != MessageWeight.Matters && m.Waited > (IsForNow(m.Weight) ? m.Seconds : NewsWaits));
        Choose();
    }

    private static bool IsForNow(MessageWeight weight) => weight is MessageWeight.Reply or MessageWeight.Blow;

    private void Choose()
    {
        if (_now is not null && _now.Shown >= _now.Seconds - 1e-9)
            _now = null;
        // The heaviest that waits, and of those the one that came first.
        if (_waiting.MaxBy(m => m.Weight) is not { } next)
            return;
        if (_now is { IsRead: false } && _now.Weight >= next.Weight)
            return;
        _waiting.Remove(next);
        if (_now is { IsRead: false } && !IsForNow(_now.Weight))
            _waiting.Insert(0, _now);
        (_now, next.Waited) = (next, 0);
    }

    private sealed class Message(string words, MessageWeight weight)
    {
        public string Words => words;

        public MessageWeight Weight => weight;

        public double Seconds { get; set; }

        public double Shown { get; set; }

        public double Waited { get; set; }

        public bool IsRead => Shown >= TimeToRead(words) - 1e-9;
    }
}
