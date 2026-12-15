using System.Text;
using Tsd.Ecss.Locator.Models;

namespace Tsd.Ecss.Locator.Writers;

public static class PremiereWriter
{
    private const string MarkerType = "Comment";
    private const string DummyDuration = "00:00:00:00";

    public static string BuildUtf8(IEnumerable<LocatorMarker> markers)
    {
        var sb = new StringBuilder();
        sb.Append("Marker Name\tDescription\tIn\tOut\tDuration\tMarker Type\t\n");
        foreach (var marker in markers)
        {
            sb.Append(marker.DisplayName).Append('\t')
                .Append(marker.DisplayName).Append('\t')
                .Append(marker.TimeCode).Append('\t')
                .Append(marker.TimeCode).Append('\t')
                .Append(DummyDuration).Append('\t')
                .Append(MarkerType).Append('\t')
                .Append('\n');
        }

        return sb.ToString();
    }

    public static async Task WriteAsync(string path, IEnumerable<LocatorMarker> markers, CancellationToken ct = default)
    {
        // Match PHP iconv("UTF-8","UTF-16") which emits UTF-16LE with BOM.
        var utf8 = BuildUtf8(markers);
        var encoding = new UnicodeEncoding(bigEndian: false, byteOrderMark: true);
        await File.WriteAllTextAsync(path, utf8, encoding, ct);
    }
}
