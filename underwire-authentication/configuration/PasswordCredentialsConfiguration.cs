// -----------------------------------------------------------------
// Underwire 2026.
// -----------------------------------------------------------------

namespace Underwire.Authentication.Configuration;

using System.Text.Json.Serialization;
using Underwire.Server.Authorization;

public class PasswordCredentialsConfiguration
{
    [JsonPropertyName("passwordAuthenticationEntries")]
    public Dictionary<string, PasswordAuthenticationEntry>? PasswordAuthenticationEntries { get; init; }
}

public class PasswordAuthenticationEntry
{
    [JsonPropertyName("passwords")]
    public List<string> Passwords { get; init; } = new List<string>();

    [JsonPropertyName("roles")]
    public List<SecurityRole> Roles { get; init; } = new List<SecurityRole>();
}

