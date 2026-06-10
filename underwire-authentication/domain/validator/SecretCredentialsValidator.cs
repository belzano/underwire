// -----------------------------------------------------------------
// Underwire 2026.
// -----------------------------------------------------------------

namespace Underwire.Authentication;

using Microsoft.Extensions.Logging;
using System;
using System.Security.Claims;
using System.Threading.Tasks;
using Underwire.Authentication.Configuration;
using Underwire.Authentication.Models;
using Underwire.Core.Configuration;
using Underwire.Core.Jwt;

public class SecretCredentialsValidator : ICredentialsValidator
{
    private readonly ILogger logger;
    private readonly IConfigurationProvider<SecretCredentialsConfiguration> configurationProvider;

    public SecretCredentialsValidator(
        ILogger<SecretCredentialsValidator> logger,
        IConfigurationProvider<SecretCredentialsConfiguration> configurationProvider)
    {
        this.logger = logger;
        this.configurationProvider = configurationProvider;
    }

    public async Task<CredentialsValidationResult> Authenticate(CredentialsValidationRequest validationParams)
    {
        ArgumentNullException.ThrowIfNull(validationParams);
        string[] credentialTokens = validationParams.Credentials.Split('|');
        string claimedRole = credentialTokens[0];
        string credentials = credentialTokens[1];

        if (this.configurationProvider.Config == null)
            return new CredentialsValidationResult { ResultCode = CredentialsValidationResultCode.NotAuthorized };

        if (!this.configurationProvider.Config.JwtSecrets.TryGetValue(claimedRole, out string? jwtSecret))
            return new CredentialsValidationResult { ResultCode = CredentialsValidationResultCode.NotAuthorized };

        if (!JwtHelper.ValidateToken(credentials, jwtSecret, out JwtClaims? jwtClaims) || jwtClaims is null)
        {
            return new CredentialsValidationResult { ResultCode = CredentialsValidationResultCode.NotAuthorized };
        }

        if (jwtClaims.Expiration < DateTime.UtcNow)
            return new CredentialsValidationResult { ResultCode = CredentialsValidationResultCode.NotAuthorized };

        if (jwtClaims.Subject != jwtClaims.Issuer)
            return new CredentialsValidationResult { ResultCode = CredentialsValidationResultCode.NotAuthorized };

        if (jwtClaims.Role != claimedRole)
            return new CredentialsValidationResult { ResultCode = CredentialsValidationResultCode.NotAuthorized };

        if (string.IsNullOrEmpty(jwtClaims.Subject))
            return new CredentialsValidationResult { ResultCode = CredentialsValidationResultCode.NotAuthorized };

        await Task.CompletedTask;

        return new CredentialsValidationResult
        {
            ResultCode = CredentialsValidationResultCode.Success,
            ClaimsIdentity = new ClaimsIdentity(new List<Claim>
            {
                new Claim(ClaimTypes.Name, jwtClaims.Subject),
                new Claim(ClaimTypes.NameIdentifier, jwtClaims.Subject),
                new Claim(ClaimTypes.Role, jwtClaims.Role),
            }, "secret"),
        };
    }
}
