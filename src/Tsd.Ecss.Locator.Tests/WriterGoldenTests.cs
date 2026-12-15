using System.Text;
using System.Text.Json;
using Tsd.Ecss.Locator.Models;
using Tsd.Ecss.Locator.Services;
using Tsd.Ecss.Locator.Writers;

namespace Tsd.Ecss.Locator.Tests;

public class WriterGoldenTests
{
    private const string Dfn = "3000655617";
    private const string Suffix = "_20261209120428";

    [Fact]
    public void Avid_MatchesExpected()
    {
        var markers = LoadMarkersFromFixtures();
        var actual = AvidWriter.Build(markers).Replace("\r\n", "\n");
        var expected = ReadExpected($"AVID/{Dfn}{Suffix}.txt").Replace("\r\n", "\n");
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void DaVinci_MatchesExpected_IgnoringNothing()
    {
        var markers = LoadMarkersFromFixtures();
        var actual = DaVinciWriter.Build(Dfn, Suffix, markers, 25).Replace("\r\n", "\n");
        var expected = ReadExpected($"DAVINCI/{Dfn}{Suffix}.edl").Replace("\r\n", "\n");
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void Premiere_MatchesExpected_NormalizedBom()
    {
        var markers = LoadMarkersFromFixtures();
        var actualUtf8 = PremiereWriter.BuildUtf8(markers).Replace("\r\n", "\n");
        var expectedBytes = File.ReadAllBytes(ExpectedPath($"PREMIERE/{Dfn}{Suffix}.csv"));
        var expectedUtf8 = DecodeUtf16Flexible(expectedBytes)
            .Replace("\uFEFF", "")
            .Replace("\r\n", "\n");
        Assert.Equal(expectedUtf8, actualUtf8);
    }

    [Fact]
    public void Sobey_MatchesExpected_Semantic()
    {
        var markers = LoadMarkersFromFixtures();
        var actual = NormalizeXml(SobeyWriter.Build(markers, 25));
        var expected = NormalizeXml(ReadExpected($"SOBEY/{Dfn}{Suffix}.xml"));
        Assert.Equal(expected, actual);
    }

    private static string DecodeUtf16Flexible(byte[] bytes)
    {
        // PHP iconv UTF-8→UTF-16 typically emits UTF-16BE BOM (FE FF); .NET Unicode is LE.
        if (bytes.Length >= 2 && bytes[0] == 0xFE && bytes[1] == 0xFF)
        {
            return Encoding.BigEndianUnicode.GetString(bytes, 2, bytes.Length - 2);
        }

        if (bytes.Length >= 2 && bytes[0] == 0xFF && bytes[1] == 0xFE)
        {
            return Encoding.Unicode.GetString(bytes, 2, bytes.Length - 2);
        }

        return Encoding.Unicode.GetString(bytes);
    }

    private static List<LocatorMarker> LoadMarkersFromFixtures()
    {
        var dfiPath = FixturePath($"GetDigitalFileInformation_{Dfn}.response.json");
        var cuePath = FixturePath($"GetMaterialCueSheet_{Dfn}.response.json");
        var dfi = JsonSerializer.Deserialize<DigitalFileInformation>(File.ReadAllText(dfiPath))
                  ?? throw new InvalidOperationException("Missing DFI fixture");
        var cue = JsonSerializer.Deserialize<MaterialCueSheet>(File.ReadAllText(cuePath))
                  ?? throw new InvalidOperationException("Missing cue fixture");
        return GenerateLocatorService.BuildMarkers(dfi.StartTimeCode!, cue);
    }

    private static string ReadExpected(string relative) =>
        File.ReadAllText(ExpectedPath(relative), Encoding.UTF8);

    private static string ExpectedPath(string relative) =>
        Path.Combine(AppContext.BaseDirectory, "TestData", "expected", relative.Replace('/', Path.DirectorySeparatorChar));

    private static string FixturePath(string fileName)
    {
        var linked = Path.Combine(AppContext.BaseDirectory, "TestData", "fixtures", "ecss", fileName);
        if (File.Exists(linked))
        {
            return linked;
        }

        // Fallback to repo fixtures when running from source tree
        var repo = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "..", "fixtures", "ecss", fileName));
        return repo;
    }

    private static string NormalizeXml(string xml) =>
        string.Join('\n', xml
            .Replace("\r\n", "\n")
            .Replace("<NOTE />", "<NOTE/>")
            .Split('\n')
            .Select(l => l.TrimEnd())
            .Where(l => l.Length > 0));
}
