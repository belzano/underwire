// -----------------------------------------------------------------
// Underwire 2026.
// -----------------------------------------------------------------
namespace Underwire.Authentication;

using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using System.Threading.Tasks;
using Underwire.Authentication.Configuration;
using Underwire.Authentication.Models;
using Underwire.Core.Configuration;

public class BearerCredentialsValidator : ICredentialsValidator
{
    private readonly ILogger<BearerCredentialsValidator> logger;

    private readonly IConfigurationProvider<BearerCredentialsConfiguration> configurationProvider;

    public BearerCredentialsValidator(
        ILogger<BearerCredentialsValidator> logger,
        IConfigurationProvider<BearerCredentialsConfiguration> configurationProvider)
    {
        this.logger = logger;
        this.configurationProvider = configurationProvider;
    }

    public async Task<CredentialsValidationResult> Authenticate(CredentialsValidationRequest validationParams)
    {
        if (this.configurationProvider.Config == null)
            return new CredentialsValidationResult { ResultCode = CredentialsValidationResultCode.NotAuthorized };

        string token = validationParams.Credentials;
        List<string> serviceValidationKeys = this.configurationProvider.Config.ServiceValidationKeys;
        List<SecurityKey> serviceValidationKeys2 = new List<SecurityKey>();

        TokenValidationParameters tokenValidationParameters = new TokenValidationParameters
        {
            ValidateLifetime = true,
            ValidIssuer = null,
            //ValidAudience = $"{this.coreServiceConfig.Environment}",
            ValidateAudience = false,
            ValidTypes = new[] { "jwt", "JWT" },
            ValidateIssuerSigningKey = true,
            TryAllIssuerSigningKeys = false,
            IssuerSigningKeys = serviceValidationKeys2,
        };

        JsonWebTokenHandler jsonWebTokenHandler = new JsonWebTokenHandler();
        TokenValidationResult tokenValidationResult = await jsonWebTokenHandler.ValidateTokenAsync(token, tokenValidationParameters);
        if (!tokenValidationResult.IsValid)
        {
            this.logger.LogDebug($"Authentication failure [{tokenValidationResult.Exception.Message}]");
            return new CredentialsValidationResult
            {
                ResultCode = CredentialsValidationResultCode.NotAuthorized
            };
        }

        return new CredentialsValidationResult
        {
            ResultCode = CredentialsValidationResultCode.Success,
            ClaimsIdentity = tokenValidationResult.ClaimsIdentity,
        };
    }
}
