using System.Text.Json.Serialization;

namespace Tsd.Ecss.Locator.Models;

public sealed class DigitalFileInformation
{
    [JsonPropertyName("StartTimeCode")]
    public string? StartTimeCode { get; set; }

    [JsonPropertyName("Status")]
    public string? Status { get; set; }
}

public sealed class MaterialCueSheet
{
    [JsonPropertyName("CuePoints")]
    public List<CuePoint> CuePoints { get; set; } = [];

    [JsonPropertyName("Status")]
    public string? Status { get; set; }
}

public sealed class CuePoint
{
    [JsonPropertyName("PartNumber")]
    public object? PartNumber { get; set; }

    [JsonPropertyName("TimeCodeSOM")]
    public string? TimeCodeSOM { get; set; }

    [JsonPropertyName("TimeCodeEOS")]
    public string? TimeCodeEOS { get; set; }

    [JsonPropertyName("SegmentEvents")]
    public List<SegmentEvent> SegmentEvents { get; set; } = [];

    public string PartNumberText => PartNumber?.ToString() ?? "";
}

public sealed class SegmentEvent
{
    [JsonPropertyName("EventCode")]
    public string? EventCode { get; set; }

    [JsonPropertyName("TimeCodeEvent")]
    public string? TimeCodeEvent { get; set; }
}
