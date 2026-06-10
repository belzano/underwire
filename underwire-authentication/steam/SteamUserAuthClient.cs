// -----------------------------------------------------------------
// Underwire 2026.
// -----------------------------------------------------------------

namespace Underwire.Authentication.Steam;

using Microsoft.Extensions.Logging;
using System.Net.Http;
using System.Threading.Tasks;
using Underwire.Core.Http;

public class AuthenticateUserTicketResult : SteamResult
{
    public string SteamId { get; set; }
    public string OwnerSteamId { get; set; }
    public bool VacBanned { get; set; }
    public bool PublisherBanned { get; set; }
}

public class SteamUserAuthClient
{
    private readonly ILogger<SteamUserAuthClient> _logger;
    private readonly ServiceClientHelper _serviceClientHelper;

    public SteamUserAuthClient(ILogger<SteamUserAuthClient> logger,
                                ServiceClientHelper serviceClientHelper)
    {
        this._logger = logger;
        this._serviceClientHelper = serviceClientHelper;
    }

    public async Task<AuthenticateUserTicketResult> AuthenticateUserTicket(string key, uint appId, string ticket)
    {
        string url = $"https://api.steampowered.com/ISteamUserAuth/AuthenticateUserTicket/v1/?key={key}&format=json&appId={appId}&ticket={ticket}";

        SteamResponse<SteamParams<AuthenticateUserTicketResult>> response =
            await this._serviceClientHelper.Send<SteamResponse<SteamParams<AuthenticateUserTicketResult>>>(HttpMethod.Get, url);

        if (response.Response.Error != null)
        {
            this._logger.LogWarning($"Cannot authenticate Steam User Ticket {ticket}: [{response.Response.Error.ErrorCode}] {response.Response.Error.ErrorDesc}");
        }

        return response.Response.Params;
    }
}
