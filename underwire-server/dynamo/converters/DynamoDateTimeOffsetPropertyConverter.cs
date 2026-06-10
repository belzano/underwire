// -----------------------------------------------------------------
// Underwire 2026.
// -----------------------------------------------------------------
namespace Underwire.Server.Dynamo;

using Amazon.DynamoDBv2.DataModel;
using Amazon.DynamoDBv2.DocumentModel;

public class DynamoDateTimeOffsetPropertyConverter : IPropertyConverter
{
    public DynamoDBEntry ToEntry(object value)
    {
        DateTimeOffset dateTimeOffset = (DateTimeOffset)value;

        DynamoDBEntry entry = new Primitive
        {
            Value = dateTimeOffset.ToString(),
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

        return DateTimeOffset.Parse(value);
    }
}

