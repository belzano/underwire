// -----------------------------------------------------------------
// Underwire 2026.
// -----------------------------------------------------------------


// -----------------------------------------------------------------
namespace Underwire.Server.Telemetry;

public interface ITelemetryService
{
    Task PublishEvent(TelemetryEvent telemetryEvent);
}
