// -----------------------------------------------------------------
// Underwire 2026.
// -----------------------------------------------------------------
namespace Underwire.Server.Dynamo;

using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.DataModel;
using Amazon.DynamoDBv2.Model;
using System.ComponentModel;
using System.Reflection;
using Underwire.Core.Extensions;

public static class DynamoEntityExtensions
{
    public static string GetDynamoEntityTableName<T>()
        where T : class
    {
        DynamoDBTableAttribute? tableEntityAttr = typeof(T).GetCustomAttribute<DynamoDBTableAttribute>();
        return tableEntityAttr?.TableName ?? typeof(T).Name;
    }

    public static PropertyInfo? GetDynamoHashKeyProperty(this Type type)
    {
        IEnumerable<PropertyInfo> primaryKeyPropsList = type.GetProperties()
            // We need an exact match, only one HashKey per object ... Except that GSI attribute extends DynamoDBHashKeyAttribute
            .Where(p => p.GetCustomAttribute<DynamoDBHashKeyAttribute>()?.GetType() == typeof(DynamoDBHashKeyAttribute));
        return primaryKeyPropsList.SingleOrDefault();
    }

    public static PropertyInfo? GetDynamoRangeKeyProperty(this Type type)
    {
        IEnumerable<PropertyInfo> rangeKeyPropsList = type.GetProperties()
            .Where(p => p.GetCustomAttribute<DynamoDBRangeKeyAttribute>() != null);
        return rangeKeyPropsList.SingleOrDefault();
    }

    public static PropertyInfo? GetDynamoHashKeyProperty<T>() => typeof(T).GetDynamoHashKeyProperty();

    public static PropertyInfo? GetDynamoRangeKeyProperty<T>() => typeof(T).GetDynamoRangeKeyProperty();

    public static string? GetHashKeyAttributeName<T>()
    where T : class
    {
        var hashKeyProp = GetDynamoHashKeyProperty<T>();
        DynamoDBHashKeyAttribute? haskKeyAttribute = hashKeyProp?.GetCustomAttribute<DynamoDBHashKeyAttribute>();
        return haskKeyAttribute?.AttributeName ?? hashKeyProp?.Name;
    }

    public static string? GetRangeKeyAttributeName<T>()
    where T : class
    {
        var rangeKeyProp = GetDynamoRangeKeyProperty<T>();
        DynamoDBRangeKeyAttribute? rangeKeyAttribute = rangeKeyProp?.GetCustomAttribute<DynamoDBRangeKeyAttribute>();
        return rangeKeyAttribute?.AttributeName ?? rangeKeyProp?.Name;
    }

    public static string GetHashKeyValue<T>(this T entity)
        where T : class
    {
        PropertyInfo? primaryKeyProps = GetDynamoHashKeyProperty<T>();
        if (primaryKeyProps == null)
        {
            return string.Empty;
        }

        object haskKeyValue = primaryKeyProps.GetValue(entity).Ensure();
        return (string)(haskKeyValue.ToString().Ensure());
    }

    public static string GetRangeKeyValue<T>(this T entity)
    where T : class
    {
        PropertyInfo? rangeKeyProps = GetDynamoRangeKeyProperty<T>();
        if (rangeKeyProps == null)
        {
            return string.Empty;
        }

        object rangeKeyValue = rangeKeyProps.GetValue(entity).Ensure();
        return (string)(rangeKeyValue.ToString().Ensure());
    }

    public static object DynamoHashKeyAsTypedObject<T>(this string hashKey)
        where T : class
    {
        PropertyInfo hashKeyProperty = GetDynamoHashKeyProperty<T>().Ensure();
        TypeConverter hkConverter = TypeDescriptor.GetConverter(hashKeyProperty.PropertyType);
        object hashKeyValue = hkConverter.ConvertFrom(hashKey).Ensure();
        return hashKeyValue;
    }

    public static object DynamoRangeKeyAsTypedObject<T>(this string rangeKey)
        where T : class
    {
        PropertyInfo rangeKeyProperty = GetDynamoRangeKeyProperty<T>().Ensure();
        TypeConverter rkConverter = TypeDescriptor.GetConverter(rangeKeyProperty.PropertyType);
        object? rangeKeyValue = rkConverter.ConvertFrom(rangeKey).Ensure();
        return rangeKeyValue;
    }

    public static string GetDynamoEntityId<T>(this T entity)
    where T : class
    {
        string? haskKeyStr = GetDynamoHashKeyProperty<T>()?.GetValue(entity)?.ToString();
        string? rangeKeyStr = GetDynamoRangeKeyProperty<T>()?.GetValue(entity)?.ToString();

        return $"{haskKeyStr ?? string.Empty}/{rangeKeyStr ?? string.Empty}";
    }

