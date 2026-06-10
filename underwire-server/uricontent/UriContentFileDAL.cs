// -----------------------------------------------------------------
// Underwire 2026.
// -----------------------------------------------------------------


// -----------------------------------------------------------------

namespace Underwire.Server.UriContent;

using System.IO;
using System.Text.Json;

internal sealed class UriContentFileDAL : IUriContentImplDAL
{
    public static readonly string[] SUPPORTED_SCHEMES = new[] { Uri.UriSchemeFile };

    public bool CanHandle(Uri contentUri)
    {
        return SUPPORTED_SCHEMES.Contains(contentUri.Scheme);
    }

    public Task<Stream?> RetrieveContent(System.Uri contentUri)
    {
        if (!this.CanHandle(contentUri))
        {
            throw new NotSupportedException($"cannot handle [{contentUri}]");
        }

        Stream? stream = null;
        try
        {
            stream = File.OpenRead(contentUri.LocalPath);
        }
        catch (Exception ex) when (ex is DirectoryNotFoundException || ex is FileNotFoundException)
        {
            stream = null;
        }
        return Task.FromResult<Stream?>(stream);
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
            using (Stream fs = File.OpenRead(contentUri.LocalPath))
            {
                return await JsonSerializer.DeserializeAsync<T>(fs);
            }
        }
        catch (Exception ex) when (ex is DirectoryNotFoundException || ex is FileNotFoundException)
        {
            return null;
        }
    }

    public async Task<List<Uri>> ListContent(System.Uri contentDirUri)
    {
        await Task.CompletedTask;

        if (!this.CanHandle(contentDirUri))
        {
            throw new NotSupportedException($"cannot handle [{contentDirUri}]");
        }

        List<Uri> contentUris = new List<Uri>();
        try
        {
            string[] fileList = Directory.GetFiles(contentDirUri.LocalPath, "*", SearchOption.AllDirectories);
            foreach (var fsEntry in fileList)
            {
                contentUris.Add(new Uri($"{contentDirUri.Scheme}://{fsEntry}"));
            }
        }
        catch (DirectoryNotFoundException)
        {
        }

        return contentUris;
    }

    public async Task StoreContent(System.Uri contentUri, Stream contentStream)
    {
        if (!this.CanHandle(contentUri))
        {
            throw new NotSupportedException($"cannot handle [{contentUri}]");
        }

        string? directoryName = Path.GetDirectoryName(contentUri.LocalPath);
        if (directoryName is not null)
            Directory.CreateDirectory(directoryName);

        using (FileStream fs = File.OpenWrite(contentUri.LocalPath))
        {
            await contentStream.CopyToAsync(fs);
        }
    }

    public async Task StoreContent<T>(System.Uri contentUri, T contentEntity)
        where T : class
    {
        if (!this.CanHandle(contentUri))
        {
            throw new NotSupportedException($"cannot handle [{contentUri}]");
        }

        string? directoryName = Path.GetDirectoryName(contentUri.LocalPath);
        if (directoryName is not null)
            Directory.CreateDirectory(directoryName);

        using (FileStream fs = File.OpenWrite(contentUri.LocalPath))
        {
            await JsonSerializer.SerializeAsync<T>(fs, contentEntity);
        }
    }

    public Task DeleteContent(System.Uri contentUri)
    {
        if (!this.CanHandle(contentUri))
        {
            throw new NotSupportedException($"cannot handle [{contentUri}]");
        }
        return new Task(() => File.Delete(contentUri.LocalPath));
    }
}
