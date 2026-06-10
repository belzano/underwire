// -----------------------------------------------------------------
// Underwire 2026.
// -----------------------------------------------------------------
namespace Underwire.AspNetCore.Authorization;

using Microsoft.AspNetCore.Authorization;
using Underwire.Server.Authorization;

public class AuthorizeRoleAttribute : AuthorizeAttribute
{
    public AuthorizeRoleAttribute(SecurityRole role)
    {
        this.Roles = role.GetShortName();
    }

    public AuthorizeRoleAttribute(params SecurityRole[] roles)
    {
        this.Roles = roles.GetShortNames();
    }
}
