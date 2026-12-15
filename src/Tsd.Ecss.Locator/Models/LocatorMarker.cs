namespace Tsd.Ecss.Locator.Models;

public enum MarkerKind
{
    Secondary = 64,
    InPoint = 16,
    OutPoint = 32
}

public sealed record LocatorMarker(
    string TimeCode,
    string DisplayName,
    string LowerName,
    MarkerKind Kind);
