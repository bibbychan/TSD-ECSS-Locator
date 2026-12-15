using Microsoft.Extensions.Options;
using Tsd.Ecss.Locator.Configuration;
using Tsd.Ecss.Locator.Models;
using Tsd.Ecss.Locator.PathMapping;
using Tsd.Ecss.Locator.Writers;

namespace Tsd.Ecss.Locator.Services;

public interface IClock
{
    /// <summary>Wall-clock time used for filename suffix (matches PHP date('YmdHis')).</summary>
    DateTimeOffset Now { get; }
}

public sealed class SystemClock : IClock
{
    public DateTimeOffset Now => DateTimeOffset.Now;
}

public sealed class GenerateLocatorService(
    IEcssClient ecss,
    PathMapper pathMapper,
    IOptions<LocatorOptions> options,
    IClock clock)
{
    private readonly int _fps = options.Value.Fps;

    public async Task<GenerateLocatorResponse> GenerateAsync(
        GenerateLocatorRequest request,
        CancellationToken ct = default)
    {
        var response = new GenerateLocatorResponse { JobID = request.JobID };

        var sobeyRoot = ResolveOptional(request.SobeyLocatorPath);
        var avidRoot = ResolveOptional(request.AvidLocatorPath);
        var premiereRoot = ResolveOptional(request.PremiereLocatorPath);
        var davinciRoot = ResolveOptional(request.DaVinciLocatorPath);

        if (string.IsNullOrWhiteSpace(request.DFN))
        {
            return FailEnabled(response, sobeyRoot, avidRoot, premiereRoot, davinciRoot);
        }

        var suffix = "_" + clock.Now.ToString("yyyyMMddHHmmss");
        var dfn = request.DFN;

        EnsureTrees(sobeyRoot, "SOBEY");
        EnsureTrees(avidRoot, "AVID");
        EnsureTrees(premiereRoot, "PREMIERE");
        EnsureTrees(davinciRoot, "DAVINCI");

        var dfnInfo = await ecss.GetDigitalFileInformationAsync(dfn, ct);
        if (dfnInfo?.StartTimeCode is null)
        {
            return FailEnabled(response, sobeyRoot, avidRoot, premiereRoot, davinciRoot);
        }

        var cueSheet = await ecss.GetMaterialCueSheetAsync(dfn, ct);
        if (cueSheet is null)
        {
            CleanupCreating(sobeyRoot, avidRoot, premiereRoot, davinciRoot, dfn, suffix);
            return FailEnabled(response, sobeyRoot, avidRoot, premiereRoot, davinciRoot);
        }

        var markers = BuildMarkers(dfnInfo.StartTimeCode, cueSheet);

        if (premiereRoot is not null)
        {
            var creating = Path.Combine(premiereRoot, "PREMIERE", "Creating", $"{dfn}{suffix}.csv");
            await PremiereWriter.WriteAsync(creating, markers, ct);
        }

        if (avidRoot is not null)
        {
            var creating = Path.Combine(avidRoot, "AVID", "Creating", $"{dfn}{suffix}.txt");
            await AvidWriter.WriteAsync(creating, markers, ct);
        }

        if (davinciRoot is not null)
        {
            var creating = Path.Combine(davinciRoot, "DAVINCI", "Creating", $"{dfn}{suffix}.edl");
            await DaVinciWriter.WriteAsync(creating, dfn, suffix, markers, _fps, ct);
        }

        if (sobeyRoot is not null)
        {
            var creating = Path.Combine(sobeyRoot, "SOBEY", "Creating", $"{dfn}{suffix}.xml");
            await SobeyWriter.WriteAsync(creating, markers, _fps, ct);
        }

        if (davinciRoot is not null)
        {
            response.DaVinciStatus = TryPromote(davinciRoot, "DAVINCI", dfn, suffix, ".edl") ? "0" : "1";
        }

        if (premiereRoot is not null)
        {
            response.PremiereStatus = TryPromote(premiereRoot, "PREMIERE", dfn, suffix, ".csv") ? "0" : "1";
        }

        if (avidRoot is not null)
        {
            response.AvidStatus = TryPromote(avidRoot, "AVID", dfn, suffix, ".txt") ? "0" : "1";
        }

        if (sobeyRoot is not null)
        {
            response.SobeyStatus = TryPromote(sobeyRoot, "SOBEY", dfn, suffix, ".xml") ? "0" : "1";
        }

        return response;
    }

    public static List<LocatorMarker> BuildMarkers(string startTimeCode, MaterialCueSheet cueSheet)
    {
        var markers = new List<LocatorMarker>
        {
            new(startTimeCode, "E035", "e035", MarkerKind.Secondary)
        };

        foreach (var cue in cueSheet.CuePoints)
        {
            var part = cue.PartNumberText;
            if (!string.IsNullOrEmpty(cue.TimeCodeSOM))
            {
                markers.Add(new LocatorMarker(
                    cue.TimeCodeSOM,
                    $"{part}-I",
                    $"{part}-i",
                    MarkerKind.InPoint));
            }

            foreach (var evt in cue.SegmentEvents)
            {
                if (string.IsNullOrEmpty(evt.TimeCodeEvent) || string.IsNullOrEmpty(evt.EventCode))
                {
                    continue;
                }

                markers.Add(new LocatorMarker(
                    evt.TimeCodeEvent,
                    evt.EventCode,
                    evt.EventCode.ToLowerInvariant(),
                    MarkerKind.Secondary));
            }

            if (!string.IsNullOrEmpty(cue.TimeCodeEOS))
            {
                markers.Add(new LocatorMarker(
                    cue.TimeCodeEOS,
                    $"{part}-O",
                    $"{part}-o",
                    MarkerKind.OutPoint));
            }
        }

        return markers;
    }

    private string? ResolveOptional(string? path)
    {
        if (string.IsNullOrWhiteSpace(path))
        {
            return null;
        }

        return pathMapper.Resolve(path);
    }

    private static void EnsureTrees(string? root, string system)
    {
        if (root is null)
        {
            return;
        }

        var systemDir = Path.Combine(root, system);
        var creating = Path.Combine(systemDir, "Creating");
        Directory.CreateDirectory(creating);
    }

    private static bool TryPromote(string root, string system, string dfn, string suffix, string ext)
    {
        var creating = Path.Combine(root, system, "Creating", $"{dfn}{suffix}{ext}");
        var finalPath = Path.Combine(root, system, $"{dfn}{suffix}{ext}");
        try
        {
            if (File.Exists(finalPath))
            {
                File.Delete(finalPath);
            }

            File.Move(creating, finalPath);
            return true;
        }
        catch
        {
            return false;
        }
    }

    private static void CleanupCreating(
        string? sobey,
        string? avid,
        string? premiere,
        string? davinci,
        string dfn,
        string suffix)
    {
        TryDelete(premiere, "PREMIERE", dfn, suffix, ".csv");
        TryDelete(avid, "AVID", dfn, suffix, ".txt");
        TryDelete(davinci, "DAVINCI", dfn, suffix, ".edl");
        TryDelete(sobey, "SOBEY", dfn, suffix, ".xml");
    }

    private static void TryDelete(string? root, string system, string dfn, string suffix, string ext)
    {
        if (root is null)
        {
            return;
        }

        var path = Path.Combine(root, system, "Creating", $"{dfn}{suffix}{ext}");
        try
        {
            if (File.Exists(path))
            {
                File.Delete(path);
            }
        }
        catch
        {
            // ignore cleanup failures
        }
    }

    private static GenerateLocatorResponse FailEnabled(
        GenerateLocatorResponse response,
        string? sobey,
        string? avid,
        string? premiere,
        string? davinci)
    {
        if (davinci is not null) response.DaVinciStatus = "1";
        if (premiere is not null) response.PremiereStatus = "1";
        if (avid is not null) response.AvidStatus = "1";
        if (sobey is not null) response.SobeyStatus = "1";
        return response;
    }
}
