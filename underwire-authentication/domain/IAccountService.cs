// -----------------------------------------------------------------
// Underwire 2026.
// -----------------------------------------------------------------

using Underwire.Authentication.Models;

namespace Underwire.Authentication;

public interface IAccountService
{
    public Task<AuthenticationRecordDetails> UpsertAccountAndProfileEntities(AuthenticationParams authParams);
}
