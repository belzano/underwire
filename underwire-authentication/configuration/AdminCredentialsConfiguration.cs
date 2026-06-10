// -----------------------------------------------------------------
// Underwire 2026.
// -----------------------------------------------------------------
namespace Underwire.Authentication.Configuration;

using System.Text.Json.Serialization;

public class AdminCredentialsConfiguration
{
    [JsonPropertyName("jwtSecret")]
    required public string JwtSecret { get; set; }
}
