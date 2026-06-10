// -----------------------------------------------------------------
// Underwire 2026.
// -----------------------------------------------------------------


// -----------------------------------------------------------------
using Amazon.S3;
using Amazon.S3.Model;
using Amazon.S3.Util;
using Microsoft.Extensions.Logging;
using System.Buffers;
using System.Text.Json;
using Underwire.Core.Extensions;
using Underwire.Server.Telemetry.Configuration;

namespace Underwire.Server.Telemetry.DAL;

public class TelemetryEventS3DAL : ITelemetryEventDAL
{
    private readonly ILogger<TelemetryEventS3DAL> logger;

    private readonly IAmazonS3 amazonS3;

    private readonly TelemetryConfig telemetryConfig;

    public TelemetryEventS3DAL(
        ILogger<TelemetryEventS3DAL> logger,
        IAmazonS3 amazonS3,
        TelemetryConfig telemetryConfig)
    {
        this.logger = logger;
        this.amazonS3 = amazonS3;
        this.telemetryConfig = telemetryConfig;
    }

    public async Task SaveTelemetryEvents(List<TelemetryEvent> telemetryEvents)
    {
        var contentUri = this.telemetryConfig?.EventsStorageUri;
        if (string.IsNullOrEmpty(contentUri))
        {
            this.logger.LogError($"No S3 URI defined, {telemetryEvents.Count} telemetry events lost");
            return;
        }
        AmazonS3Uri s3Uri = new AmazonS3Uri(contentUri);

        var tasks = telemetryEvents
            .GroupBy(e => e.EventName)
            .Select(g =>
            {
                string eventName = g.Key;
                IEnumerable<TelemetryEvent> eventsToWrite = g;
                return this.WriteToS3(s3Uri, eventName, eventsToWrite);
            });

        var tasksBatches = tasks.Batch(20);
        foreach (var batch in tasksBatches)
        {
            await Task.WhenAll(batch);
        }
    }

    public Task WriteToS3(AmazonS3Uri s3Uri, string eventName, IEnumerable<TelemetryEvent> eventsToWrite)
    {
        MemoryStream stream = new MemoryStream();
        SerializeToNDJson(eventsToWrite, stream);
        stream.Position = 0;

        DateTime utcnow = DateTime.UtcNow;

        string key = $"{s3Uri.Key}/" +
            $"name={eventName}/" +
            $"year={utcnow.Year}/" +
            $"month={utcnow.Month:00}/" +
            $"day={utcnow.Day:00}/" +
            $"hour={utcnow.Hour:00}/" +
            $"{Guid.NewGuid().ToString("N")}.json";

        return this.amazonS3.PutObjectAsync(new PutObjectRequest
        {
            BucketName = s3Uri.Bucket,
            Key = key,
            InputStream = stream,
            AutoCloseStream = true,
            ContentType = "application/json"
        });
    }

    // https://web.archive.org/web/20180513150745/http://specs.okfnlabs.org/ndjson/
    // Each JSON text MUST conform to the [RFC7159] standard and MUST be written to the stream followed by the newline character \n (0x0A). 
    // The newline charater MAY be preceeded by a carriage return \r (0x0D). The JSON texts MUST NOT contain newlines or carriage returns.
    private static void SerializeToNDJson(IEnumerable<TelemetryEvent> items, Stream stream)
    {
        const byte newlineCharAsByte = 0x0A;

        var options = new JsonWriterOptions
        {
            Indented = false,
        };

        foreach (TelemetryEvent item in items)
        {
            ArrayBufferWriter<byte> bufferWriter = new ArrayBufferWriter<byte>();
            using (Utf8JsonWriter jsonWriter = new Utf8JsonWriter(bufferWriter, options))
            {
                JsonSerializer.Serialize(jsonWriter, item, item.GetType());
                ReadOnlySpan<byte> byteSpan = bufferWriter.WrittenSpan;
                stream.Write(byteSpan);
            }
            stream.WriteByte(newlineCharAsByte);
        }
    }
}

