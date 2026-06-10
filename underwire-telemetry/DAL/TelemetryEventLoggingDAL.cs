// -----------------------------------------------------------------
// Underwire 2026.
// -----------------------------------------------------------------


// -----------------------------------------------------------------
namespace Underwire.Server.Telemetry.DAL;

using Microsoft.Extensions.Logging;
using Underwire.Core.Extensions;

public class TelemetryEventLoggingDAL : ITelemetryEventDAL
{
    private readonly ILogger<TelemetryEventLoggingDAL> logger;

    public TelemetryEventLoggingDAL(ILoggerFactory loggerFactory)
    {
        this.logger = loggerFactory.CreateLogger<TelemetryEventLoggingDAL>();
    }

    public Task SaveTelemetryEvents(List<TelemetryEvent> telemetryEvents)
    {
        foreach (var telemetryEvent in telemetryEvents)
            this.logger.LogInformation(telemetryEvent.ToJsonLine());

        return Task.CompletedTask;
    }
}

