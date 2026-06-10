// -----------------------------------------------------------------
// Underwire 2026.
// -----------------------------------------------------------------

namespace Underwire.AspNetCore.Daemon;

using Microsoft.Extensions.DependencyInjection;
using Underwire.Server.Daemon;

public static class DaemonServiceCollectionExtensions
{
    public static IServiceCollection AddSingletonAndDaemonize<TService>(this IServiceCollection services)
        where TService : class, IDaemonWorker
    {
        services.AddSingleton<TService>();
        services.Daemonize<TService>();
        return services;
    }

    public static IServiceCollection Daemonize<TService>(this IServiceCollection services)
        where TService : class, IDaemonWorker
    {
        services.AddHostedService<DaemonService<TService>>();
        return services;
    }
}
