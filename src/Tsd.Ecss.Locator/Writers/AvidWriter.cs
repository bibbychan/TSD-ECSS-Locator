using System.Text;
using Tsd.Ecss.Locator.Models;

namespace Tsd.Ecss.Locator.Writers;

public static class AvidWriter
{
    private const string DummyText = "ECSS";
    private const string TrackId = "V1";
    private const string IoColor = "yellow";
    private const string SecondaryColor = "green";

    public static string Build(IEnumerable<LocatorMarker> markers)
    {
        var sb = new StringBuilder();
        foreach (var marker in markers)
        {
            var color = marker.Kind is MarkerKind.InPoint or MarkerKind.OutPoint
                ? IoColor
                : SecondaryColor;
            sb.Append(DummyText).Append('\t')
                .Append(marker.TimeCode).Append('\t')
                .Append(TrackId).Append('\t')
                .Append(color).Append('\t')
                .Append(marker.LowerName).Append('\t')
                .Append('1').Append('\n');
        }

        return sb.ToString();
    }

    public static async Task WriteAsync(string path, IEnumerable<LocatorMarker> markers, CancellationToken ct = default)
    {
        var content = Build(markers);
        await File.WriteAllTextAsync(path, content, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false), ct);
    }
}
