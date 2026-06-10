// -----------------------------------------------------------------
// Underwire 2026.
// -----------------------------------------------------------------
namespace Underwire.Server.Dynamo;

using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.DataModel;
using Amazon.DynamoDBv2.DocumentModel;
using Amazon.DynamoDBv2.Model;
using Microsoft.Extensions.Logging;
using System.Reflection;
using System.Text.Json;
using Underwire.Core.Extensions;
using Underwire.Server.Database;

//public class DynamoDbConfiguration
//{

//}

public class DynamoGenericDAL : IGenericDAL
{
    private readonly ILogger<DynamoGenericDAL> logger;
    private readonly IAmazonDynamoDB dynamoDbClient;
    private readonly IDynamoDBContext dynamoDbContext;

    public DynamoGenericDAL(
        //[ServiceKey] string serviceKey,
        ILogger<DynamoGenericDAL> logger,
        IAmazonDynamoDB dynamoDbClient,
        IDynamoDBContext dynamoDBContext)
    {
        this.logger = logger;
        this.dynamoDbClient = dynamoDbClient;
        this.dynamoDbContext = dynamoDBContext;

        // IAmazonDynamoDB.options.connexionS

        //var config = new AmazonDynamoDBConfig()
        //{
        //    // For cloud environments, set your specific AWS region
        //    RegionEndpoint = RegionEndpoint.USEast1,

        //    // OR, for local DynamoDB or VPC endpoints, set a custom service URL (the connection string equivalent)
        //    ServiceURL = "http://localhost:8000"
        //};

        //// Reinitialize the IAmazonDynamoDB client with the new configuration
        //IAmazonDynamoDB client = new AmazonDynamoDBClient(config);
    }

    public string GetEntityId<T>(T entity)
        where T : class
    {
        return entity.GetDynamoEntityId();
    }

    public async Task<bool> CreateEntity<T>(T entity)
        where T : class
    {
        try
        {
            await this.dynamoDbContext.SaveAsync(entity, new SaveConfig { });
        }
        catch (ConditionalCheckFailedException)
        {
            throw new ConcurrentWriteException();
        }
        catch (TransactionConflictException)
        {
            throw new ConcurrentWriteException();
        }

        return true;
    }

    public async Task<T?> RetrieveEntity<T>(string entityId)
        where T : class
    {
        this.logger.LogDebug($"Read: Entity {typeof(T).Name} {entityId} ");

        (string partitionKey, string? rangeKey) = entityId.ParseDynamoEntityId();

        try
        {
            string tableName = DynamoEntityExtensions.GetDynamoEntityTableName<T>().Ensure();
            string haskKeyName = DynamoEntityExtensions.GetHashKeyAttributeName<T>().Ensure();
            string? rangeKeyName = DynamoEntityExtensions.GetRangeKeyAttributeName<T>();
            var entityKey = new Dictionary<string, AttributeValue>
            {
                { haskKeyName, new AttributeValue { S = partitionKey }},
            };
            if (!string.IsNullOrEmpty(rangeKeyName))
            {
                entityKey.Add(rangeKeyName, new AttributeValue { S = rangeKey });
            }

            GetItemRequest request = new GetItemRequest
            {
                TableName = tableName,
                Key = entityKey,
            };

            GetItemResponse response = await this.dynamoDbClient.GetItemAsync(request);
            if (!response.IsItemSet)
            {
                return null;
            }

            Document rawDocument = Document.FromAttributeMap(response.Item);
            T entity = this.dynamoDbContext.FromDocument<T>(rawDocument);

            return entity;
        }
        catch (InternalServerErrorException)
        {
            throw;
        }
        catch (ProvisionedThroughputExceededException)
        {
            throw;
        }
        catch (RequestLimitExceededException)
        {
            throw;
        }
        catch (ResourceNotFoundException)
        {
            throw;
        }
    }

    public Task<T?> RetrieveFirstEntity<T>(string partitionKey)
    where T : class
    {
        throw new NotImplementedException();
    }

    private static List<string> RootFromPropertyPaths(List<string> properties) => properties.Select(p => p.Split(".")[0]).Distinct().ToList();

    public async Task<bool> UpdateEntity<T>(T entity)
        where T : class
    {
        try
        {
            await this.dynamoDbContext.SaveAsync(entity);
            // ConditionExpression = $"attribute_exists({dynamoEntity.Key.First().Key})"
        }
        catch (ConditionalCheckFailedException)
        {
            throw new ConcurrentWriteException();
        }
        catch (TransactionConflictException)
        {
            throw new ConcurrentWriteException();
        }

        return true;
    }

