// -----------------------------------------------------------------
// Underwire 2026.
// -----------------------------------------------------------------
namespace Underwire.Server.Dynamo;

using Amazon.DynamoDBv2.DataModel;
using Amazon.DynamoDBv2.DocumentModel;
using System.Text.Json.Nodes;
using Underwire.Core.Extensions;

public class DynamoStringJsonNodeDictionaryPropertyConverter : IPropertyConverter
{
    public DynamoDBEntry ToEntry(object? value)
    {
        Dictionary<string, JsonNode>? dict = value as Dictionary<string, JsonNode>;

        if (dict is null)
        {
            return new DynamoDBNull();
        }

        Document document = new Document();
        foreach (var item in dict)
        {
            document.Add(
                item.Key.ToString(),
                ToEntryValue(item.Value));
        }

        return document;
    }

    public object? FromEntry(DynamoDBEntry entry)
    {
        if (entry is DynamoDBNull)
            return null;

        Document? document = entry as Document;
        if (document == null)
            throw new ArgumentOutOfRangeException(nameof(entry), document, "Document type expected");

        Dictionary<string, JsonNode> dict = new Dictionary<string, JsonNode>();
        foreach (var item in document)
        {
            string itemKey = item.Key;
            JsonNode? value = FromEntryValue(item.Value);
            dict.Add(itemKey, value.Ensure());
        }

        return dict;
    }

    private static DynamoDBEntry ToEntryValue(JsonNode itemValue)
    {
        DynamoDBEntry valueAsEntry = new Primitive
        {
            Value = itemValue.ToJsonString(),
            Type = DynamoDBEntryType.String,
        };
        return valueAsEntry;
    }

    private static JsonNode? FromEntryValue(DynamoDBEntry entry)
    {
        Primitive? entryPrimitive = entry as Primitive;
        if (entryPrimitive == null || !(entryPrimitive.Value is String))
            throw new ArgumentOutOfRangeException(nameof(entry), entryPrimitive, "String type expected");

        string? valueStr = entryPrimitive.Value as string;
        if (string.IsNullOrEmpty(valueStr))
            throw new ArgumentOutOfRangeException(nameof(entry), valueStr, "Non null value expected");

        return JsonNode.Parse(valueStr);
    }

}

