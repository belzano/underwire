// -----------------------------------------------------------------
// Underwire 2026.
// -----------------------------------------------------------------


// -----------------------------------------------------------------
namespace Underwire.Server.Telemetry.Configuration;

public class TelemetryConfig
{
    public string? EventsStorageUri { get; init; }

    public EventsPublicationTargetType EventsPublicationTarget { get; init; }
}
