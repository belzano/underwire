// -----------------------------------------------------------------
// Underwire 2026.
// -----------------------------------------------------------------

namespace Underwire.Authentication.Steam;

using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using Underwire.Core.Http;

public class SteamMicroTxnGetUserInfoResult
{
    public string State { get; set; }
    public string Country { get; set; }
    public string Currency { get; set; }
    public string Status { get; set; }
}

public class SteamMicroTxnInfoResult
{
    [JsonPropertyName("orderid")]
    public string OrderId { get; set; }

    [JsonPropertyName("transid")]
    public string TransactionId { get; set; }
}

public enum SteamMicroTxnStatus
{
    Init,
    Approved,
    Succeeded,
    Failed,
    Refunded,
    PartialRefund,
    Chargedback
}

public class SteamMicroTxnItem
{
    [JsonPropertyName("itemid")]
    public int ItemId { get; set; }

    [JsonPropertyName("qty")]
    public int Quantity { get; set; }

    [JsonPropertyName("amount")]
    public int Amount { get; set; }

    [JsonPropertyName("vat")]
    public int VAT { get; set; }

    [JsonPropertyName("itemstatus")]
    public SteamMicroTxnStatus ItemStatus { get; set; }
}

public class SteamMicroTxnQueryTxnResult
{
    [JsonPropertyName("orderid")]
    public string OrderId { get; set; }

    [JsonPropertyName("transid")]
    public string TransactionId { get; set; }

    [JsonPropertyName("steamid")]
    public string SteamId { get; set; }

    [JsonPropertyName("status")]
    public SteamMicroTxnStatus Status { get; set; }

    [JsonPropertyName("currency")]
    public string Currency { get; set; }

    [JsonPropertyName("time")]
    public DateTime Time { get; set; }

    [JsonPropertyName("country")]
    public string Country { get; set; }

    [JsonPropertyName("usstate")]
    public string UsState { get; set; }

    [JsonPropertyName("timecreated")]
    public DateTime TimeCreated { get; set; }

    [JsonPropertyName("items")]
    public List<SteamMicroTxnItem> Items { get; set; }
}

public class SteamMicroTxnClient
{
    private readonly ILogger<SteamMicroTxnClient> _logger;
    private readonly ServiceClientHelper _serviceClientHelper;

    public SteamMicroTxnClient(ILogger<SteamMicroTxnClient> logger,
                               ServiceClientHelper serviceClientHelper)
    {
        this._logger = logger;
        this._serviceClientHelper = serviceClientHelper;
    }

    /// <summary>
    /// https://partner.steamgames.com/doc/webapi/ISteamMicroTxn#GetUserInfo
    /// </summary>
    /// <param name="key"></param>
    /// <param name="appId"></param>
    /// <param name="steamId"></param>
    /// <returns></returns>
    public async Task<SteamMicroTxnGetUserInfoResult> GetUserInfo(string urlPrefix, string key, uint appId, ulong steamId)
    {
        SteamResponse<SteamParamsWithResults<SteamMicroTxnGetUserInfoResult>> response = await this._serviceClientHelper.Send<SteamResponse<SteamParamsWithResults<SteamMicroTxnGetUserInfoResult>>>(
                    HttpMethod.Get, $"{urlPrefix}/GetUserInfo/v2/?key={key}&format=json&appId={appId}&steamid={steamId}");

        if (response.Response.Error != null)
        {
            this._logger.LogError($"Error in Steam MicroTxn UserInfo for steamId {steamId}: [{response.Response.Error.ErrorCode}] {response.Response.Error.ErrorDesc}");
            return null;
        }

        SteamMicroTxnGetUserInfoResult result = response.Response.Params;

        if (result.Status != "Active" && result.Status != "Trusted")
        {
            this._logger.LogWarning($"ISteamMicroTxn/GetUserInfo status={result.Status} for steamId={steamId}, country={result.Country}, currency={result.Currency}");
        }

        return result;
    }
}
