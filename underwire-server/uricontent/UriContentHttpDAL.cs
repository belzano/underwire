// -----------------------------------------------------------------
// Underwire 2026.
// -----------------------------------------------------------------
namespace Underwire.Server.UriContent;

using System;
using System.IO;
using System.Net;
using System.Net.Http.Headers;
using System.Threading;
using Underwire.Server.Http;

internal sealed class UriContentHttpDAL : IUriContentImplDAL
{
    public static readonly string[] SUPPORTED_SCHEMES = new[] { Uri.UriSchemeHttp, Uri.UriSchemeHttps };

    private readonly IHttpClientFactory httpClientFactory;

    public UriContentHttpDAL(IUriContentDAL uriGenericDAL,
                            IHttpClientFactory httpClientFactory)
    {
        this.httpClientFactory = httpClientFactory;
    }

    public bool CanHandle(Uri contentUri)
    {
        return SUPPORTED_SCHEMES.Contains(contentUri.Scheme);
    }

    public async Task<Stream?> RetrieveContent(System.Uri contentUri)
    {
        if (!this.CanHandle(contentUri))
        {
            throw new NotSupportedException($"cannot handle [{contentUri}]");
        }

        try
        {
            using var httpClient = this.httpClientFactory.CreateClient("content");
            Stream result = await httpClient.SendAsync(HttpMethod.Get, contentUri);

            return result;
        }
        catch (HttpRequestException ex)
        {
            if (ex.StatusCode == HttpStatusCode.NotFound)
                return null;
            throw;
        }
    }

    public async Task<T?> RetrieveContent<T>(System.Uri contentUri)
        where T : class
    {
        if (!this.CanHandle(contentUri))
        {
            throw new NotSupportedException($"cannot handle [{contentUri}]");
        }

        try
        {
            using var httpClient = this.httpClientFactory.CreateClient("content");
            T? result = await httpClient.SendAsync<T>(HttpMethod.Get, contentUri);

            return result;
        }
        catch (HttpRequestException ex)
        {
            if (ex.StatusCode == HttpStatusCode.NotFound)
                return null;
            throw;
        }
    }

    public Task<List<Uri>> ListContent(System.Uri contentDirUri)
    {
        throw new NotSupportedException();
    }

    public async Task StoreContent(System.Uri contentUri, Stream contentStream)
    {
        if (!this.CanHandle(contentUri))
        {
            throw new NotSupportedException($"cannot handle [{contentUri}]");
        }

        using var httpClient = this.httpClientFactory.CreateClient("content");
        using HttpRequestMessage requestMessage = new HttpRequestMessage(HttpMethod.Put, contentUri)
        {
            Content = new StreamContent(contentStream),
        };
        requestMessage.Content.Headers.ContentType = new MediaTypeHeaderValue("application/octet-stream");
        requestMessage.Content.Headers.Add("x-ms-blob-type", "BlockBlob");

        using HttpResponseMessage response = await httpClient.SendAsync(requestMessage, CancellationToken.None);
        response.EnsureSuccessStatusCode();
    }

    public async Task StoreContent<T>(System.Uri contentUri, T contentEntity)
        where T : class
    {
        if (!this.CanHandle(contentUri))
        {
            throw new NotSupportedException($"cannot handle [{contentUri}]");
        }

        using var httpClient = this.httpClientFactory.CreateClient("content");
        await httpClient.SendAsync<T>(HttpMethod.Put, contentUri, contentEntity);
    }

    public async Task DeleteContent(System.Uri contentUri)
    {
        if (!this.CanHandle(contentUri))
        {
            throw new NotSupportedException($"cannot handle [{contentUri}]");
        }

        using var httpClient = this.httpClientFactory.CreateClient("content");
        await httpClient.SendAsync(HttpMethod.Delete, contentUri);
    }
}
