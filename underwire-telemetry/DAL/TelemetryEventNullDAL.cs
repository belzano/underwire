// -----------------------------------------------------------------
// Underwire 2026.
// -----------------------------------------------------------------


// -----------------------------------------------------------------
namespace Underwire.Server.Telemetry.DAL;

public class TelemetryEventNullDAL : ITelemetryEventDAL
{
    public Task SaveTelemetryEvents(List<TelemetryEvent> telemetryEvents)
    {
        return Task.CompletedTask;
    }
}

