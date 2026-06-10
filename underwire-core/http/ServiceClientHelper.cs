// -----------------------------------------------------------------
// Underwire 2026.
// -----------------------------------------------------------------

namespace Underwire.Core.Http;

using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Underwire.Core.Extensions;



public class ServiceClientHelper : IDisposable
{
    private readonly ILogger<ServiceClientHelper> logger;

    private HttpClient _httpClient;

    public ServiceClientHelper(ILogger<ServiceClientHelper> logger)
    {
        this.logger = logger;
        this._httpClient = new HttpClient
        {
            Timeout = TimeSpan.FromSeconds(5)
        };
    }

    public Task<Response> Send<Response>(HttpMethod method, string url, Dictionary<string, string> headers = null)
    {
        return this.InternalSend<Response>(method, url, headers);
    }

    public Task<Response> Send<Response>(HttpMethod method, string url, string body, string contentType, Dictionary<string, string> headers = null, bool throwException = true)
    {
        return this.InternalSend<Response>(method, url, headers, body, contentType, throwException);
    }

    public Task<Response> Send<Request, Response>(HttpMethod method, string url, Request request, Dictionary<string, string> headers = null)
    {
        return this.InternalSend<Response>(method, url, headers, JsonSerializer.Serialize(request), "application/json");
    }

    public async Task Send(HttpMethod method, string url, Dictionary<string, string> headers = null)
    {
        using (HttpResponseMessage response = await this.InternalSend(method, url, headers))
        {
        }
    }

    public async Task Send<Request>(HttpMethod method, string url, Request request, Dictionary<string, string> headers = null)
    {
        using (HttpResponseMessage response = await this.InternalSend(method, url, headers, JsonSerializer.Serialize(request), "application/json"))
        {
        }
    }

    public async Task<Response> Send<Response>(HttpMethod method, string url, List<KeyValuePair<string, string>> values, Dictionary<string, string> headers = null)
    {
        using (FormUrlEncodedContent content = new FormUrlEncodedContent(values))
        {
            return await this.InternalSend<Response>(method, url, headers, content);
        }
    }

    public async Task Send(HttpMethod method, string url, List<KeyValuePair<string, string>> values, Dictionary<string, string> headers = null)
    {
        using (FormUrlEncodedContent content = new FormUrlEncodedContent(values))
        using (HttpResponseMessage response = await this.InternalSend(method, url, headers, content))
        {
        }
    }

    public async Task Send(HttpMethod method, string url, byte[] data, Dictionary<string, string> headers = null)
    {
        using (ByteArrayContent content = new ByteArrayContent(data))
        using (HttpResponseMessage response = await this.InternalSend(method, url, headers, content))
        {
        }
    }

    public async Task<HttpResponseMessage> Send(HttpRequestMessage request)
    {
        return await this._httpClient.SendAsync(request, HttpCompletionOption.ResponseHeadersRead);
    }

    public async Task<HttpResponseMessage> SendRaw<Request>(HttpMethod method, string url, Request request, Dictionary<string, string> headers = null)
    {
        HttpResponseMessage response = await this.InternalSend(method, url, headers, JsonSerializer.Serialize(request), "application/json", throwException: false);
        return response;
    }

    public async Task<HttpResponseMessage> SendRaw(HttpMethod method, string url, Dictionary<string, string> headers = null)
    {
        HttpResponseMessage response = await this.InternalSend(method, url, headers, null, throwException: false);
        return response;
    }

    public async Task<HttpResponseMessage> SendRaw(HttpMethod method, string url, Dictionary<string, string> headers = null, string body = null, string contentType = null, bool throwException = true)
    {
        if (string.IsNullOrEmpty(body))
        {
            return await this.InternalSend(method, url, headers, null, throwException);
        }

        using (StringContent content = new StringContent(body, Encoding.UTF8, contentType))
        {
            return await this.InternalSend(method, url, headers, content, throwException);
        }
    }

    private async Task<Response> InternalSend<Response>(HttpMethod method, string url, Dictionary<string, string> headers, string body, string contentType, bool throwException = true)
    {
        if (string.IsNullOrEmpty(body))
        {
            return await this.InternalSend<Response>(method, url, headers, null, throwException);
        }

        using (StringContent content = new StringContent(body, Encoding.UTF8, contentType))
        {
            return await this.InternalSend<Response>(method, url, headers, content, throwException);
        }
    }

    private async Task<HttpResponseMessage> InternalSend(HttpMethod method, string url, Dictionary<string, string> headers, string body, string contentType, bool throwException = true)
    {
        if (string.IsNullOrEmpty(body))
        {
            return await this.InternalSend(method, url, headers, null, throwException);
        }

        using (StringContent content = new StringContent(body, Encoding.UTF8, contentType))
        {
            return await this.InternalSend(method, url, headers, content, throwException);
        }
    }

    private async Task<Response> InternalSend<Response>(HttpMethod method, string url, Dictionary<string, string> headers, HttpContent content = null, bool throwException = true)
    {
        using (HttpResponseMessage response = await this.InternalSend(method, url, headers, content, throwException))
        {
            return JsonSerializer.Deserialize<Response>(await response.Content.ReadAsStreamAsync());
        }
    }

    private async Task<HttpResponseMessage> InternalSend(HttpMethod method, string url, Dictionary<string, string> headers, HttpContent content = null, bool throwException = true)
    {
        using (HttpRequestMessage request = BuildRequest(method, url, headers, content))
        {
            HttpResponseMessage response = await this.Send(request);

            if ((int)response.StatusCode == 429)
            {
                if (response.Headers != null)
                {
                    this.logger.LogWarning($"HttpStatusCode 429 from {url} with response headers [{response.Headers.Dump()}]");
                }
            }
            //else if ((int)response.StatusCode != 200)
            //{
            //    string requestDump = await request.Dump();
            //    string responseDump = await response.Dump();
            //    logger.LogError($"HttpStatusCode {(int)response.StatusCode} from {url} on request {requestDump} : response [{responseDump}]");
            //}

            if (url.Contains("api.twitch.tv"))
            {
                // Ratelimit-Limit — The rate at which points are added to your bucket. This is the average number of requests per minute you can make over an extended period of time.
                // Ratelimit-Remaining — The number of points you have left to use.       
                // Ratelimit-Reset — A Unix epoch timestamp of when your bucket is reset to full.
                response.Headers.TryGetValues("RateLimit-Limit", out IEnumerable<string> limit);
                response.Headers.TryGetValues("RateLimit-Remaining", out IEnumerable<string> remaining);
                response.Headers.TryGetValues("RateLimit-Reset", out IEnumerable<string> reset);

                if (remaining != null && int.TryParse(remaining?.StringJoin(), out int remainingInt) && remainingInt < 1000)
                    this.logger.LogInformation($"API ratelimit info limit={limit?.StringJoin()} remaining={remaining?.StringJoin()} reset={reset?.StringJoin()}");
            }

            if (throwException)
            {
                response.EnsureSuccessStatusCode();
            }
            return response;
        }
    }

    private static HttpRequestMessage BuildRequest(HttpMethod method, string url, Dictionary<string, string> headers, HttpContent content)
    {
        HttpRequestMessage request = new HttpRequestMessage
        {
            RequestUri = new Uri(url),
            Method = method
        };

        if (headers != null)
        {
            foreach (var header in headers)
            {
                request.Headers.Add(header.Key, header.Value);
            }
        }

        if (content != null)
        {
            request.Content = content;
        }

        return request;
    }

    public void Dispose()
    {
        throw new NotImplementedException();
    }
}
