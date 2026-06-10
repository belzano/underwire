// -----------------------------------------------------------------
// Underwire 2026.
// -----------------------------------------------------------------
namespace Underwire.Server.Mongo;

[AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
public sealed class MongoEntityAttribute : Attribute
{
    public MongoEntityAttribute(string collectionName)
    {
        this.CollectionName = collectionName;
    }

    public string CollectionName { get; }
}
