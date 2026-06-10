// -----------------------------------------------------------------
// Underwire 2026.
// -----------------------------------------------------------------
namespace Underwire.Core.Json;

using System.Text.Json;
using System.Text.Json.Serialization;

public class JsonDateTimeUnixEpochConverter : JsonConverter<DateTime>
{
    public override DateTime Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        DateTimeOffset dto = DateTimeOffset.FromUnixTimeMilliseconds(reader.GetInt64());
        return dto.UtcDateTime;
    }

    public override void Write(Utf8JsonWriter writer, DateTime value, JsonSerializerOptions options)
    {
        long unixTime = (new DateTimeOffset(value)).ToUnixTimeMilliseconds();
        writer.WriteNumberValue(unixTime);
    }
}

public class JsonDateTimeUnixEpochSecondsConverter : JsonConverter<DateTime>
{
    public override DateTime Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        DateTimeOffset dto = DateTimeOffset.FromUnixTimeSeconds(reader.GetInt64());
        return dto.UtcDateTime;
    }

    public override void Write(Utf8JsonWriter writer, DateTime value, JsonSerializerOptions options)
    {
        long unixTime = (new DateTimeOffset(value)).ToUnixTimeSeconds();
        writer.WriteNumberValue(unixTime);
    }
}
