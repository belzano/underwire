// -----------------------------------------------------------------
// Underwire 2026.
// -----------------------------------------------------------------
namespace Underwire.Server.Mongo;

[AttributeUsage(AttributeTargets.Property, AllowMultiple = false)]
public sealed class MongoEntityConcurrencyVersionAttribute : Attribute
{
}
