// -----------------------------------------------------------------
// Underwire 2026.
// -----------------------------------------------------------------
namespace Underwire.Server.Dynamo;

using Amazon.DynamoDBv2.DataModel;
using Amazon.DynamoDBv2.DocumentModel;
using System.Text.Json;
using System.Text.Json.Nodes;

public class DynamoJsonObjectPropertyConverter : IPropertyConverter
{
    public DynamoDBEntry ToEntry(object? value)
    {
        JsonObject? jsonObject = value as JsonObject;

        if (jsonObject is null)
        {
            return new DynamoDBNull();
        }

        DynamoDBEntry entry = new Primitive
        {
            Value = jsonObject.ToString(),
            Type = DynamoDBEntryType.String,
        };
        return entry;
    }

    public object? FromEntry(DynamoDBEntry entry)
    {
        if (entry is DynamoDBNull)
            return null;

        Primitive? primitive = entry as Primitive;
        if (primitive == null || !(primitive.Value is String))
            throw new ArgumentOutOfRangeException(nameof(entry), primitive, "String type expected");

        string? value = primitive?.Value as string;
        if (string.IsNullOrEmpty(value))
            throw new ArgumentOutOfRangeException(nameof(entry), primitive, "Non null value expected");

        return JsonSerializer.Deserialize<JsonObject>(value);
    }
}

