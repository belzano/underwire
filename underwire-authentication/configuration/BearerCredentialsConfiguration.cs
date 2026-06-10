// -----------------------------------------------------------------
// Underwire 2026.
// -----------------------------------------------------------------
namespace Underwire.Authentication.Configuration;

using System.Text.Json.Serialization;

public class BearerCredentialsConfiguration
{
    [JsonPropertyName("serviceValidationKeys")]
    public List<string> ServiceValidationKeys { get; init; } = new List<string>();

    [JsonPropertyName("jwtSecret")]
    required public string JwtSecret { get; set; }

    [JsonPropertyName("tokenTTL")]
    //[JsonConverter(typeof(Timesp))]
    public TimeSpan TokenTTL { get; set; } = TimeSpan.FromHours(4);
}
