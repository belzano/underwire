// -----------------------------------------------------------------
// Underwire 2026.
// -----------------------------------------------------------------

namespace Underwire.Authentication.Steam;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using Underwire.Core.Http;
using Underwire.Core.Json;


public class AppOwnershipResult : SteamResult
{
    public int AppId { get; set; }
    public ulong OwnerSteamId { get; set; }
    public bool OwnsApp { get; set; }
    public bool Permanent { get; set; }
    public string Timestamp { get; set; }
}

public class PublisherAppOwnership
{
    public List<AppOwnershipResult> Apps { get; set; } = new List<AppOwnershipResult>();
}

public class SteamPlayerSummaries
{
    public List<SteamPlayerSummary> Players { get; set; }
}

public enum SteamPersonaState
{
    Offline = 0,
    Online = 1,
    Busy = 2,
    Away = 3,
    Snooze = 4,
    LookingToTrade = 5,
    LookingToPlay = 6
}

public enum SteamCommunityVisibleState
{
    Private = 1,
    Public = 2
}

public enum SteamProfileState
{
    Configured = 1
}

public enum SteamCommentPermission
{
    None = 0,
    AllowPublicComments = 1
}

public enum SteamPersonaStateFlag
{
    None = 0,
    HasRichPresence = 1,
    InJoinableGame = 2,
    OnlineUsingWeb = 256,
    OnlineUsingMobile = 512,
    OnlineUsingBigPicture = 1024
}

public class SteamPlayerSummary
{
    [JsonPropertyName("steamid")]
    public string SteamId { get; set; }

    [JsonPropertyName("communityvisibilitystate")]
    public SteamCommunityVisibleState CommunityVisibilityState { get; set; }

    [JsonPropertyName("profilestate")]
    public SteamProfileState ProfileState { get; set; }

    [JsonPropertyName("personaname")]
    public string PersonaName { get; set; }

    [JsonPropertyName("lastlogoff")]
    [JsonConverter(typeof(JsonDateTimeUnixEpochSecondsConverter))]
    public DateTime LastLogOff { get; set; }

    [JsonPropertyName("commentpermission")]
    public SteamCommentPermission CommentPermission { get; set; }

    [JsonPropertyName("profileurl")]
    public string ProfileUrl { get; set; }

    [JsonPropertyName("avatar")]
    public string Avatar { get; set; }

    [JsonPropertyName("avatarmedium")]
    public string AvatarMedium { get; set; }

    [JsonPropertyName("avatarfull")]
    public string AvatarFull { get; set; }

    [JsonPropertyName("personastate")]
    public SteamPersonaState PersonaState { get; set; }

    [JsonPropertyName("realname")]
    public string RealName { get; set; }

    [JsonPropertyName("primaryclanid")]
    public string PrimaryClanId { get; set; }

    [JsonPropertyName("timecreated")]
    [JsonConverter(typeof(JsonDateTimeUnixEpochSecondsConverter))]
    public DateTime TimeCreated { get; set; }

    [JsonPropertyName("personastateflags")]
    public int PersonaStateFlags { get; set; }

    [JsonPropertyName("loccountrycode")]
    public string LocCountryCode { get; set; }

    [JsonPropertyName("locstatecode")]
    public string LocStateCode { get; set; }

    [JsonPropertyName("loccityid")]
    public int LocCityId { get; set; }
}

public class SteamUserClient
{
    private readonly ServiceClientHelper _serviceClientHelper;

    public SteamUserClient(ServiceClientHelper serviceClientHelper)
    {
        this._serviceClientHelper = serviceClientHelper;
    }

    private sealed class AppOwnershipResponse
    {
        public AppOwnershipResult AppOwnership { get; set; }
    }

    public async Task<AppOwnershipResult> CheckAppOwnership(string key, uint appId, ulong steamId)
    {
        string url = $"https://api.steampowered.com/ISteamUser/CheckAppOwnership/v1/?key={key}&format=json&appId={appId}&steamId={steamId}";

        AppOwnershipResponse response = await this._serviceClientHelper.Send<AppOwnershipResponse>(HttpMethod.Get, url);
        return response.AppOwnership;
    }

    private sealed class PublisherAppOwnershipResponse
    {
        public PublisherAppOwnership AppOwnership { get; set; }
    }

    public async Task<PublisherAppOwnership> GetPublisherAppOwnership(string key, ulong steamId)
    {
        string url = $"https://api.steampowered.com/ISteamUser/GetPublisherAppOwnership/v2/?key={key}&format=json&steamId={steamId}";

        PublisherAppOwnershipResponse response = await this._serviceClientHelper.Send<PublisherAppOwnershipResponse>(HttpMethod.Get, url);
        return response.AppOwnership;
    }

    /// <summary>
    /// https://developer.valvesoftware.com/wiki/Steam_Web_API#GetPlayerSummaries_.28v0002.29
    /// </summary>
    /// <param name="key"></param>
    /// <param name="steamIds"></param>
    /// <returns></returns>
    public async Task<List<SteamPlayerSummary>> GetPlayerSummaries(string key, IEnumerable<ulong> steamIds)
    {
        string steamIdsStr = string.Join(",", steamIds); // comma separated steam ids
        string url = $"https://api.steampowered.com/ISteamUser/GetPlayerSummaries/v2/?key={key}&steamids={steamIdsStr}";

        SteamResponse<SteamPlayerSummaries> response = await this._serviceClientHelper.Send<SteamResponse<SteamPlayerSummaries>>(HttpMethod.Get, url);
        return response.Response != null && response.Response.Players != null ? response.Response.Players : new List<SteamPlayerSummary>();
    }

    public async Task<SteamPlayerSummary> GetPlayerSummary(string key, ulong steamId)
    {
        List<SteamPlayerSummary> players = await this.GetPlayerSummaries(key, new[] { steamId });
        return players.FirstOrDefault();
    }
}
