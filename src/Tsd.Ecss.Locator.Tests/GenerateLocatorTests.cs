using System.Text.Json;
using Microsoft.Extensions.Options;
using Tsd.Ecss.Locator.Configuration;
using Tsd.Ecss.Locator.Models;
using Tsd.Ecss.Locator.PathMapping;
using Tsd.Ecss.Locator.Services;

namespace Tsd.Ecss.Locator.Tests;

public class GenerateLocatorTests
{
    private const string Dfn = "3000655617";

    [Fact]
    public async Task Generate_WritesAllSystems_AndReturnsOkStatus()
    {
        var root = Path.Combine(Path.GetTempPath(), "locator-test-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(root);

        try
        {
            var dfi = JsonSerializer.Deserialize<DigitalFileInformation>(
                await File.ReadAllTextAsync(FixturePath($"GetDigitalFileInformation_{Dfn}.response.json")));
            var cue = JsonSerializer.Deserialize<MaterialCueSheet>(
                await File.ReadAllTextAsync(FixturePath($"GetMaterialCueSheet_{Dfn}.response.json")));

            var ecss = new FakeEcssClient(dfi!, cue!);
            var options = Options.Create(new LocatorOptions { Fps = 25, PathMaps = [] });
            var clock = new FixedClock(new DateTimeOffset(2026, 12, 9, 12, 4, 28, TimeSpan.FromHours(8)));
            var service = new GenerateLocatorService(ecss, new PathMapper([]), options, clock);

            var result = await service.GenerateAsync(new GenerateLocatorRequest
            {
                DFN = Dfn,
                JobID = "test-job",
                SobeyLocatorPath = root + Path.DirectorySeparatorChar,
                AvidLocatorPath = root + Path.DirectorySeparatorChar,
                PremiereLocatorPath = root + Path.DirectorySeparatorChar,
                DaVinciLocatorPath = root + Path.DirectorySeparatorChar
            });

            Assert.Equal("test-job", result.JobID);
            Assert.Equal("0", result.SobeyStatus);
            Assert.Equal("0", result.AvidStatus);
            Assert.Equal("0", result.PremiereStatus);
            Assert.Equal("0", result.DaVinciStatus);

            Assert.True(File.Exists(Path.Combine(root, "AVID", $"{Dfn}_20261209120428.txt")));
            Assert.True(File.Exists(Path.Combine(root, "DAVINCI", $"{Dfn}_20261209120428.edl")));
            Assert.True(File.Exists(Path.Combine(root, "PREMIERE", $"{Dfn}_20261209120428.csv")));
            Assert.True(File.Exists(Path.Combine(root, "SOBEY", $"{Dfn}_20261209120428.xml")));
        }
        finally
        {
            try { Directory.Delete(root, recursive: true); } catch { /* ignore */ }
        }
    }

    [Fact]
    public async Task Generate_EcssFailure_ReturnsStatus1()
    {
        var root = Path.Combine(Path.GetTempPath(), "locator-fail-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(root);
        try
        {
            var ecss = new FakeEcssClient(null, null);
            var options = Options.Create(new LocatorOptions { Fps = 25 });
            var service = new GenerateLocatorService(ecss, new PathMapper([]), options, new SystemClock());

            var result = await service.GenerateAsync(new GenerateLocatorRequest
            {
                DFN = Dfn,
                JobID = "fail-job",
                AvidLocatorPath = root + Path.DirectorySeparatorChar
            });

            Assert.Equal("fail-job", result.JobID);
            Assert.Equal("1", result.AvidStatus);
            Assert.Null(result.SobeyStatus);
        }
        finally
        {
            try { Directory.Delete(root, recursive: true); } catch { /* ignore */ }
        }
    }

    private static string FixturePath(string fileName)
    {
        var linked = Path.Combine(AppContext.BaseDirectory, "TestData", "fixtures", "ecss", fileName);
        if (File.Exists(linked))
        {
            return linked;
        }

        return Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "..", "fixtures", "ecss", fileName));
    }

    private sealed class FakeEcssClient(DigitalFileInformation? dfi, MaterialCueSheet? cue) : IEcssClient
    {
        public Task<DigitalFileInformation?> GetDigitalFileInformationAsync(string dfn, CancellationToken ct = default)
            => Task.FromResult(dfi);

        public Task<MaterialCueSheet?> GetMaterialCueSheetAsync(string dfn, CancellationToken ct = default)
            => Task.FromResult(cue);
    }

    private sealed class FixedClock(DateTimeOffset now) : IClock
    {
        public DateTimeOffset Now => now;
    }
}
