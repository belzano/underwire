// -----------------------------------------------------------------
// Underwire 2026.
// -----------------------------------------------------------------
namespace Underwire.Core;

using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.DataModel;
using Amazon.S3;
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Driver;
using System.Text.Json;
using System.Text.Json.Serialization.Metadata;
using Underwire.AspNetCore.Daemon;
using Underwire.Core.Cache;
using Underwire.Core.CallContext;
using Underwire.Core.Extensions;
using Underwire.Core.Random;
using Underwire.Core.Time;
using Underwire.Server.Bson;
using Underwire.Server.CallContext;
using Underwire.Server.Configuration;
using Underwire.Server.Database;
using Underwire.Server.Dynamo;
using Underwire.Server.Mongo;
using Underwire.Server.Telemetry;
using Underwire.Server.UriContent;
using ZiggyCreatures.Caching.Fusion;

public static class IServiceCollectionExtensions
{
    public static IServiceCollection UseCoreServices(this IServiceCollection serviceCollection, ApplicationInitConfig initConfig)
    {
        // Configuration
        serviceCollection.AddSingletonAndDaemonize<ConfigurationRegistryService>();
        serviceCollection.AddSingleton<IConfigurationRegistryService>(s => s.GetRequiredService<ConfigurationRegistryService>());

        // Shared utilities
        serviceCollection.AddSingleton<IRandomService, RandomService>();
        serviceCollection.AddSingleton<ITimeService, TimeService>();

        serviceCollection.AddSingleton(new JsonSerializerOptions
        {
            TypeInfoResolver = new DefaultJsonTypeInfoResolver
            {
                Modifiers = { }
            }
        });

        serviceCollection.AddHttpClient();
        serviceCollection.ConfigureHttpClientDefaults(
            (IHttpClientBuilder httpClientBuilder) =>
            {
                httpClientBuilder.RemoveAllLoggers();
                httpClientBuilder.ConfigureHttpClient(
                    (IServiceProvider serviceProvider, HttpClient httpClient) =>
                    {
                        TimeSpan defaultHttpTimeout = Environment.GetEnvironmentVariable("HTTP_CLIENT_DEFAULT_TIMEOUT")
                            ?.Transform(TimeSpanExtensions.TryParseHumanReadable)
                            ?? TimeSpan.FromSeconds(5);
                        httpClient.Timeout = defaultHttpTimeout;
                    });
            });

        serviceCollection.AddUriContentDAL(initConfig);

        // Call context
        object value = serviceCollection.AddHttpContextAccessor();
        serviceCollection.AddSingleton<HttpCallContextAccessor>();
        serviceCollection.AddSingleton<ICallContextAccessor>(s => s.GetRequiredService<HttpCallContextAccessor>());

        serviceCollection.AddFusionCache()
            .WithDefaultEntryOptions(new FusionCacheEntryOptions
            {
                Duration = TimeSpan.FromMinutes(5), // Default cache duration
                EagerRefreshThreshold = 0.8f,
            })
            .WithoutLogger();
        serviceCollection.AddSingleton<ICacheService, CacheService>();

        // AWS
        if (initConfig.AwsOptions is not null)
            serviceCollection.AddDefaultAWSOptions(initConfig.AwsOptions);

        // S3
        var config = new AmazonS3Config();
        config.ForcePathStyle = initConfig.AwsForcePathStyle;
        serviceCollection.AddSingleton<IAmazonS3>(new AmazonS3Client(config));

        // Dynamo
        {
            serviceCollection.AddKeyedSingleton<IGenericDAL, DynamoGenericDAL>("dynamo");
            serviceCollection.AddSingleton<IDynamoDBContext, DynamoDBContext>();

            initConfig.TryGetConnectionString(DatabaseConnectionType.DynamoDb, out string dynamoCnxStr);
            if (!string.IsNullOrEmpty(dynamoCnxStr))
            {
                serviceCollection.AddSingleton<IAmazonDynamoDB>(sp =>
                    new AmazonDynamoDBClient(new AmazonDynamoDBConfig
                    {
                        ServiceURL = dynamoCnxStr
                    }));
            }
            else
            {
                serviceCollection.AddAWSService<IAmazonDynamoDB>();
            }
        }

        // Mongo
        if (initConfig.TryGetConnectionString(DatabaseConnectionType.MongoDb, out string mongoCnxStr))
        {
            serviceCollection.AddSingleton<MongoClient>(new MongoClient(mongoCnxStr));
            serviceCollection.AddKeyedSingleton<IGenericDAL, MongoGenericDAL>("mongo");
        }

        return serviceCollection;
    }
}
