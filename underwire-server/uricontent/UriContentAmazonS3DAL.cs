// -----------------------------------------------------------------
// Underwire 2026.
// -----------------------------------------------------------------
namespace Underwire.Server.UriContent;

using Amazon.S3;
using Amazon.S3.Model;
using Amazon.S3.Util;
using Microsoft.Extensions.Logging;
using System.Text.Json;

public sealed class UriContentAmazonS3DAL : IUriContentImplDAL
{
    public static readonly string[] SUPPORTED_SCHEMES = new[] { "s3" };

    private readonly ILogger<UriContentAmazonS3DAL> logger;
    private readonly IAmazonS3 amazonS3;

    public UriContentAmazonS3DAL(ILogger<UriContentAmazonS3DAL> logger,
                                IAmazonS3 amazonS3)
    {
        this.logger = logger;
        this.amazonS3 = amazonS3;
    }

    public bool CanHandle(Uri contentUri)
    {
        return SUPPORTED_SCHEMES.Contains(contentUri.Scheme);
    }

    public async Task<Stream?> RetrieveContent(System.Uri contentUri)
    {
        AmazonS3Uri s3Uri = this.GetAmazonS3Uri(contentUri);
        this.logger.LogDebug($"Retrieving S3 object s3://{s3Uri.Bucket}/{s3Uri.Key}");

        try
        {
            GetObjectResponse response = await this.amazonS3.GetObjectAsync(
                new GetObjectRequest
                {
                    BucketName = s3Uri.Bucket,
                    Key = s3Uri.Key
                });

            return response.ResponseStream;
        }
        catch (AmazonS3Exception e) when (e.ErrorCode == "NoSuchKey")
        {
            return null;
        }
        catch (AmazonS3Exception)
        {
            throw;
        }
    }

    public async Task<T?> RetrieveContent<T>(System.Uri contentUri)
        where T : class
    {
        using (Stream? stream = await this.RetrieveContent(contentUri))
        {
            if (stream is null)
                return null;
            return await JsonSerializer.DeserializeAsync<T>(stream);
        }
    }

    public async Task<List<Uri>> ListContent(System.Uri contentDirUri)
    {
        AmazonS3Uri s3Uri = this.GetAmazonS3Uri(contentDirUri);
        this.logger.LogDebug($"Listing S3 objects in s3://{s3Uri.Bucket}/{s3Uri.Key}");

        try
        {
            ListObjectsV2Response result = await this.amazonS3.ListObjectsV2Async(new ListObjectsV2Request
            {
                BucketName = s3Uri.Bucket,
                Prefix = s3Uri.Key
            });

            // Beware result.S3Objects is null if there is no key.
            return result?.S3Objects?.Select(s3Object => new Uri($"s3://{s3Object.BucketName}/{s3Object.Key}")).ToList()
                ?? new List<Uri>();
        }
        catch (AmazonS3Exception)
        {
            throw;
        }
    }

    public async Task StoreContent(System.Uri contentUri, Stream contentStream)
    {
        AmazonS3Uri s3Uri = this.GetAmazonS3Uri(contentUri);
        this.logger.LogDebug($"Writing S3 object s3://{s3Uri.Bucket}/{s3Uri.Key}");

        PutObjectResponse response = await this.amazonS3.PutObjectAsync(
            new PutObjectRequest
            {
                BucketName = s3Uri.Bucket,
                Key = s3Uri.Key,
                InputStream = contentStream,
                ContentType = "application/json",
            });
    }

    public async Task StoreContent<T>(Uri contentUri, T contentEntity)
        where T : class
    {
        AmazonS3Uri s3Uri = this.GetAmazonS3Uri(contentUri);
        this.logger.LogDebug($"Writing S3 object s3://{s3Uri.Bucket}/{s3Uri.Key}");

        using (Stream contentStream = new MemoryStream())
        {
            await JsonSerializer.SerializeAsync(contentStream, contentEntity);
            contentStream.Position = 0;

            PutObjectResponse response = await this.amazonS3.PutObjectAsync(
                new PutObjectRequest
                {
                    BucketName = s3Uri.Bucket,
                    Key = s3Uri.Key,
                    InputStream = contentStream,
                    ContentType = "application/json",
                });
        }
    }

    public Task DeleteContent(System.Uri contentUri)
    {
        AmazonS3Uri s3Uri = this.GetAmazonS3Uri(contentUri);
        this.logger.LogDebug($"Deleting S3 object s3://{s3Uri.Bucket}/{s3Uri.Key}");

        var deleteRequest = new DeleteObjectRequest
        {
            BucketName = s3Uri.Bucket,
            Key = s3Uri.Key,
        };

        return this.amazonS3.DeleteObjectAsync(deleteRequest);
    }

    private AmazonS3Uri GetAmazonS3Uri(System.Uri contentUri)
    {
        if (!this.CanHandle(contentUri))
        {
            throw new NotSupportedException($"cannot handle [{contentUri}]");
        }

        return new AmazonS3Uri(contentUri);
    }
}
