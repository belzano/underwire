// -----------------------------------------------------------------
// Underwire 2026.
// -----------------------------------------------------------------
namespace Underwire.Server.Initializable;

using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using Underwire.Core.Extensions;

public static class IInitializableExtensions
{
    public static async Task<IServiceProvider> DoInitialize(this IServiceProvider serviceProvider)
    {
        var DebugLog = (string s) => { }; // Console.Out.WriteLine(s);

        var initializables = serviceProvider.GetServices<IInitializable>();

        ConcurrentDictionary<IInitializable, List<IInitializable>> dependencyMap = new(
            initializables.Distinct().ToDictionary(
                i => i,
                i =>
                {
                    var cto = i.GetType().GetConstructors()[0];
                    return cto.GetParameters()
                        .Select(p => serviceProvider.GetService(p.ParameterType) as IInitializable)
                        .WhereNotNull()
                        .ToList();
                }));

        DebugLog("Dependency map");
        foreach (var kv in dependencyMap)
        {
            DebugLog($"[{kv.Key.GetType().GetFormattedName()}]=>[{kv.Value.Select(d => d.GetType().GetFormattedName()).StringJoin()}]");
        }

        Func<IInitializable, Task> tryInit = (IInitializable i) => Task.CompletedTask;
        tryInit = async (IInitializable i) =>
        {
            // Checking if ready
            if (!dependencyMap.TryGetValue(i, out List<IInitializable>? deps) || deps is null)
                return;
            if (deps.Count != 0)
            {
                DebugLog($"Delaying [{i.GetType().GetFormattedName()}] init, waiting for [{deps.Select(d => d.GetType().GetFormattedName()).StringJoin()}]");
                return;
            }

            // Taking the ownership and start
            if (!dependencyMap.Remove(i, out _))
                return;

            DebugLog($"Initializing [{i.GetType().GetFormattedName()}]");
            await i.Initialize();

            // Remove myself from dependants and nudge
            await Task.WhenAll(dependencyMap
                .Where(pending => pending.Value.Remove(i))
                .Select(pending => pending.Key)
                .Select(tryInit));
        };

        await Task.WhenAll(dependencyMap.Keys.Select(tryInit));

        return serviceProvider;
    }

    public static IServiceCollection AddInitializable<TService, TImplementation>(this IServiceCollection serviceCollection)
        where TService : class
        where TImplementation : class, TService, IInitializable
    {
        serviceCollection.AddSingleton<TService, TImplementation>();
        serviceCollection.AddSingleton<IInitializable>(s => (IInitializable)s.GetRequiredService<TService>());
        return serviceCollection;
    }
}
