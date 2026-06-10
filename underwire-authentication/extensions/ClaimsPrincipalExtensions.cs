// -----------------------------------------------------------------
// Underwire 2026.
// -----------------------------------------------------------------

namespace Underwire.Authentication;

using System.Security.Claims;

public static class ClaimsPrincipalExtensions
{
    public static string? GetUserId(this ClaimsPrincipal claimsPrincipal)
    {
        IEnumerable<Claim> claims = claimsPrincipal.Claims;
        var match = claims.FirstOrDefault(c => c.Type == ClaimTypes.Name);
        return match?.Value;
    }
}
