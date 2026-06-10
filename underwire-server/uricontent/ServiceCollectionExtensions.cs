// -----------------------------------------------------------------
// Underwire 2026.
// -----------------------------------------------------------------
namespace Underwire.Server.UriContent;

using Microsoft.Extensions.DependencyInjection;
using Underwire.Server.Configuration;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddUriContentDAL(this IServiceCollection serviceCollection, ApplicationInitConfig initConfig)
    {
        serviceCollection.AddSingleton<IUriContentDAL, UriContentDAL>();

        foreach (var scheme in UriContentHttpDAL.SUPPORTED_SCHEMES)
            serviceCollection.AddKeyedSingleton<IUriContentImplDAL, UriContentHttpDAL>(scheme);

        foreach (var scheme in UriContentFileDAL.SUPPORTED_SCHEMES)
            serviceCollection.AddKeyedSingleton<IUriContentImplDAL, UriContentFileDAL>(scheme);

        foreach (var scheme in UriContentRelativeFileDAL.SUPPORTED_SCHEMES)
            serviceCollection.AddKeyedSingleton<IUriContentImplDAL, UriContentRelativeFileDAL>(scheme);

        foreach (var scheme in UriContentAmazonS3DAL.SUPPORTED_SCHEMES)
            serviceCollection.AddKeyedSingleton<IUriContentImplDAL, UriContentAmazonS3DAL>(scheme);

        return serviceCollection;
    }
}
