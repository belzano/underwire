// -----------------------------------------------------------------
// Underwire 2026.
// -----------------------------------------------------------------
namespace Underwire.Authentication;

using Microsoft.Extensions.Logging;
using System.Security.Claims;
using System.Threading.Tasks;
using Underwire.Authentication.Configuration;
using Underwire.Authentication.Models;
using Underwire.Authentication.Steam;
using Underwire.Core.Configuration;
using Underwire.Server.Authorization;

public class SteamCredentialsValidator : ICredentialsValidator
{
    private readonly ILogger logger;
    private readonly IAccountService accountService;
    private readonly SteamUserAuthClient _steamUserAuthClient;
    private readonly SteamUserClient _steamUserClient;
    private readonly SteamMicroTxnClient _steamMicroTxnClient;
    private readonly IConfigurationProvider<SteamCredentialsConfiguration> configurationProvider;

    public SteamCredentialsValidator(
        ILogger<SteamCredentialsValidator> logger,
        IAccountService accountService,
        SteamUserAuthClient steamUserAuthClient,
        SteamUserClient steamUserClient,
        SteamMicroTxnClient steamMicroTxnClient,
        IConfigurationProvider<SteamCredentialsConfiguration> configurationProvider)
    {
        this.logger = logger;
        this.accountService = accountService;
        this._steamUserAuthClient = steamUserAuthClient;
        this._steamUserClient = steamUserClient;
        this._steamMicroTxnClient = steamMicroTxnClient;
        this.configurationProvider = configurationProvider;
    }

    public async Task<CredentialsValidationResult> Authenticate(CredentialsValidationRequest validationParams)
    {
        SteamCredentialsConfiguration? config = this.configurationProvider.Config;
        if (config == null)
            return new CredentialsValidationResult { ResultCode = CredentialsValidationResultCode.NotAuthorized };

        (ulong steamId, bool vacBanned, bool publisherBanned) = await this.AuthenticateSteam(config, validationParams.Credentials);
        if (steamId == 0)
            return new CredentialsValidationResult { ResultCode = CredentialsValidationResultCode.NotAuthorized };

        if (vacBanned == true || publisherBanned == true)
            return new CredentialsValidationResult { ResultCode = CredentialsValidationResultCode.Forbidden };

        SteamPlayerSummary steamPlayerSummary = await this._steamUserClient.GetPlayerSummary(config.WebApiKey, steamId);
        string displayName = steamPlayerSummary?.PersonaName ?? string.Empty;
        string avatarUrl = steamPlayerSummary?.AvatarFull ?? string.Empty;

        SteamMicroTxnGetUserInfoResult userInfoResult = await this._steamMicroTxnClient.GetUserInfo(config.MicroTxnApiUrl, config.WebApiKey, config.AppId, steamId);
        string countryCode = userInfoResult?.Country ?? string.Empty;
        string currency = userInfoResult?.Currency ?? string.Empty;

        AuthenticationParams authParams = new AuthenticationParams
        {
            PlatformId = $"stm-{steamId}",
            DisplayName = displayName,
            AvatarUrl = avatarUrl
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
                new Claim("Country", countryCode),
                new Claim("Currency", currency),
            }, "steam"),
        };
    }

    private async Task<(ulong, bool, bool)> AuthenticateSteam(SteamCredentialsConfiguration config, string ticket)
    {
        AuthenticateUserTicketResult authenticateUserTicketResult = await this._steamUserAuthClient.AuthenticateUserTicket(
            config.WebApiKey,
            config.AppId,
            ticket);

        if (authenticateUserTicketResult == null)
        {
            return (0, false, false);
        }

        ulong steamId = ulong.Parse(authenticateUserTicketResult.SteamId);

        AppOwnershipResult result = await this._steamUserClient.CheckAppOwnership(
            config.WebApiKey,
            config.AppId,
            steamId);

        if (result == null || !result.OwnsApp)
        {
            return (0, false, false);
        }

        return (steamId, authenticateUserTicketResult.VacBanned, authenticateUserTicketResult.PublisherBanned);
    }
}
