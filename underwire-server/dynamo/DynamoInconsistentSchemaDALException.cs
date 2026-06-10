// -----------------------------------------------------------------
// Underwire 2026.
// -----------------------------------------------------------------
namespace Underwire.Server.Dynamo;

public class DynamoInconsistentSchemaDALException<T> : Exception
    where T : class
{
    public DynamoInconsistentSchemaDALException(string debugMessage)
        : base($"Inconsistent schema for entity {typeof(T).Name} (Table [{DynamoEntityExtensions.GetDynamoEntityTableName<T>()}]) {debugMessage}")
    {
    }
}
