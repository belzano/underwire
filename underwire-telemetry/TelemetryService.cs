// -----------------------------------------------------------------
// Underwire 2026.
// -----------------------------------------------------------------
using Underwire.Server.Telemetry.DAL;

namespace Underwire.Server.Telemetry;

public class TelemetryService : ITelemetryService
{
    private readonly ITelemetryEventDAL telemetryEventDAL;

    public TelemetryService(
        ITelemetryEventDAL telemetryEventDAL)
    {
        this.telemetryEventDAL = telemetryEventDAL;
    }

    public Task PublishEvent(TelemetryEvent telemetryEvent)
    {
        return this.telemetryEventDAL.SaveTelemetryEvents([telemetryEvent]);
    }
}

