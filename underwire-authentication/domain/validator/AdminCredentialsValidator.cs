// -----------------------------------------------------------------
// Underwire 2026.
// -----------------------------------------------------------------

namespace Underwire.Authentication;

using Microsoft.Extensions.Logging;
using System.Security.Claims;
using Underwire.Authentication.Configuration;
using Underwire.Authentication.Models;
using Underwire.Core.Configuration;
using Underwire.Core.Jwt;
using Underwire.Server.Authorization;

public class AdminCredentialsValidator : ICredentialsValidator
{
    private readonly ILogger logger;
    private readonly IConfigurationProvider<AdminCredentialsConfiguration> configurationProvider;

    public AdminCredentialsValidator(
        ILogger<AdminCredentialsValidator> logger,
        IConfigurationProvider<AdminCredentialsConfiguration> configurationProvider)
    {
        this.logger = logger;
        this.configurationProvider = configurationProvider;
    }

    public async Task<CredentialsValidationResult> Authenticate(CredentialsValidationRequest validationParams)
    {
        if (this.configurationProvider.Config == null)
            return new CredentialsValidationResult { ResultCode = CredentialsValidationResultCode.NotAuthorized };

        string adminId = this.AuthenticateAdmin(validationParams.Credentials);
        if (string.IsNullOrEmpty(adminId))
            return new CredentialsValidationResult { ResultCode = CredentialsValidationResultCode.NotAuthorized };

        await Task.CompletedTask;

        return new CredentialsValidationResult
        {
            ResultCode = CredentialsValidationResultCode.Success,
            ClaimsIdentity = new ClaimsIdentity(new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, adminId),
                new Claim(ClaimTypes.Role, SecurityRole.Admin.GetShortName())
            }, "admin"),
        };
    }

    private string AuthenticateAdmin(string authToken)
    {
        if (!JwtHelper.ValidateToken(authToken, this.configurationProvider.Config.JwtSecret, out JwtClaims jwtClaims))
        {
            // in dev, we authorize the token to be the subject
            // Useful to allow testing with Postman
            //if (_hostingEnvironment.IsDevelopment())
            //{
            //    return authToken;
            //}

            return null;
        }

        if (jwtClaims.Expiration < DateTime.UtcNow)
        {
            return null;
        }

        if (jwtClaims.Subject != jwtClaims.Issuer)
        {
            return null;
        }

        if (jwtClaims.Role != "admin")
        {
            return null;
        }

        // TODO validate audience

        return jwtClaims.Subject;
    }
}
