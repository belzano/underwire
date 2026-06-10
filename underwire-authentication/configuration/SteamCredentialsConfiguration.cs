// -----------------------------------------------------------------
// Underwire 2026.
// -----------------------------------------------------------------
namespace Underwire.Authentication.Configuration;

using System.Text.Json.Serialization;

public class SteamCredentialsConfiguration
{
    [JsonPropertyName("appId")]
    required public uint AppId { get; set; }

    [JsonPropertyName("webApiKey")]
    required public string WebApiKey { get; set; }

    [JsonPropertyName("microTxnApiUrl")]
    public string MicroTxnApiUrl { get; set; } = "https://api.steampowered.com/ISteamMicroTxnSandbox";
}
