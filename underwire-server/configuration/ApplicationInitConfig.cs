// -----------------------------------------------------------------
// Underwire 2026.
// -----------------------------------------------------------------

namespace Underwire.Server.Configuration;

using Amazon.Extensions.NETCore.Setup;
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;

public enum GenericDalImplementation
{
    None,
    MongoDb,
    DynamoDb,
}

public enum DatabaseConnectionType
{
    MongoDb,
    DynamoDb,
}

public class ApplicationInitConfigBuilder
{
    public IConfiguration? Configuration { get; set; }

    public GenericDalImplementation WithGenericDal { get; init; } = GenericDalImplementation.None;

    public bool AwsForcePathStyle { get; init; }

    public Dictionary<DatabaseConnectionType, string?> ConnectionStrings { get; init; } = new Dictionary<DatabaseConnectionType, string?>();

    public ApplicationInitConfigBuilder WithDatabaseConnection(DatabaseConnectionType ConnectionStringType, string? connectionString)
    {
        this.ConnectionStrings[ConnectionStringType] = connectionString;
        return this;
    }

    public ApplicationInitConfig Build()
    {
        ApplicationInitConfig config = new ApplicationInitConfig
        {
            AwsOptions = this.Configuration?.GetAWSOptions(),
            ConnectionStrings = this.ConnectionStrings,
            AwsForcePathStyle = this.AwsForcePathStyle,
            IsRunningInDocker = Environment.GetEnvironmentVariable("DOTNET_RUNNING_IN_CONTAINER") == "true",
        };

        return config;
    }
}

public class ApplicationInitConfig
{
    internal ApplicationInitConfig() { }

    required public AWSOptions? AwsOptions { get; init; }

    required public Dictionary<DatabaseConnectionType, string?> ConnectionStrings { get; init; }

    // https://blog.genezini.com/p/dotnet-and-aws-s3-with-localstack-how-to-develop-with-local-s3-buckets/
    required public bool AwsForcePathStyle { get; init; }

    required public bool IsRunningInDocker { get; init; }
}

public static class ApplicationInitConfigExtensions
{
    public static bool TryGetConnectionString(this ApplicationInitConfig initConfig, DatabaseConnectionType cnxType, out string connectionString)
    {
        if (!initConfig.ConnectionStrings.TryGetValue(cnxType, out string? rawConnectionString) ||
            string.IsNullOrEmpty(rawConnectionString))
        {
            connectionString = string.Empty;
            return false;
        }

        connectionString = rawConnectionString;
        return true;
    }
}
