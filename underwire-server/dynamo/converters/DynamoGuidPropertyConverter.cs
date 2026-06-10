// -----------------------------------------------------------------
// Underwire 2026.
// -----------------------------------------------------------------
namespace Underwire.Server.Dynamo;

using Amazon.DynamoDBv2.DataModel;
using Amazon.DynamoDBv2.DocumentModel;

public class DynamoGuidPropertyConverter : IPropertyConverter
{
    public DynamoDBEntry ToEntry(object value)
    {
        Guid guid = (Guid)value;

        DynamoDBEntry entry = new Primitive
        {
            Value = guid.ToString(),
            Type = DynamoDBEntryType.String,
        };
        return entry;
    }

    public object FromEntry(DynamoDBEntry entry)
    {
        Primitive? primitive = entry as Primitive;
        if (primitive == null || !(primitive.Value is String))
            throw new ArgumentOutOfRangeException(nameof(entry), primitive, "String type expected");

        string? value = primitive?.Value as string;
        if (string.IsNullOrEmpty(value))
            throw new ArgumentOutOfRangeException(nameof(entry), primitive, "Non null value expected");

        return Guid.Parse(value);
    }
}

