// -----------------------------------------------------------------
// Underwire 2026.
// -----------------------------------------------------------------
namespace Underwire.Server.Dynamo;

using Amazon.DynamoDBv2.DataModel;
using Amazon.DynamoDBv2.DocumentModel;
using System.Globalization;
using Underwire.Core.Extensions;

public class DynamoDateTimePropertyConverter : IPropertyConverter
{
    public DynamoDBEntry ToEntry(object value)
    {
        DateTime dateTime = (DateTime)value;

        DynamoDBEntry entry = new Primitive
        {
            Value = dateTime.ToIso8601(),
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

        return DateTime.Parse(value, null, DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal);
    }
}

