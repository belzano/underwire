// -----------------------------------------------------------------
// Underwire 2026.
// -----------------------------------------------------------------
namespace Underwire.Server.Http;

using System.Text.Json;

public static class HttpResponseMessageExtensions
{
    public static async Task<T?> ReadAsObjectAsync<T>(this HttpResponseMessage httpResponse)
        where T : class
    {
        if (httpResponse.StatusCode == System.Net.HttpStatusCode.NoContent)
            return null;

        string responseBodyStr = await httpResponse.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<T>(responseBodyStr);
    }
}
