using Tsd.Ecss.Locator.Configuration;
using Tsd.Ecss.Locator.Models;
using Tsd.Ecss.Locator.PathMapping;
using Tsd.Ecss.Locator.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.Configure<LocatorOptions>(options =>
{
    builder.Configuration.Bind(options);
    builder.Configuration.GetSection(LocatorOptions.SectionName).Bind(options);
});

builder.Services.AddHttpClient<IEcssClient, EcssClient>();
builder.Services.AddSingleton<IClock, SystemClock>();
builder.Services.AddSingleton(sp =>
{
    var opts = sp.GetRequiredService<Microsoft.Extensions.Options.IOptions<LocatorOptions>>().Value;
    return new PathMapper(opts.PathMaps);
});
builder.Services.AddScoped<GenerateLocatorService>();

var app = builder.Build();

app.MapPost("/_GenerateLocator_V02", async (
    GenerateLocatorRequest request,
    GenerateLocatorService service,
    CancellationToken ct) =>
{
    var result = await service.GenerateAsync(request, ct);
    return Results.Json(result);
});

app.MapGet("/health", () => Results.Ok(new { status = "ok" }));

app.Run();

public partial class Program;
