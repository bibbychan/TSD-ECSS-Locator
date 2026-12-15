using Tsd.Ecss.Locator.Services;

namespace Tsd.Ecss.Locator.Tests;

public class TimecodeTests
{
    [Fact]
    public void TcToFrame_KnownPair_At25Fps()
    {
        Assert.Equal(7250, Timecode.TcToFrame("00:04:50:00", 25));
        Assert.Equal(7500, Timecode.TcToFrame("00:05:00:00", 25));
    }

    [Fact]
    public void AddOneFrame_RollsOverFrames()
    {
        Assert.Equal("00:05:40:00", Timecode.AddOneFrame("00:05:39:24", 25));
        Assert.Equal("00:04:50:01", Timecode.AddOneFrame("00:04:50:00", 25));
    }

    [Fact]
    public void FrameToTc_RoundTrip()
    {
        const string tc = "00:04:50:00";
        var frames = Timecode.TcToFrame(tc, 25);
        Assert.Equal(tc, Timecode.FrameToTc(frames, 25));
    }
}
