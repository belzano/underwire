// -----------------------------------------------------------------
// Underwire 2026.
// -----------------------------------------------------------------
namespace Underwire.Server.Telemetry.DAL;

using Microsoft.Extensions.Logging;
using Underwire.Server.Telemetry.Configuration;
using Underwire.Server.UriContent;

public class TelemetryEventUriContentDAL : ITelemetryEventDAL
{
    private readonly ILogger<TelemetryEventUriContentDAL> logger;

    private readonly IUriContentDAL uriContentDal;

    private readonly TelemetryConfig telemetryConfig;

    public TelemetryEventUriContentDAL(
        ILogger<TelemetryEventUriContentDAL> logger,
        IUriContentDAL uriContentDal,
        TelemetryConfig telemetryConfig)
    {
        this.logger = logger;
        this.uriContentDal = uriContentDal;
        this.telemetryConfig = telemetryConfig;
    }

    public async Task SaveTelemetryEvents(List<TelemetryEvent> telemetryEvents)
    {
        var contentUriStr = this.telemetryConfig?.EventsStorageUri;
        if (string.IsNullOrEmpty(contentUriStr))
        {
            this.logger.LogError($"No content URI defined, {telemetryEvents.Count} telemetry events lost");
            return;
        }

        Uri contentUri = new Uri(contentUriStr);
        foreach (var telemetryEvent in telemetryEvents)
            await this.uriContentDal.StoreContent<TelemetryEvent>(contentUri, telemetryEvent);
    }
}

