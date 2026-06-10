// -----------------------------------------------------------------
// Underwire 2026.
// -----------------------------------------------------------------
namespace Underwire.Server.Mongo;

using Microsoft.Extensions.Logging;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.Serializers;
using MongoDB.Driver;
using System;
using Underwire.Core.Extensions;
using Underwire.Server.Bson;
using Underwire.Server.Database;

public class MongoGenericDAL : IGenericDAL
{
    private readonly ILogger<MongoGenericDAL> logger;
    private readonly IMongoDatabase mongoDatabase;
    private readonly string DatabaseName;

    public MongoGenericDAL(
        ILogger<MongoGenericDAL> logger,
        MongoClient mongoClient)
    {
        this.logger = logger;
        this.DatabaseName = "database";

        BsonSerializer.RegisterSerializer(new GuidSerializer(GuidRepresentation.Standard));
        this.mongoDatabase = mongoClient.GetDatabase(this.DatabaseName);
    }

    public string GetEntityId<T>(T entity)
        where T : class
    {
        return entity.GetMongoEntityId();
    }

    public async Task<bool> CreateEntity<T>(T entity)
        where T : class
    {
        this.logger.LogDebug($"Creating [{entity.ToJsonLine()}]");

        IMongoCollection<T> collection = this.mongoDatabase.GetCollection<T>();
        await collection.InsertOneAsync(entity);

        return true;
    }

    public async Task<T?> RetrieveEntity<T>(string entityId)
        where T : class
    {
        IMongoCollection<BsonDocument> collection = this.mongoDatabase.GetRawCollection<T>();
        BsonDocument? result = await collection.Find(Builders<BsonDocument>.Filter.Eq("_id", entityId)).SingleOrDefaultAsync();

        if (result == null)
        {
            this.logger.LogDebug($"Retrieved [{entityId}]=>[null]");
            return null;
        }

        T entity = BsonSerializer.Deserialize<T>(result);
        this.logger.LogDebug($"Retrieved [{entityId}]=>[{entity.ToJsonLine()}]");
        return entity;
    }

    public async Task<T?> RetrieveFirstEntity<T>(string index)
    where T : class
    {
        IMongoCollection<BsonDocument> collection = this.mongoDatabase.GetRawCollection<T>();
        BsonDocument? result = await collection.Find(Builders<BsonDocument>.Filter.Eq("_index", index)).FirstOrDefaultAsync();

        if (result == null)
        {
            return null;
        }

        T entity = BsonSerializer.Deserialize<T>(result);
        return entity;
    }

    public async Task<bool> UpdateEntity<T>(T entity)
        where T : class
    {
        this.logger.LogDebug($"Updating [{entity.ToJsonLine()}]");

        int originalVersion = entity.GetMongoEntityConcurrencyVersionValue();
        entity.SetMongoEntityConcurrencyVersionValue(originalVersion + 1);

        FilterDefinition<T> filter = Builders<T>.Filter.And(
            Builders<T>.Filter.Eq("_id", entity.GetMongoEntityId()),
            Builders<T>.Filter.Eq(MongoEntityExtensions.GetMongoEntityConcurrencyVersionPath<T>(), originalVersion));

        IMongoCollection<T> collection = this.mongoDatabase.GetCollection<T>();
        ReplaceOneResult response = await collection.ReplaceOneAsync(filter, entity, new ReplaceOptions { IsUpsert = false });

        return response.ModifiedCount == 1;
    }

    public async Task<bool> UpdatePartialEntity<T>(T entity, List<string> properties)
        where T : class
    {
        FilterDefinition<T> filter = Builders<T>.Filter.Eq("_id", entity.GetMongoEntityId());

        BsonDocument bsonEntity = entity.ToBsonDocument();
        UpdateDefinition<T> update = Builders<T>.Update.Combine(
            properties.Select(
                bsonElementPath =>
                {
                    BsonElement bsonElement = bsonEntity.SelectElement(bsonElementPath);
                    if (bsonElement == default(BsonElement))
                        return Builders<T>.Update.Unset(bsonElementPath);
                    return Builders<T>.Update.Set(bsonElementPath, bsonElement.Ensure().Value.AsBsonDocument);
                })
            );

        IMongoCollection<T> collection = this.mongoDatabase.GetCollection<T>();
        UpdateResult response = await collection.UpdateOneAsync(filter, update, new UpdateOptions { IsUpsert = false });

        return response.ModifiedCount == 1;
    }

    public Task<T?> UpdateEntity<T>(string entityId, Func<T?, T?> updateFunction)
        where T : class
    {
        throw new NotImplementedException();
    }

    public async Task<T?> UpsertEntity<T>(string entityId, Func<T?, T?> upsertFunction)
        where T : class
    {
        ArgumentNullException.ThrowIfNull(upsertFunction);

        T? entity = await this.RetrieveEntity<T>(entityId);
        T? updatedEntity = upsertFunction(entity);
        if (updatedEntity == null)
        {
            return null;
        }

        bool upsertResult = entity is null
            ? await this.CreateEntity<T>(updatedEntity)
            : await this.UpdateEntity<T>(updatedEntity);
        return upsertResult ? updatedEntity : null;
    }

