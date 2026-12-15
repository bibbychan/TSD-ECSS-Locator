using System.Text;
using System.Xml;
using System.Xml.Linq;
using Tsd.Ecss.Locator.Models;
using Tsd.Ecss.Locator.Services;

namespace Tsd.Ecss.Locator.Writers;

public static class SobeyWriter
{
    public static string Build(IEnumerable<LocatorMarker> markers, int fps = 25)
    {
        var root = new XElement("MARKPOINTS");
        foreach (var marker in markers)
        {
            root.Add(new XElement("MARKPOINT",
                new XElement("KEYFRAME", Timecode.TcToFrame(marker.TimeCode, fps)),
                new XElement("MARKTYPE", (int)marker.Kind),
                new XElement("ICONFRAME", 0),
                new XElement("ENDFRAME", -1),
                new XElement("MARKCOLOR", 0),
                new XElement("NOTE"),
                new XElement("NAME", marker.DisplayName)));
        }

        var doc = new XDocument(root);
        using var sw = new StringWriter();
        using (var xw = XmlWriter.Create(sw, new XmlWriterSettings
        {
            Indent = true,
            IndentChars = "  ",
            OmitXmlDeclaration = true,
            NewLineChars = "\n",
            NewLineHandling = NewLineHandling.Replace
        }))
        {
            doc.Save(xw);
        }

        return "<?xml version=\"1.0\"?>\n" + sw.ToString().TrimStart() + "\n";
    }

    public static async Task WriteAsync(
        string path,
        IEnumerable<LocatorMarker> markers,
        int fps = 25,
        CancellationToken ct = default)
    {
        var content = Build(markers, fps);
        await File.WriteAllTextAsync(path, content, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false), ct);
    }
}
