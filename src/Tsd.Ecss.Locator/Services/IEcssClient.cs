using Tsd.Ecss.Locator.Models;

namespace Tsd.Ecss.Locator.Services;

public interface IEcssClient
{
    Task<DigitalFileInformation?> GetDigitalFileInformationAsync(string dfn, CancellationToken ct = default);
    Task<MaterialCueSheet?> GetMaterialCueSheetAsync(string dfn, CancellationToken ct = default);
}
