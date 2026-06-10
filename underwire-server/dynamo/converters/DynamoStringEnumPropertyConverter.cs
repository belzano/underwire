// -----------------------------------------------------------------
// Underwire 2026.
// -----------------------------------------------------------------
namespace Underwire.Server.Dynamo;

using Amazon.DynamoDBv2.DataModel;
using Amazon.DynamoDBv2.DocumentModel;
using System;

public class DynamoStringEnumPropertyConverter<TEnum> : IPropertyConverter
    where TEnum : struct, Enum
{
    public DynamoDBEntry ToEntry(object value)
    {
        TEnum enumValue = (TEnum)value;

        DynamoDBEntry entry = new Primitive
        {
            Value = Enum.GetName<TEnum>(enumValue),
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

        return Enum.Parse<TEnum>(strValue);
    }
}