    public async Task<bool> UpdatePartialEntity<T>(T entity, List<string> properties)
        where T : class
    {
        try
        {
            List<string> rootProperties = RootFromPropertyPaths(properties);
            Dictionary<string, AttributeValueUpdate> attributes = this.dynamoDbContext.ToDocument(entity)
                .ToAttributeMap()
                .Where(kv => rootProperties.Contains(kv.Key))
                .ToDictionary(kv => kv.Key,
                              kv => new AttributeValueUpdate
                              {
                                  Action = AttributeAction.PUT,
                                  Value = kv.Value
                              });

            this.logger.LogDebug($"Updating partial [{entity.GetDynamoEntityId()}]");

            string? hashKeyAttributeName = DynamoEntityExtensions.GetHashKeyAttributeName<T>();
            string? rangeKeyAttributeName = DynamoEntityExtensions.GetRangeKeyAttributeName<T>();

            UpdateItemRequest request = new UpdateItemRequest
            {
                TableName = DynamoEntityExtensions.GetDynamoEntityTableName<T>(),
                AttributeUpdates = attributes,
                Key = new Dictionary<string, AttributeValue> {
                    { hashKeyAttributeName.Ensure(), new AttributeValue { S = entity.GetHashKeyValue() } }
                }
                // TODO etag for concurrency?
            };

            if (!string.IsNullOrEmpty(rangeKeyAttributeName))
            {
                request.Key.Add(rangeKeyAttributeName, new AttributeValue { S = entity.GetRangeKeyValue() });
            }

            UpdateItemResponse response = await this.dynamoDbClient.UpdateItemAsync(request);
        }
        catch (ConditionalCheckFailedException)
        {
            throw new ConcurrentWriteException();
        }
        catch (TransactionConflictException)
        {
            throw new ConcurrentWriteException();
        }

        return true;
    }

    public async Task<T?> UpdateEntity<T>(string entityId, Func<T?, T?> updateFunction)
        where T : class
    {
        ArgumentNullException.ThrowIfNull(updateFunction);

        T? entity = await this.RetrieveEntity<T>(entityId);
        T? updatedEntity = updateFunction(entity);
        if (updatedEntity == null)
        {
            return null;
        }

        bool updateResult = await this.UpdateEntity<T>(updatedEntity);
        return updateResult ? updatedEntity : null;
    }

    public async Task<T?> UpdateEntityAsync<T>(string entityId, Func<T?, Task<T?>> updateFunction)
        where T : class
    {
        ArgumentNullException.ThrowIfNull(updateFunction);

        T? entity = await this.RetrieveEntity<T>(entityId);
        T? updatedEntity = await updateFunction(entity);
        if (updatedEntity == null)
        {
            return null;
        }

        bool updateResult = await this.UpdateEntity<T>(updatedEntity);
        return updateResult ? updatedEntity : null;
    }

    public Task SetEntity<T>(T entity)
        where T : class
    {
        return this.dynamoDbContext.SaveAsync<T>(entity);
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

    public async Task<bool> DeleteEntity<T>(T entity)
    where T : class
    {
        await this.dynamoDbContext.DeleteAsync<T>(entity);
        return true;
    }

    public async Task<bool> DeleteEntity<T>(string entityId)
        where T : class
    {
        (object hashKey, object? rangeKey) = DynamoEntityExtensions.ParseDynamoEntityId<T>(entityId);

        Task deletionTask = (rangeKey is null)
            ? this.dynamoDbContext.DeleteAsync<T>(hashKey)
            : this.dynamoDbContext.DeleteAsync<T>(hashKey, rangeKey);
        await deletionTask;

        return true;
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
            Document originalNative = this.dynamoDbContext.ToDocument(originalEntity);
            Document modifiedNative = this.dynamoDbContext.ToDocument(modifiedEntity);

            if (originalNative.Equals(modifiedNative))
            {
                this.logger.LogDebug($"Update is void: Entity {modifiedEntity.GetDynamoEntityId()} was not modified");
                return true;
            }

            if (partialUpdateHints != null && partialUpdateHints.Count > 0)
            {
                this.logger.LogWarning($"Partial Update not supported: Entity {modifiedEntity.GetDynamoEntityId()} full update");
            }

            return await this.UpdateEntity(modifiedEntity);
        }

        // Both are null, nothing to do
        return true;
    }

    public async Task<List<T>> EnumeratePartition<T>(string partitionKey)
        where T : class
    {
        PropertyInfo? hashKeyProperty = typeof(T).GetDynamoHashKeyProperty();
        if (hashKeyProperty is null)
        {
            throw new DynamoInconsistentSchemaDALException<T>("HaskKey is required");
        }

        object haskKeyValue = partitionKey.DynamoHashKeyAsTypedObject<T>();
        IAsyncSearch<T> asyncSearch = this.dynamoDbContext.QueryAsync<T>(haskKeyValue);
        List<T> results = await asyncSearch.GetRemainingAsync();
        return results;
    }

