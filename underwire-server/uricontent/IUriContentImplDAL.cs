// -----------------------------------------------------------------
// Underwire 2026.
// -----------------------------------------------------------------
namespace Underwire.Server.UriContent;

public interface IUriContentImplDAL
{
    bool CanHandle(System.Uri contentUri);

    Task<Stream?> RetrieveContent(System.Uri contentUri);

    Task<T?> RetrieveContent<T>(System.Uri contentUri)
        where T : class;

    Task<List<Uri>> ListContent(System.Uri contentDirUri);

    Task StoreContent(System.Uri contentUri, Stream contentStream);

    Task StoreContent<T>(System.Uri contentUri, T contentEntity)
        where T : class;

    Task DeleteContent(System.Uri contentUri);
}

