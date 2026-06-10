// -----------------------------------------------------------------
// Underwire 2026.
// -----------------------------------------------------------------

namespace Underwire.Authentication;

using Microsoft.Extensions.Logging;
using System.Security.Claims;
using System.Threading.Tasks;
using Underwire.Authentication.Configuration;
using Underwire.Authentication.Models;
using Underwire.Core.Configuration;
using Underwire.Server.Authorization;

public class DevCredentialsValidator : ICredentialsValidator
{
    private readonly ILogger logger;
    private readonly IAccountService accountService;
    private readonly IConfigurationProvider<DevCredentialsConfiguration> configurationProvider;

    public DevCredentialsValidator(
        ILogger<DevCredentialsValidator> logger,
        IAccountService accountService,
        IConfigurationProvider<DevCredentialsConfiguration> configurationProvider)
    {
        this.logger = logger;
        this.accountService = accountService;
        this.configurationProvider = configurationProvider;
    }

    public async Task<CredentialsValidationResult> Authenticate(CredentialsValidationRequest validationParams)
    {
        if (this.configurationProvider.Config == null)
            return new CredentialsValidationResult { ResultCode = CredentialsValidationResultCode.NotAuthorized };

        string displayName = validationParams.Credentials;
        AuthenticationParams authParams = new AuthenticationParams
        {
            PlatformId = $"nul-{displayName}",
            DisplayName = displayName,
            AvatarUrl = ""
        };

        AuthenticationRecordDetails recordDetails = await this.accountService.UpsertAccountAndProfileEntities(authParams);

        return new CredentialsValidationResult
        {
            ResultCode = CredentialsValidationResultCode.Success,
            RecordDetails = recordDetails,
            ClaimsIdentity = new ClaimsIdentity(new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, recordDetails.UserId),
                new Claim(ClaimTypes.Name, displayName),
                new Claim(ClaimTypes.Role, SecurityRole.Player.GetShortName()),
                new Claim("Country", "CA"),
                new Claim("Currency", "CAD"),
            }, "dev"),
        };
    }
}
