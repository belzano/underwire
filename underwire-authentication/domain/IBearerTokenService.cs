// -----------------------------------------------------------------
// Underwire 2026.
// -----------------------------------------------------------------
namespace Underwire.Authentication;

using System.Security.Claims;

public interface IBearerTokenService
{
    string CreateBearerToken(ClaimsIdentity claimsIdentity);
}
