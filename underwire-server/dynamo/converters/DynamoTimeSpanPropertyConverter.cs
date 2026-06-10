// -----------------------------------------------------------------
// Underwire 2026.
// -----------------------------------------------------------------
namespace Underwire.Server.Dynamo;

using Amazon.DynamoDBv2.DataModel;
using Amazon.DynamoDBv2.DocumentModel;
using System;
using Underwire.Core.Extensions;

public class DynamoTimeSpanPropertyConverter : IPropertyConverter
{
    public DynamoDBEntry ToEntry(object value)
    {
        TimeSpan tsValue = (TimeSpan)value;

        DynamoDBEntry entry = new Primitive
        {
            Value = tsValue.ToHumanReadable(),
            Type = DynamoDBEntryType.String,
        };
        return entry;
    }

    public object FromEntry(DynamoDBEntry entry)
    {
        Primitive? primitive = entry as Primitive;
        if (primitive == null || !(primitive.Value is String))
            throw new ArgumentOutOfRangeException(nameof(entry), primitive, "String type expected");

        string? strValue = primitive?.Value as string;
        if (string.IsNullOrEmpty(strValue))
            throw new ArgumentOutOfRangeException(nameof(entry), primitive, "Non null value expected");

        return TimeSpanExtensions.TryParseHumanReadable(strValue).Ensure();
    }
}

