// -----------------------------------------------------------------
// Underwire 2026.
// -----------------------------------------------------------------


// -----------------------------------------------------------------
namespace Underwire.Server.Telemetry.DAL;

public interface ITelemetryEventDAL
{
    Task SaveTelemetryEvents(List<TelemetryEvent> telemetryEvents);
}
