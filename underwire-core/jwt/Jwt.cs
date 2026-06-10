// -----------------------------------------------------------------
// Underwire 2026.
// -----------------------------------------------------------------

using System.Text.Json.Serialization;

namespace Underwire.Core.Jwt;

public class JwtHeader
{
    [JsonPropertyName("alg")]
    public string Algorithm { get; set; }

    [JsonPropertyName("kid")]
    public string KeyId { get; set; }

    [JsonPropertyName("typ")]
    public string Type { get; set; }
}

public class JwtPayload
{
    [JsonPropertyName("sub")]
    public string Subject { get; set; }

    [JsonPropertyName("aud")]
    public string Audience { get; set; }

    [JsonPropertyName("azp")]
    public string AuthorizedParty { get; set; }

    [JsonPropertyName("iss")]
    public string Issuer { get; set; }

    [JsonPropertyName("iat")]
    //[JsonConverter(typeof(UnixDateTimeJsonConverter))]
    public DateTime IssuedAt { get; set; }

    [JsonPropertyName("exp")]
    //[JsonConverter(typeof(UnixDateTimeJsonConverter))]
    public DateTime Expiration { get; set; }
}
