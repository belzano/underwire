// -----------------------------------------------------------------
// Underwire 2026.
// -----------------------------------------------------------------

namespace Underwire.Server.Configuration;

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

public static class ConfigurationExtensions
{
    public static T Bind<T>(this IConfiguration iConfig)
        where T : class, new()
    {
        return iConfig.Bind<T>(typeof(T).Name);
    }

    public static T Bind<T>(this IConfiguration iConfig, string key)
        where T : class, new()
    {
        T config = new T();
        iConfig.Bind(key, config);
        return config;
    }

    public static T? BindIfExists<T>(this IConfiguration configuration)
    where T : class, new()
    {
        return configuration.BindIfExists<T>(typeof(T).Name);
    }

    public static T? BindIfExists<T>(this IConfiguration configuration, string key)
        where T : class, new()
    {
        ArgumentNullException.ThrowIfNull(configuration);

        IConfigurationSection section = configuration.GetSection(key);
        return section.Exists() ? configuration.Bind<T>(key) : null;
    }
}
