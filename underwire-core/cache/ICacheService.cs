// -----------------------------------------------------------------
// Underwire 2026.
// -----------------------------------------------------------------
namespace Underwire.Core.Cache;

using Microsoft.Extensions.Caching.Memory;
using System.Threading.Tasks;
using ZiggyCreatures.Caching.Fusion;

public interface ICacheService
{
    public T GetOrAdd<T>(string key, Func<T> itemFactory);

    public Task<T> GetOrAddAsync<T>(string key, Func<Task<T>> itemFactory);

    public Task<T> GetOrAddAsync<T>(string key, Func<Task<T>> itemFactory, TimeSpan timeToLive);

    public Task<T> GetOrAddAsync<T>(string key, Func<ICacheEntry?, FusionCacheFactoryExecutionContext<T>?, Task<T>> itemFactory);
}
