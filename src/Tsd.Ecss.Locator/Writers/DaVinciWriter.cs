using System.Text;
using Tsd.Ecss.Locator.Models;
using Tsd.Ecss.Locator.Services;

namespace Tsd.Ecss.Locator.Writers;

public static class DaVinciWriter
{
    private const string DummyContent = "  001      V     C        ";
    private const string ColorPrefix = " |C:ResolveColorBlue |M:";
    private const string Tail = " |D:0";

    public static string Build(string dfn, string suffix, IEnumerable<LocatorMarker> markers, int fps = 25)
    {
        var sb = new StringBuilder();
        sb.Append("TITLE: ").Append(dfn).Append(suffix).Append("\r\n");
        sb.Append("FCM: NON-DROP FRAME\r\n\r\n");

        var index = 0;
        foreach (var marker in markers)
        {
            index++;
            var outTc = Timecode.AddOneFrame(marker.TimeCode, fps);
            sb.Append(index.ToString("D3"))
                .Append(DummyContent)
                .Append(marker.TimeCode).Append(' ')
                .Append(outTc).Append(' ')
                .Append(marker.TimeCode).Append(' ')
                .Append(outTc).Append("  \r\n")
                .Append(ColorPrefix).Append(marker.LowerName).Append(Tail)
                .Append("\r\n\r\n");
        }

        return sb.ToString();
    }

    public static async Task WriteAsync(
        string path,
        string dfn,
        string suffix,
        IEnumerable<LocatorMarker> markers,
        int fps = 25,
        CancellationToken ct = default)
    {
        var content = Build(dfn, suffix, markers, fps);
        await File.WriteAllTextAsync(path, content, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false), ct);
    }
}