    public Task<bool> DeleteEntity<T>(T entity)
    where T : class
    {
        return this.DeleteEntity<T>(entity.GetMongoEntityId());
    }

    public async Task<bool> DeleteEntity<T>(string entityId)
        where T : class
    {
        IMongoCollection<T> collection = this.mongoDatabase.GetCollection<T>();
        DeleteResult result = await collection.DeleteOneAsync(Builders<T>.Filter.Eq("_id", entityId));

        return result.DeletedCount == 1;
    }

    public async Task<bool> SaveEntity<T>(T? originalEntity, T? modifiedEntity, List<string>? partialUpdateHints = null)
        where T : class
    {
        // creation
        if (originalEntity == null && modifiedEntity != null)
        {
            return await this.CreateEntity(modifiedEntity);
        }

        // deletion
        else if (originalEntity != null && modifiedEntity == null)
        {
            return await this.DeleteEntity(originalEntity);
        }

        // update
        else if (originalEntity != null && modifiedEntity != null)
        {
            BsonDocument originalBson = originalEntity.ToBsonDocument();
            BsonDocument modifiedBson = modifiedEntity.ToBsonDocument();
            if (originalBson.Equals(modifiedBson))
            {
                this.logger.LogDebug($"Update is void: Entity {modifiedEntity.GetMongoEntityId()} was not modified");
                return true;
            }

            if (partialUpdateHints != null && partialUpdateHints.Count > 0)
            {
                List<string> propertiesHintedAndModified = partialUpdateHints
                    .Where(p =>
                    {
                        BsonElement originalElement = originalBson.SelectElement(p);
                        BsonElement modifiedElement = modifiedBson.SelectElement(p);
                        return originalElement.Equals(modifiedElement) == false;
                    })
                    .ToList();
                // ensure entities without hinted parts are equal
                BsonDocument untouchedOriginalBson = originalEntity.ToBsonDocument().RemoveElements(propertiesHintedAndModified);
                BsonDocument untouchedModifiedBson = modifiedEntity.ToBsonDocument().RemoveElements(propertiesHintedAndModified);
                bool consistentPartialUpdate = untouchedOriginalBson.Equals(untouchedModifiedBson);
                if (consistentPartialUpdate)
                {
                    this.logger.LogDebug($"Partial update: Entity {modifiedEntity.GetMongoEntityId()} on {propertiesHintedAndModified.StringJoin()}");
                    return await this.UpdatePartialEntity<T>(modifiedEntity, propertiesHintedAndModified);
                }

                this.logger.LogWarning($"Partial Update wrongly hinted: Entity {modifiedEntity.GetMongoEntityId()} full update");
            }

            return await this.UpdateEntity(modifiedEntity);
        }

        // Both are null, nothing to do
        return true;
    }

    public async Task SetEntity<T>(T entity)
        where T : class
    {
        IMongoCollection<T> collection = this.mongoDatabase.GetCollection<T>();
        FilterDefinition<T> filter = Builders<T>.Filter.Eq("_id", entity.GetMongoEntityId());
        await collection.ReplaceOneAsync(filter, entity, new ReplaceOptions { IsUpsert = true });
    }

    public Task<List<T>> EnumeratePartition<T>(string partitionKey)
        where T : class
    {
        FilterDefinition<BsonDocument> filter = Builders<BsonDocument>.Filter.Eq(MongoEntityExtensions.GetMongoEntityMainIndexKeyPath<T>(), partitionKey);
        return this.Enumerate<T>(filter);
    }

    public Task<List<T>> EnumerateBySecondaryKey<T>(string secondaryKey)
    where T : class
    {
        throw new NotImplementedException();
    }

    public Task<List<T>> EnumerateAll<T>()
        where T : class
    {
        throw new NotImplementedException();
    }

    public async Task<List<T>> Enumerate<T>(FilterDefinition<BsonDocument> filter)
    where T : class
    {
        IMongoCollection<BsonDocument> collection = this.mongoDatabase.GetRawCollection<T>();
        List<BsonDocument> result = await collection.Find(filter).ToListAsync();

        T[] migratedResult = await Task.WhenAll(
            result.Select(async x =>
            {
                T entity = BsonSerializer.Deserialize<T>(x);
                return entity;
            }));
        return migratedResult.ToList();
    }

    public async Task SetupAsync<T>() where T : class
    {
        //if (this.localDevConfig.AllowDDL)
        //{
        //    try
        //    {
        //        string? partitionKeyPath = MongoEntityExtensions.GetMongoEntityMainIndexKeyPath<T>();
        //        if (!string.IsNullOrEmpty(partitionKeyPath))
        //        {
        //            IMongoCollection<T> mongoCollection = this.mongoDatabase.GetCollection<T>();
        //            string indexName = await mongoCollection.Indexes.CreateOneAsync(
        //                new CreateIndexModel<T>(Builders<T>.IndexKeys.Ascending(partitionKeyPath)));
        //        }

        //        this.logger.LogDebug($"Setup for Collection<{typeof(T).Name}>: done");
        //    }
        //    catch (Exception ex)
        //    {
        //        this.logger.LogError($"Setup for Collection<{typeof(T).Name}>: failure {ex}");
        //    }
        //}
    }
}
