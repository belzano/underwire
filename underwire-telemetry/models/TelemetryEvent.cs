// -----------------------------------------------------------------
// Underwire 2026.
// -----------------------------------------------------------------


// -----------------------------------------------------------------
namespace Underwire.Server.Telemetry;

using System.Text.Json.Serialization;

public abstract class TelemetryEvent
{
    [JsonIgnore]
    public abstract string EventName { get; }
}
