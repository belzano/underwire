// -----------------------------------------------------------------
// Underwire 2026.
// -----------------------------------------------------------------

namespace Underwire.Server.Configuration;

using Microsoft.Extensions.Logging;
using System;
using System.Threading.Tasks;
using Underwire.Server.Daemon;
using Underwire.Server.UriContent;

public interface IConfigurationRegistryService
{
    public Task<T?> RegisterConfiguration<T>(Uri uri) where T : class;

    public T? GetConfiguration<T>();
}

public class ConfigurationRegistryService : IConfigurationRegistryService, IDaemonWorker
{
    private readonly IUriContentDAL uriContentDal;
    private readonly ILogger _logger;

    private ConfigurationRegistry _registry;

    public ConfigurationRegistryService(
        IUriContentDAL uriContentDal,
        ILogger<ConfigurationRegistryService> logger)
    {
        this.uriContentDal = uriContentDal;
        this._logger = logger;

        this._registry = new ConfigurationRegistry(this._logger);
    }

    public async Task<T?> RegisterConfiguration<T>(Uri uri)
        where T : class
    {
        this._logger.LogInformation($"Registering static config {typeof(T).Name} from [{uri}]");
        Func<Task<T?>> loader = () => this.uriContentDal.RetrieveContent<T>(uri);
        return await this._registry.RegisterConfig(loader);
    }

    public T? GetConfiguration<T>()
    {
        return this._registry.GetConfig<T>();
    }

    DaemonWorkerConfig IDaemonWorker.DaemonWorkerConfig() => new DaemonWorkerConfig
    {
        ActivationDelay = TimeSpan.FromMinutes(1),
        PostErrorDelay = TimeSpan.FromMinutes(1),
        RequiresStateFlushOnExit = false,
    };

    Task<TimeSpan> IDaemonWorker.DaemonWork(CancellationToken stoppingToken)
    {
        return this._registry.FetchConfigs()
            .ContinueWith(_ => TimeSpan.FromMinutes(1));
    }
}
