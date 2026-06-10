// -----------------------------------------------------------------
// Underwire 2026.
// -----------------------------------------------------------------

namespace Underwire.Server.Authorization;

using System.Security.Claims;

public enum SecurityRole
{
    Player,  
    Admin,
}

public static class SecurityRoleExtensions
{
    public static string GetShortName(this SecurityRole role)
    {
        switch (role)
        {
            case SecurityRole.Player:
                return "player";
             case SecurityRole.Admin:
                return "admin";

            default:
                throw new NotSupportedException($"Security role {role} is not supported");
        }
    }

    public static string GetShortNames(this IEnumerable<SecurityRole> roles)
    {
        return string.Join(",", roles.Distinct().Select(r => r.GetShortName()));
    }

    public static bool IsInRole(this ClaimsPrincipal claims, SecurityRole role)
    {
        return claims.IsInRole(role.GetShortName());
    }
}
