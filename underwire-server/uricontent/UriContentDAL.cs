// -----------------------------------------------------------------
// Underwire 2026.
// -----------------------------------------------------------------
namespace Underwire.Server.UriContent;

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System.IO;

public class UriContentDAL : IUriContentDAL
{
    private readonly ILogger<UriContentDAL> logger;

    private readonly IServiceProvider serviceProvider;

    List<IUriContentImplDAL> contentDals = new List<IUriContentImplDAL>();

    public UriContentDAL(ILogger<UriContentDAL> logger,
                         IServiceProvider serviceProvider)
    {
        this.logger = logger;
        this.serviceProvider = serviceProvider;
    }

    public Task<Stream?> RetrieveContent(System.Uri contentUri)
    {
        return this.GetContentHandler(contentUri).RetrieveContent(contentUri);
    }

    public async Task<T?> RetrieveContent<T>(System.Uri contentUri, Func<Stream?, T?> deserializer)
        where T : class
    {
        using Stream? stream = await this.GetContentHandler(contentUri).RetrieveContent(contentUri);
        return deserializer(stream);
    }

    public async Task<T?> RetrieveContent<T>(System.Uri contentUri, Func<Stream?, Task<T?>> deserializer)
        where T : class
    {
        using Stream? stream = await this.GetContentHandler(contentUri).RetrieveContent(contentUri);
        return await deserializer(stream);
    }

    public Task<T?> RetrieveContent<T>(System.Uri contentUri)
        where T : class
    {
        return this.GetContentHandler(contentUri).RetrieveContent<T>(contentUri);
    }

    public Task<List<Uri>> ListContent(System.Uri contentDirUri)
    {
        return this.GetContentHandler(contentDirUri).ListContent(contentDirUri);
    }

    public Task StoreContent<T>(Uri contentUri, T contentEntity)
        where T : class
    {
        return this.GetContentHandler(contentUri).StoreContent<T>(contentUri, contentEntity);
    }

    public Task StoreContent(System.Uri contentUri, Stream contentStream)
    {
        return this.GetContentHandler(contentUri).StoreContent(contentUri, contentStream);
    }

    public async Task StoreContent<T>(System.Uri contentUri, T contentEntity, Func<T?, Stream> serializer)
        where T : class
    {
        using Stream stream = serializer(contentEntity);
        await this.GetContentHandler(contentUri).StoreContent(contentUri, stream);
    }

    public async Task StoreContent<T>(System.Uri contentUri, T contentEntity, Func<T?, Task<Stream>> serializer)
        where T : class
    {
        using Stream stream = await serializer(contentEntity);
        await this.GetContentHandler(contentUri).StoreContent(contentUri, stream);
    }

    public Task DeleteContent(System.Uri contentUri)
    {
        return this.GetContentHandler(contentUri).DeleteContent(contentUri);
    }

    private IUriContentImplDAL GetContentHandler(Uri contentUri)
    {
        IUriContentImplDAL? contentDal = this.serviceProvider.GetKeyedService<IUriContentImplDAL>(contentUri.Scheme);
        if (contentDal is null)
        {
            this.logger.LogWarning($"No content handler for uri [{contentUri}]");
            throw new NotSupportedException($"No content handler for uri [{contentUri}]");
        }

        return contentDal;
    }
}
