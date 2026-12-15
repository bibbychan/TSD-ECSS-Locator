namespace Tsd.Ecss.Locator.Models;

public sealed class GenerateLocatorRequest
{
    public string DFN { get; set; } = "";
    public string? JobID { get; set; }
    public string? SobeyLocatorPath { get; set; }
    public string? AvidLocatorPath { get; set; }
    public string? PremiereLocatorPath { get; set; }
    public string? DaVinciLocatorPath { get; set; }
}
