// -----------------------------------------------------------------
// Underwire 2026.
// -----------------------------------------------------------------
namespace Underwire.Server.Http;

using System.Net.Http.Headers;

public static class HttpRequestHeadersExtensions
{
    public static HttpRequestHeaders AddRange(this HttpRequestHeaders headers, Dictionary<string, string>? additionalHeaders)
    {
        ArgumentNullException.ThrowIfNull(headers);

        if (additionalHeaders is not null)
        {
            foreach (var kv in additionalHeaders)
            {
                headers.Add(kv);
            }
        }

        return headers;
    }

    public static HttpRequestHeaders Add(this HttpRequestHeaders headers, KeyValuePair<string, string> headerPair)
    {
        ArgumentNullException.ThrowIfNull(headers);

        headers.Add(headerPair.Key, headerPair.Value);
        return headers;
    }

    public static HttpRequestHeaders Add(this HttpRequestHeaders headers, Dictionary<string, string>? headerPairs)
    {
        ArgumentNullException.ThrowIfNull(headers);

        if (headerPairs is null)
        {
            return headers;
        }

        foreach (var headerPair in headerPairs)
        {
            headers.Add(headerPair);
        }

        return headers;
    }
}
