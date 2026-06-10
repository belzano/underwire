// -----------------------------------------------------------------
// Underwire 2026.
// -----------------------------------------------------------------


// -----------------------------------------------------------------

namespace Underwire.Server.UriContent;

using System.Text.Json;

internal sealed class UriContentRelativeFileDAL : IUriContentImplDAL
{
    public static readonly string[] SUPPORTED_SCHEMES = new[] { "relativefile" };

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

        string filePath = $".{contentUri.PathAndQuery}";
        Stream? stream = null;
        try
        {
            stream = File.OpenRead(filePath);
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

        string filePath = $".{contentUri.PathAndQuery}";
        try
        {
            using (FileStream fs = File.OpenRead(filePath))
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
        if (!this.CanHandle(contentDirUri))
        {
            throw new NotSupportedException($"cannot handle [{contentDirUri}]");
        }

        await Task.CompletedTask;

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

    public Task StoreContent(Uri contentUri, Stream contentStream)
    {
        if (!this.CanHandle(contentUri))
        {
            throw new NotSupportedException($"cannot handle [{contentUri}]");
        }

        string? directoryName = Path.GetDirectoryName(contentUri.LocalPath);
        if (directoryName is not null)
            Directory.CreateDirectory(directoryName);

        string filePath = $".{contentUri.PathAndQuery}";
        using (FileStream fs = File.OpenWrite(filePath))
        {
            return contentStream.CopyToAsync(fs);
        }
    }

    public Task StoreContent<T>(Uri contentUri, T contentEntity)
        where T : class
    {
        if (!this.CanHandle(contentUri))
        {
            throw new NotSupportedException($"cannot handle [{contentUri}]");
        }

        string? directoryName = Path.GetDirectoryName(contentUri.LocalPath);
        if (directoryName is not null)
            Directory.CreateDirectory(directoryName);

        string filePath = $".{contentUri.PathAndQuery}";
        using (FileStream fs = File.OpenWrite(filePath))
        {
            return JsonSerializer.SerializeAsync<T>(fs, contentEntity);
        }
    }

    public Task DeleteContent(Uri contentUri)
    {
        if (!this.CanHandle(contentUri))
        {
            throw new NotSupportedException($"cannot handle [{contentUri}]");
        }

        string filePath = $".{contentUri.PathAndQuery}";
        return new Task(() => File.Delete(filePath));
    }
}
