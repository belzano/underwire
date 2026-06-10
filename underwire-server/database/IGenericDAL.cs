// -----------------------------------------------------------------
// Underwire 2026.
// -----------------------------------------------------------------


// -----------------------------------------------------------------
namespace Underwire.Server.Database;

public interface IGenericDAL
{
    string GetEntityId<T>(T entity)
       where T : class;

    Task<bool> CreateEntity<T>(T entity)
       where T : class;

    Task<T?> RetrieveEntity<T>(string entityId)
        where T : class;

    Task<bool> UpdateEntity<T>(T entity)
        where T : class;

    Task<bool> UpdatePartialEntity<T>(T entity, List<string> properties)
        where T : class;

    Task<bool> DeleteEntity<T>(T entity)
        where T : class;

    Task<bool> DeleteEntity<T>(string entityId)
        where T : class;

    Task<bool> SaveEntity<T>(T? originalEntity, T? modifiedEntity, List<string>? partialUpdateHints = null)
        where T : class;

    Task SetEntity<T>(T entity)
        where T : class;

    Task<List<T>> EnumerateAll<T>()
        where T : class;

    Task<List<T>> EnumeratePartition<T>(string partitionKey)
        where T : class;

    Task<List<T>> EnumerateBySecondaryKey<T>(string secondaryKey)
        where T : class;

    Task SetupAsync<T>()
        where T : class;
}
