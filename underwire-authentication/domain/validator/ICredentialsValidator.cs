// -----------------------------------------------------------------
// Underwire 2026.
// -----------------------------------------------------------------
namespace Underwire.Authentication;

using Underwire.Authentication.Models;

public interface ICredentialsValidator
{
    public Task<CredentialsValidationResult> Authenticate(CredentialsValidationRequest validationParams);
}
