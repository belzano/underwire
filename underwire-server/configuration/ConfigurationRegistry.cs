// -----------------------------------------------------------------
// Underwire 2026.
// -----------------------------------------------------------------

namespace Underwire.Server.Configuration;

using Microsoft.Extensions.Logging;
using System.Collections.Concurrent;

public interface IConfigurationRegistryEntry
{
    Task RefreshConfig();
}
public class ConfigurationRegistryEntry<T> : IConfigurationRegistryEntry
{
    required public Func<Task<T>> Loader { get; set; }
    required public T? Config { get; set; }

    public async Task RefreshConfig() => this.Config = await this.Loader();
}

public class ConfigurationRegistry
{
    private readonly ILogger logger;

    private readonly ConcurrentDictionary<Type, IConfigurationRegistryEntry> registryEntries = new ConcurrentDictionary<Type, IConfigurationRegistryEntry>();

    public ConfigurationRegistry(ILogger logger)
    {
        this.logger = logger;
    }

    public async Task<T?> RegisterConfig<T>(Func<Task<T>> loader)
    {
        IConfigurationRegistryEntry state = new ConfigurationRegistryEntry<T>
        {
            Loader = loader,
            Config = default(T)
        };

        this.registryEntries.TryAdd(typeof(T), state);

        // force first fetch
        await this.FetchConfig(typeof(T), state);

        return ((ConfigurationRegistryEntry<T>)state).Config;
    }

    public T? GetConfig<T>()
    {
        if (!this.registryEntries.TryGetValue(typeof(T), out IConfigurationRegistryEntry? state))
        {
            throw new Exception($"Config {typeof(T).Name} is not registered");
        }

        return ((ConfigurationRegistryEntry<T>)state).Config;
    }

    public async Task FetchConfigs()
    {
        await Task.WhenAll(this.registryEntries.Select(item => this.FetchConfig(item.Key, item.Value)));
    }

    public async Task FetchConfig<T>()
    {
        if (!this.registryEntries.TryGetValue(typeof(T), out IConfigurationRegistryEntry? state))
        {
            this.logger.LogError($"{typeof(T).Name} refresh unavailable: no such config registered");
            return;
        }

        await this.FetchConfig(typeof(T), state);
    }

    private async Task FetchConfig(Type staticConfigType, IConfigurationRegistryEntry state)
    {
        try
        {
            await state.RefreshConfig();
        }
        catch (Exception ex)
        {
            this.logger.LogError(ex, $"{staticConfigType.Name} refresh failed");
        }
    }
}
