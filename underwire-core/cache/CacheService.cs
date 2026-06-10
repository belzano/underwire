// -----------------------------------------------------------------
// Underwire 2026.
// -----------------------------------------------------------------
namespace Underwire.Core.Cache;

using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;
using Underwire.Core.CallContext;
using ZiggyCreatures.Caching.Fusion;

public enum CacheImplementation
{
    None,
    FusionCache,
}

public class CacheService : ICacheService
{
    private readonly ILogger<CacheService> logger;
    private readonly ICallContextAccessor callContextAccessor;
    private readonly IFusionCache fusionCache;

    public CacheService(
        ILogger<CacheService> logger,
        ICallContextAccessor callContextAccessor,
        IFusionCache fusionCache)
    {
        this.logger = logger;
        this.callContextAccessor = callContextAccessor;
        this.fusionCache = fusionCache;
    }

    private static CacheImplementation CacheImplementation => CacheImplementation.FusionCache;

    public T GetOrAdd<T>(string key, Func<T> itemFactory)
    {
        return CacheImplementation switch
        {
            CacheImplementation.None => itemFactory(),
            CacheImplementation.FusionCache => this.fusionCache.GetOrSet<T>(key, (_, _) => itemFactory()),
        };
    }

    public Task<T> GetOrAddAsync<T>(string key, Func<Task<T>> itemFactory)
    {
        return CacheImplementation switch
        {
            CacheImplementation.None => itemFactory(),
            CacheImplementation.FusionCache => this.fusionCache.GetOrSetAsync<T>(key, (_, _) => itemFactory()).AsTask(),
        };
    }

    public Task<T> GetOrAddAsync<T>(string key, Func<Task<T>> itemFactory, TimeSpan timeToLive)
    {
        return CacheImplementation switch
        {
            CacheImplementation.None => itemFactory(),
            CacheImplementation.FusionCache => this.fusionCache.GetOrSetAsync<T>(key, (ctx, _) =>
            {
                ctx.Options.Duration = timeToLive;
                return itemFactory();
            }).AsTask(),
        };
    }

    public Task<T> GetOrAddAsync<T>(string key, Func<ICacheEntry?, FusionCacheFactoryExecutionContext<T>?, Task<T>> itemFactory)
    {
        return CacheImplementation switch
        {
            CacheImplementation.None => itemFactory(null, null),
            CacheImplementation.FusionCache => this.fusionCache.GetOrSetAsync<T>(key, (ctx, _) => itemFactory(null, ctx)).AsTask(),
        };
    }
}
