// -----------------------------------------------------------------
// Underwire 2026.
// -----------------------------------------------------------------
namespace Underwire.Server.Http;

using System.Text.Json;

public static class HttpClientExtensions
{
    public static async Task<TResponse?> SendAsync<TRequest, TResponse>(this HttpClient httpClient, HttpMethod verb, Uri uri, TRequest request, Dictionary<string, string>? headers = null, CancellationToken? cancellationToken = null)
        where TRequest : class
        where TResponse : class
    {
        ArgumentNullException.ThrowIfNull(httpClient);

        using HttpRequestMessage requestMessage = new HttpRequestMessage(verb, uri)
        {
            Content = new StringContent(JsonSerializer.Serialize(request)),
        };
        requestMessage.Headers.Add(headers);

        using HttpResponseMessage response = await httpClient.SendAsync(requestMessage, cancellationToken ?? CancellationToken.None);
        response.EnsureSuccessStatusCode();

        TResponse? result = await response.ReadAsObjectAsync<TResponse>();
        return result;
    }

    public static async Task<Stream> SendAsync(this HttpClient httpClient, HttpMethod verb, Uri uri, Dictionary<string, string>? headers = null, CancellationToken? cancellationToken = null)
    {
        using HttpRequestMessage requestMessage = new HttpRequestMessage(verb, uri);
        requestMessage.Headers.Add(headers);

        using HttpResponseMessage response = await httpClient.SendAsync(requestMessage, cancellationToken ?? CancellationToken.None);
        response.EnsureSuccessStatusCode();

        Stream httpContentStream = await response.Content.ReadAsStreamAsync();

        // Copy, as the stream is bound to the HttpResponse and will be disposed when leaving scope
        Stream result = new MemoryStream();
        await httpContentStream.CopyToAsync(result);
        result.Seek(0, SeekOrigin.Begin);
        return result;
    }

    public static async Task<TResponse?> SendAsync<TResponse>(this HttpClient httpClient, HttpMethod verb, Uri uri, Dictionary<string, string>? headers = null, CancellationToken? cancellationToken = null)
        where TResponse : class
    {
        using HttpRequestMessage requestMessage = new HttpRequestMessage(verb, uri);
        requestMessage.Headers.Add(headers);

        using HttpResponseMessage response = await httpClient.SendAsync(requestMessage, cancellationToken ?? CancellationToken.None);
        response.EnsureSuccessStatusCode();

        TResponse? result = await response.ReadAsObjectAsync<TResponse>();
        return result;
    }

    public static async Task SendAsync<TRequest>(this HttpClient httpClient, HttpMethod verb, Uri uri, TRequest request, Dictionary<string, string>? headers = null, CancellationToken? cancellationToken = null)
        where TRequest : class
    {
        ArgumentNullException.ThrowIfNull(httpClient);

        using HttpRequestMessage requestMessage = new HttpRequestMessage(verb, uri)
        {
            Content = new StringContent(JsonSerializer.Serialize(request)),
        };
        requestMessage.Headers.Add(headers);

        using HttpResponseMessage response = await httpClient.SendAsync(requestMessage, cancellationToken ?? CancellationToken.None);
        response.EnsureSuccessStatusCode();
    }
}
