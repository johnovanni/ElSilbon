namespace ElSilbon.Core.Tests;

/// <summary>T-SEE-8: one message at a time, the most important first, and each long enough to read.</summary>
public class MessageLineTests
{
    private const string Dogs = "MIEL, RAYO AND PINTO ARE TOO TIRED TO RUN, AND STAY BEHIND.\nThey will find you again.";
    private readonly MessageLine _line = new();

    [Fact]
    public void T_SEE_8a_ThereIsOneMessage_AndTheNextComesWhenItHasBeenRead()
    {
        _line.Tell("CHISPA IS BACK", 6);
        _line.Tell("3 REALES! Spend them in a village.", 6);
        _line.Tell("2 CHILI!", 6);
        Assert.Equal("CHISPA IS BACK", _line.Now);
        Pass(1.9);
        Assert.Equal("CHISPA IS BACK", _line.Now);
        Pass(0.2);
        Assert.Equal("3 REALES! Spend them in a village.", _line.Now);
        Pass(2.1);
        Assert.Equal("2 CHILI!", _line.Now);
        // Nobody waits now, so it has all its time.
        Pass(5.6);
        Assert.Equal("2 CHILI!", _line.Now);
        Pass(0.5);
        Assert.Equal("", _line.Now);
    }

    [Fact]
    public void T_SEE_8b_AMessageStaysLongEnoughToRead()
    {
        _line.Tell(Dogs, 3);
        _line.Tell("CHISPA IS BACK", 6);
        Pass(Dogs.Length / MessageLine.LettersPerSecond - 0.1);
        Assert.Equal(Dogs, _line.Now);
        Pass(0.2);
        Assert.Equal("CHISPA IS BACK", _line.Now);
        Assert.Equal(MessageLine.LongestRead, MessageLine.TimeToRead(new string('A', 500)));
        Assert.Equal(MessageLine.ShortestRead, MessageLine.TimeToRead("NO"));
        // Also when it is alone, whatever time was asked for.
        var other = new MessageLine();
        other.Tell(Dogs, 0.5);
        other.Pass(4);
        Assert.Equal(Dogs, other.Now);
    }

    [Fact]
    public void T_SEE_8c_WhatMattersComesAtOnce_AndTheNewsAfterIt()
    {
        _line.Tell("CHISPA IS BACK", 6);
        Pass(0.5);
        _line.Tell("YOU DROVE HIM OFF!", 6, MessageWeight.Matters);
        Assert.Equal("YOU DROVE HIM OFF!", _line.Now);
        _line.Tell("PINTO IS TIRED.", 6);
        Assert.Equal("YOU DROVE HIM OFF!", _line.Now);
        Pass(2.1);
        Assert.Equal("CHISPA IS BACK", _line.Now);
        Pass(1.6);
        Assert.Equal("PINTO IS TIRED.", _line.Now);
    }

    [Fact]
    public void T_SEE_8d_WhatHadBeenReadDoesNotComeBack()
    {
        _line.Tell("CHISPA IS BACK", 6);
        Pass(3);
        _line.Tell("YOU DROVE HIM OFF!", 6, MessageWeight.Matters);
        Pass(6.1);
        Assert.Equal("", _line.Now);
    }

    [Fact]
    public void T_SEE_8e_OldNewsIsDropped_ButNeverWhatMatters()
    {
        for (int i = 0; i < 8; i++)
            _line.Tell($"THIS MATTERS, AND IT IS NUMBER {i}", 6, MessageWeight.Matters);
        _line.Tell("CHISPA IS BACK", 6);
        var seen = new List<string>();
        for (int i = 0; i < 400 && _line.Now != ""; i++)
        {
            if (seen.Count == 0 || seen[^1] != _line.Now)
                seen.Add(_line.Now);
            Pass(0.1);
        }

        Assert.Equal(Enumerable.Range(0, 8).Select(i => $"THIS MATTERS, AND IT IS NUMBER {i}"), seen);
    }

    [Fact]
    public void T_SEE_8f_AReplyToAKeyIsShownAtOnce_AndOnlyTheLastOne()
    {
        _line.Tell("CHISPA IS BACK", 6);
        _line.Tell("YOU HAVE NO CHILI", 2.5, MessageWeight.Reply);
        Assert.Equal("YOU HAVE NO CHILI", _line.Now);
        _line.Tell("HE IS TOO FAR AWAY", 2.5, MessageWeight.Reply);
        Assert.Equal("HE IS TOO FAR AWAY", _line.Now);
        Pass(2.6);
        Assert.Equal("CHISPA IS BACK", _line.Now);

        // Behind something that matters it waits a moment, and then it is of no use any more.
        var other = new MessageLine();
        other.Tell("HE HAS COUNTED THEM ALL. Drive him off anyway: half the home bonus is still yours.", 7, MessageWeight.Matters);
        other.Tell("YOU HAVE NO CHILI", 2.5, MessageWeight.Reply);
        for (int i = 0; i < 80; i++)
        {
            Assert.NotEqual("YOU HAVE NO CHILI", other.Now);
            other.Pass(0.1);
        }
    }

    /// <summary>His courage as it was two lashes ago helps nobody, and mustn't stand before the news that he is gone.</summary>
    [Fact]
    public void T_SEE_8h_OnlyTheLastBlowIsTold()
    {
        _line.Tell("CHISPA IS BACK", 6);
        _line.Tell("CHILI IN HIS EYES!", 4, MessageWeight.Blow);
        Assert.Equal("CHILI IN HIS EYES!", _line.Now);
        Pass(0.5);
        foreach (int courage in new[] { 9, 6, 3 })
        {
            _line.Tell($"HIS COURAGE IS {courage}", 4, MessageWeight.Blow);
            Assert.Equal($"HIS COURAGE IS {courage}", _line.Now);
            Pass(0.5);
        }

        _line.Tell("YOU DROVE HIM OFF!", 6, MessageWeight.Matters);
        Assert.Equal("YOU DROVE HIM OFF!", _line.Now);
        for (int i = 0; i < 300; i++)
        {
            Pass(0.05);
            Assert.DoesNotContain("COURAGE", _line.Now);
        }
    }

    [Fact]
    public void T_SEE_8g_TheSameWordsAreNotToldTwice()
    {
        _line.Tell("CHISPA IS BACK", 6);
        Pass(4);
        _line.Tell("CHISPA IS BACK", 6);
        Pass(5.9);
        Assert.Equal("CHISPA IS BACK", _line.Now);
        Pass(0.2);
        Assert.Equal("", _line.Now);
    }

    private void Pass(double seconds)
    {
        for (int i = 0; i < Math.Round(seconds * 20); i++)
            _line.Pass(0.05);
    }
}
