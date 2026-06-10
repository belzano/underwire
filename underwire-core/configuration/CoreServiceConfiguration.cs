// -----------------------------------------------------------------
// Underwire 2026.
// -----------------------------------------------------------------

using System.Text.Json.Serialization;

namespace Underwire.Core.Configuration;

public class CoreServiceConfiguration
{
    [JsonPropertyName("environment")]
    required public string Environment { get; init; }
}