    public static (string, string?) ParseDynamoEntityId(this string entityId)
    {
        string[] tokens = entityId.Split("/");
        return (tokens[0], tokens.ElementAtOrDefault(1));
    }

    public static (object, object?) ParseDynamoEntityId<T>(this string entityId)
        where T : class
    {
        (string hashKey, string? rangeKey) = entityId.ParseDynamoEntityId();

        object hashKeyValue = hashKey.DynamoHashKeyAsTypedObject<T>();
        object? rangeKeyValue = rangeKey?.DynamoRangeKeyAsTypedObject<T>();

        return (hashKeyValue, rangeKeyValue);
    }

    public static void ExtractSchema<T>(
        ProvisionedThroughput defaultProvisionnedThroughtput,
        out List<KeySchemaElement> keySchema,
        out List<AttributeDefinition> valueSchema,
        out List<GlobalSecondaryIndex> globalSecondaryIndexes)
    {
        keySchema = new List<KeySchemaElement>();
        valueSchema = new List<AttributeDefinition>();
        globalSecondaryIndexes = new List<GlobalSecondaryIndex>();

        foreach (var hashkeyProp in typeof(T).GetPropertiesWithAttribute<DynamoDBHashKeyAttribute>())
        {
            DynamoDBHashKeyAttribute haskKeyAttribute = hashkeyProp.GetCustomAttribute<DynamoDBHashKeyAttribute>().Ensure();
            string haskKeyName = haskKeyAttribute.AttributeName ?? hashkeyProp.Name;

            valueSchema.Add(new AttributeDefinition
            {
                AttributeName = haskKeyName,
                AttributeType = ScalarAttributeType.S
            });

            DynamoDBGlobalSecondaryIndexHashKeyAttribute? secondaryIndexAttr = hashkeyProp.GetCustomAttribute<DynamoDBGlobalSecondaryIndexHashKeyAttribute>();
            if (secondaryIndexAttr != null)
            {
                globalSecondaryIndexes.Add(new GlobalSecondaryIndex
                {
                    IndexName = secondaryIndexAttr.IndexNames?.FirstOrDefault() ?? $"SGI_{hashkeyProp.Name}",
                    KeySchema = new List<KeySchemaElement>{
                            new KeySchemaElement
                            {
                                AttributeName = hashkeyProp.Name,
                                KeyType = KeyType.HASH
                            }
                        },
                    ProvisionedThroughput = defaultProvisionnedThroughtput,
                    Projection = new Projection
                    {
                        ProjectionType = ProjectionType.KEYS_ONLY,
                    },
                });

                continue;
            }

            keySchema.Add(new KeySchemaElement
            {
                AttributeName = haskKeyName,
                KeyType = KeyType.HASH
            });
        }

        foreach (var rangeKeyProp in typeof(T).GetPropertiesWithAttribute<DynamoDBRangeKeyAttribute>())
        {
            DynamoDBRangeKeyAttribute haskKeyAttribute = rangeKeyProp.GetCustomAttribute<DynamoDBRangeKeyAttribute>().Ensure();
            string rangeKeyName = haskKeyAttribute.AttributeName ?? rangeKeyProp.Name;

            valueSchema.Add(new AttributeDefinition
            {
                AttributeName = rangeKeyName,
                AttributeType = ScalarAttributeType.S
            });

            keySchema.Add(new KeySchemaElement
            {
                AttributeName = rangeKeyName,
                KeyType = KeyType.RANGE
            });
        }
    }

    public static void VerifySchema<T>(
        List<KeySchemaElement> actualKeySchema,
        List<AttributeDefinition> actualValueSchema,
        List<GlobalSecondaryIndexDescription> actualGlobalSecondaryIndexes)
           where T : class
    {
        ProvisionedThroughput defaultProvisionnedThroughtput = new ProvisionedThroughput
        {
            ReadCapacityUnits = 1,
            WriteCapacityUnits = 1,
        };

        ExtractSchema<T>(defaultProvisionnedThroughtput,
            out List<KeySchemaElement> keySchema,
            out List<AttributeDefinition> valueSchema,
            out List<GlobalSecondaryIndex> globalSecondaryIndexes);

        if (actualValueSchema.Count != valueSchema.Count)
        {
            throw new DynamoInconsistentSchemaDALException<T>($"Values: Expected: {valueSchema.Count} Actual {actualValueSchema.Count}");
        }

        if (actualKeySchema.Count != keySchema.Count)
        {
            throw new DynamoInconsistentSchemaDALException<T>($"Keys: Expected: {keySchema.Count} Actual {actualKeySchema.Count}");
        }

        if (actualGlobalSecondaryIndexes.Count != globalSecondaryIndexes.Count)
        {
            throw new DynamoInconsistentSchemaDALException<T>($"GSI: Expected: {globalSecondaryIndexes.Count} Actual {actualGlobalSecondaryIndexes.Count}");
        }
    }
}
