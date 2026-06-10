// -----------------------------------------------------------------
// Underwire 2026.
// -----------------------------------------------------------------


// -----------------------------------------------------------------

namespace Underwire.Server.UriContent;

public interface IUriContentDAL
{
    Task<Stream?> RetrieveContent(System.Uri contentUri);

    Task<T?> RetrieveContent<T>(System.Uri contentUri)
        where T : class;

    Task<T?> RetrieveContent<T>(System.Uri contentUri, Func<Stream?, T?> deserializer)
    where T : class;

    Task<T?> RetrieveContent<T>(System.Uri contentUri, Func<Stream?, Task<T?>> deserializer)
        where T : class;

    Task<List<Uri>> ListContent(System.Uri contentDirUri);

    Task StoreContent<T>(System.Uri contentUri, T contentEntity)
        where T : class;

    Task StoreContent(System.Uri contentUri, Stream contentStream);

    Task StoreContent<T>(System.Uri contentUri, T contentEntity, Func<T?, Stream> serializer)
        where T : class;

    Task StoreContent<T>(System.Uri contentUri, T contentEntity, Func<T?, Task<Stream>> serializer)
        where T : class;

    Task DeleteContent(System.Uri contentUri);
}