    public async Task<List<T>> EnumerateBySecondaryKey<T>(string secondaryKey)
        where T : class
    {
        PropertyInfo? sortKeyProperty = typeof(T).GetDynamoRangeKeyProperty();
        if (sortKeyProperty is null)
        {
            throw new DynamoInconsistentSchemaDALException<T>("RangeKey is required");
        }

        object rangeKeyValue = secondaryKey.DynamoRangeKeyAsTypedObject<T>();
        var scanCondition = new ScanCondition(sortKeyProperty.Name, ScanOperator.Equal, rangeKeyValue);
        IAsyncSearch<T> asyncSearch = this.dynamoDbContext.ScanAsync<T>(new List<ScanCondition> { scanCondition });
        List<T> results = await asyncSearch.GetRemainingAsync();
        return results;
    }

    public async Task<List<T>> EnumerateGlobalSecondaryIndexHashKey<T>(string indexName, object indexValue)
        where T : class
    {
        IAsyncSearch<T> asyncSearch = this.dynamoDbContext.QueryAsync<T>(indexValue, new QueryConfig { IndexName = indexName, Conversion = DynamoDBEntryConversion.V2 });
        List<T> results = await asyncSearch.GetRemainingAsync();
        return results;
    }

    public async Task<List<T>> EnumerateAll<T>()
        where T : class
    {
        IAsyncSearch<T> asyncSearch = this.dynamoDbContext.ScanAsync<T>(new List<ScanCondition> { });
        List<T> results = await asyncSearch.GetRemainingAsync();
        return results;
    }

    public async Task SetupAsync<T>()
        where T : class
    {
        try
        {
            string tableClientName = DynamoEntityExtensions.GetDynamoEntityTableName<T>();
            DescribeTableResponse response = await this.dynamoDbClient.DescribeTableAsync(tableClientName);

            TableDescription? tableDescription = response.Table;
            DynamoEntityExtensions.VerifySchema<T>(
                        tableDescription.KeySchema,
                        tableDescription.AttributeDefinitions,
                        tableDescription.GlobalSecondaryIndexes ?? new List<GlobalSecondaryIndexDescription>());

            this.logger.LogInformation($"Table for {typeof(T).Name} defined and consistent.");
        }
        catch (ResourceNotFoundException)
        {
            //if (this.localDevConfig.AllowDDL)
            //{
            //    this.logger.LogInformation($"Table for {typeof(T).Name} is missing: Creating");

            //    ProvisionedThroughput defaultProvisionnedThroughtput = new ProvisionedThroughput
            //    {
            //        ReadCapacityUnits = 1,
            //        WriteCapacityUnits = 1,
            //    };

            //    DynamoEntityExtensions.ExtractSchema<T>(defaultProvisionnedThroughtput,
            //        out List<KeySchemaElement> keySchema,
            //        out List<AttributeDefinition> valueSchema,
            //        out List<GlobalSecondaryIndex> globalSecondaryIndexes);

            //    CreateTableRequest createRequest = new CreateTableRequest
            //    {
            //        TableClass = TableClass.STANDARD,
            //        TableName = DynamoEntityExtensions.GetDynamoEntityTableName<T>(),
            //        AttributeDefinitions = valueSchema,
            //        KeySchema = keySchema,
            //        GlobalSecondaryIndexes = globalSecondaryIndexes.Count > 0 ? globalSecondaryIndexes : null,
            //        ProvisionedThroughput = defaultProvisionnedThroughtput
            //    };

            //    CreateTableResponse response = await this.dynamoDbClient.CreateTableAsync(createRequest);
            //    return;
            //}

            this.logger.LogError($"Table for {typeof(T).Name} is missing.");
        }
        catch (Exception ex)
        {
            this.logger.LogError(ex, $"Table for {typeof(T).Name} setup failed.");
        }
    }

    // Dynamodb continuation token is not a string, it's a weird map, use it as string
    private static string? SerializeLastEvaluatedKey(Dictionary<string, AttributeValue>? lastEvaluatedKey)
    {
        if (lastEvaluatedKey == null || lastEvaluatedKey.Count == 0)
            return null;
        byte[] utf8 = JsonSerializer.SerializeToUtf8Bytes(lastEvaluatedKey);
        return Convert.ToBase64String(utf8);
    }

    private static Dictionary<string, AttributeValue>? DeserializeLastEvaluatedKey(string? token)
    {
        if (string.IsNullOrEmpty(token))
            return null;

        byte[] data = Convert.FromBase64String(token);
        var dict = JsonSerializer.Deserialize<Dictionary<string, AttributeValue>>(data);
        return dict;
    }

}

