namespace Tsd.Ecss.Locator.Services;

public static class Timecode
{
    public static long TcToFrame(string timecode, int frameRate = 25)
    {
        var parts = timecode.Split(':');
        if (parts.Length != 4)
        {
            throw new ArgumentException($"Invalid timecode format: '{timecode}'", nameof(timecode));
        }

        var hh = long.Parse(parts[0]);
        var mm = long.Parse(parts[1]);
        var ss = long.Parse(parts[2]);
        var ff = long.Parse(parts[3]);
        return hh * 3600L * frameRate + mm * 60L * frameRate + ss * frameRate + ff;
    }

    public static string FrameToTc(long frameCount, int frameRate = 25)
    {
        if (frameRate <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(frameRate));
        }

        var totalSeconds = frameCount / frameRate;
        var frames = frameCount % frameRate;
        var hh = totalSeconds / 3600;
        var mm = (totalSeconds % 3600) / 60;
        var ss = totalSeconds % 60;
        return $"{hh:D2}:{mm:D2}:{ss:D2}:{frames:D2}";
    }

    public static string AddOneFrame(string timecode, int frameRate = 25)
    {
        var parts = timecode.Split(':');
        if (parts.Length != 4)
        {
            throw new ArgumentException($"Invalid timecode format: '{timecode}'", nameof(timecode));
        }

        var hh = int.Parse(parts[0]);
        var mm = int.Parse(parts[1]);
        var ss = int.Parse(parts[2]);
        var ff = int.Parse(parts[3]) + 1;

        if (ff >= frameRate)
        {
            ff -= frameRate;
            ss += 1;
        }

        if (ss >= 60)
        {
            ss -= 60;
            mm += 1;
        }

        if (mm >= 60)
        {
            mm -= 60;
            hh += 1;
        }

        return $"{hh:D2}:{mm:D2}:{ss:D2}:{ff:D2}";
    }
}
