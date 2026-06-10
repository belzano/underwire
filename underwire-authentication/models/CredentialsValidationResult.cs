// -----------------------------------------------------------------
// Underwire 2026.
// -----------------------------------------------------------------

using System.Security.Claims;

namespace Underwire.Authentication.Models;

public enum CredentialsValidationResultCode
{
    Undefined,
    Success,
    Forbidden,
    NotAuthorized,
}

public class CredentialsValidationResult
{
    required public CredentialsValidationResultCode ResultCode { get; set; }

    public ClaimsIdentity? ClaimsIdentity { get; set; }

    public AuthenticationRecordDetails? RecordDetails { get; set; }
};
