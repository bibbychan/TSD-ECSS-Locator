namespace Tsd.Ecss.Locator.Configuration;

public sealed class LocatorOptions
{
    public const string SectionName = "Locator";

    public int Fps { get; set; } = 25;

    public List<string> EcssApiHosts { get; set; } =
    [
        "http://172.30.208.243:50009/CTFAPI",
        "http://172.30.208.244:50009/CTFAPI"
    ];

    public List<PathMapEntry> PathMaps { get; set; } = [];
}

public sealed class PathMapEntry
{
    public string UncPrefix { get; set; } = "";
    public string MountPath { get; set; } = "";
}
