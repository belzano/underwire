// -----------------------------------------------------------------
// Underwire 2026.
// -----------------------------------------------------------------
namespace Underwire.Server.Mongo;

using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Driver;
using System.Reflection;
using Underwire.Core.Extensions;

public static class MongoEntityExtensions
{
    public static string GetMongoEntityId<T>(this T entity)
        where T : class
    {
        PropertyInfo mongoEntityIdProperty = typeof(T).GetProperties().Single(p => p.GetCustomAttribute<BsonIdAttribute>() != null);
        if (mongoEntityIdProperty.PropertyType != typeof(string))
        {
            throw new Exception();
        }

        return (mongoEntityIdProperty.GetValue(entity) as string).Ensure();
    }

    //public static PartitionKey? GetMongoEntityMainIndexValue<T>(this T entity)
    //    where T : class
    //{
    //    PropertyInfo? mongoEntityIndexProperty = typeof(T).GetProperties().FirstOrDefault(p => p.GetCustomAttribute<MongoEntityIndexAttribute>() != null);
    //    if (mongoEntityIndexProperty == null)
    //    {
    //        return null;
    //    }

    //    if (mongoEntityIndexProperty.PropertyType != typeof(string))
    //    {
    //        throw new Exception();
    //    }

    //    string? partitionKeyValue = (string?)mongoEntityIndexProperty.GetValue(entity);
    //    ArgumentNullException.ThrowIfNull(partitionKeyValue, $"IndexValue is null {typeof(T).Name}");

    //    return new PartitionKey(partitionKeyValue);
    //}

    public static string? GetMongoEntityMainIndexKeyPath<T>()
        where T : class
    {
        PropertyInfo? mongoEntityIndexProperty = typeof(T).GetProperties().FirstOrDefault(p => p.GetCustomAttribute<MongoEntityIndexAttribute>() != null);
        if (mongoEntityIndexProperty == null)
        {
            return null;
        }

        BsonElementAttribute? bsonPropertyNameAttribute = mongoEntityIndexProperty.GetCustomAttribute<BsonElementAttribute>();
        return bsonPropertyNameAttribute?.ElementName ?? mongoEntityIndexProperty.Name;
    }

    public static int GetMongoEntityConcurrencyVersionValue<T>(this T entity)
        where T : class
    {
        PropertyInfo mongoEntityConcurrencyProperty = typeof(T).GetProperties().Single(p => p.GetCustomAttribute<MongoEntityConcurrencyVersionAttribute>() != null);
        if (mongoEntityConcurrencyProperty.PropertyType != typeof(int))
        {
            throw new Exception();
        }

        return (mongoEntityConcurrencyProperty.GetValue(entity) as int?).Ensure();
    }

    public static void SetMongoEntityConcurrencyVersionValue<T>(this T entity, int concurrencyVersion)
        where T : class
    {
        PropertyInfo mongoEntityConcurrencyProperty = typeof(T).GetProperties().Single(p => p.GetCustomAttribute<MongoEntityConcurrencyVersionAttribute>() != null);
        if (mongoEntityConcurrencyProperty.PropertyType != typeof(int))
        {
            throw new Exception();
        }

        mongoEntityConcurrencyProperty.SetValue(entity, concurrencyVersion);
    }

    public static string GetMongoEntityConcurrencyVersionPath<T>()
    where T : class
    {
        PropertyInfo mongoEntityConcurrencyProperty = typeof(T).GetProperties().Single(p => p.GetCustomAttribute<MongoEntityConcurrencyVersionAttribute>() != null);
        if (mongoEntityConcurrencyProperty.PropertyType != typeof(int))
        {
            throw new Exception();
        }

        return mongoEntityConcurrencyProperty.GetCustomAttributes<BsonElementAttribute>().SingleOrDefault()?.ElementName ?? "dataVersion";
    }

    public static IMongoCollection<T> GetCollection<T>(this IMongoDatabase mongoDatabase)
        where T : class
    {
        return mongoDatabase.GetCollection<T>(GetCollectionName<T>());
    }

    public static IMongoCollection<BsonDocument> GetRawCollection<T>(this IMongoDatabase mongoDatabase)
    where T : class
    {
        return mongoDatabase.GetCollection<BsonDocument>(GetCollectionName<T>());
    }

    public static string GetCollectionName<T>()
        where T : class
    {
        MongoEntityAttribute? mongoEntityAttr = typeof(T).GetCustomAttribute<MongoEntityAttribute>();
        return mongoEntityAttr?.CollectionName ?? typeof(T).Name;
    }
}
