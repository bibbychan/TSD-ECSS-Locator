using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Options;
using Tsd.Ecss.Locator.Configuration;
using Tsd.Ecss.Locator.Models;

namespace Tsd.Ecss.Locator.Services;

public sealed class EcssClient(HttpClient http, IOptions<LocatorOptions> options) : IEcssClient
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    private readonly IReadOnlyList<string> _hosts = options.Value.EcssApiHosts
        .Where(h => !string.IsNullOrWhiteSpace(h))
        .Select(h => h.TrimEnd('/'))
        .ToList();

    public Task<DigitalFileInformation?> GetDigitalFileInformationAsync(string dfn, CancellationToken ct = default)
    {
        var body = new
        {
            TVBDigitalFileNumber = dfn,
            TVBTapeNumber = "",
            TVBEpisodeNumber = "",
            RequestMode = 0
        };
        return PostAsync<DigitalFileInformation>("GetDigitalFileInformation", body, ct);
    }

    public Task<MaterialCueSheet?> GetMaterialCueSheetAsync(string dfn, CancellationToken ct = default)
    {
        var body = new { DigitalFileNumber = dfn };
        return PostAsync<MaterialCueSheet>("GetMaterialCueSheet", body, ct);
    }

    private async Task<T?> PostAsync<T>(string apiName, object body, CancellationToken ct) where T : class
    {
        foreach (var host in _hosts)
        {
            try
            {
                var url = $"{host}/{apiName}";
                using var response = await http.PostAsJsonAsync(url, body, ct);
                if (!response.IsSuccessStatusCode)
                {
                    continue;
                }

                await using var stream = await response.Content.ReadAsStreamAsync(ct);
                if (stream.Length == 0 && response.Content.Headers.ContentLength is null or 0)
                {
                    // Some servers omit Content-Length; try deserialize anyway
                }

                var result = await JsonSerializer.DeserializeAsync<T>(stream, JsonOptions, ct);
                if (result is not null)
                {
                    return result;
                }
            }
            catch (Exception)
            {
                // Fail over to next host — match PHP curl behaviour
            }
        }

        return null;
    }
}
