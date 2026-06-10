// -----------------------------------------------------------------
// Underwire 2026.
// -----------------------------------------------------------------

namespace Underwire.Authentication.Configuration;

using System.Text.Json.Serialization;

public class SecretCredentialsConfiguration
{
    [JsonPropertyName("jwtSecrets")]
    public Dictionary<string, string> JwtSecrets { get; set; } = new Dictionary<string, string>();
}

