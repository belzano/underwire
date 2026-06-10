// -----------------------------------------------------------------
// Underwire 2026.
// -----------------------------------------------------------------

using Underwire.Authentication.Models;

namespace Underwire.Authentication;

public interface ICredentialsValidatorService
{
    Task<CredentialsValidationResult> Authenticate(string scheme, string token);
}
