// -----------------------------------------------------------------
// Underwire 2026.
// -----------------------------------------------------------------

namespace Underwire.Core.Jwt;

using System.Buffers.Text;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

/// <summary>
/// Json Web Token Helper. cf. http://jwt.io
/// </summary>
public static class JwtHelper
{
    private static readonly string JWT_BASE64_HEADER = Base64Url.EncodeToString(Encoding.ASCII.GetBytes("{\"alg\":\"HS256\",\"typ\":\"JWT\"}"));

    public static string CreateToken(JwtClaims jwtClaims, string jwtSecret)
    {
        return CreateToken(JsonSerializer.Serialize(jwtClaims), jwtSecret);
    }

    public static string CreateToken(string jwtClaimsJson, string jwtSecret)
    {
        string base64Payload = Base64Url.EncodeToString(Encoding.UTF8.GetBytes(jwtClaimsJson));

        HMACSHA256 hmac = new HMACSHA256(Base64Url.DecodeFromChars(jwtSecret));
        byte[] signature = hmac.ComputeHash(Encoding.ASCII.GetBytes(JWT_BASE64_HEADER + "." + base64Payload));
        string base64Signature = Base64Url.EncodeToString(signature);

        return JWT_BASE64_HEADER + "." + base64Payload + "." + base64Signature;
    }

    public static bool ValidateToken<T>(string token, string jwtSecret, out T? jwtClaims) where T : class
    {
        jwtClaims = null;

        string jsonPayload;
        if (!ValidateToken(token, jwtSecret, out jsonPayload))
        {
            return false;
        }

        jwtClaims = JsonSerializer.Deserialize<T>(jsonPayload);
        return true;
    }

    public static bool ValidateToken(string token, string jwtSecret, out string? jsonPayload)
    {
        jsonPayload = null;
        string[] tokenParts = token.Split('.');

        if (tokenParts == null || tokenParts.Length != 3)
        {
            return false;
        }

        string base64Header = tokenParts[0];
        string base64Payload = tokenParts[1];
        string base64Signature = tokenParts[2];

        if (base64Header != JWT_BASE64_HEADER)
        {
            return false;
        }

        HMACSHA256 hmac = new HMACSHA256(Base64Url.DecodeFromChars(jwtSecret));
        byte[] signature = hmac.ComputeHash(Encoding.ASCII.GetBytes(base64Header + "." + base64Payload));

        if (base64Signature != Base64Url.EncodeToString(signature))
        {
            return false;
        }

        jsonPayload = Encoding.ASCII.GetString(Base64Url.DecodeFromChars(base64Payload));
        return true;
    }

    public static bool ParseToken<T>(string token, out T? jwtClaims) where T : class
    {
        jwtClaims = null;

        string? jsonPayload;
        if (!ParseToken(token, out jsonPayload))
        {
            return false;
        }

        jwtClaims = JsonSerializer.Deserialize<T>(jsonPayload);
        return true;
    }

    public static bool ParseToken(string token, out string? jsonPayload)
    {
        jsonPayload = null;
        string[] tokenParts = token.Split('.');

        if (tokenParts == null || tokenParts.Length != 3)
        {
            return false;
        }

        string base64Payload = tokenParts[1];

        jsonPayload = Encoding.ASCII.GetString(Base64Url.DecodeFromChars(base64Payload));
        return true;
    }
}
