// -----------------------------------------------------------------
// Underwire 2026.
// -----------------------------------------------------------------
namespace Underwire.Authentication;

using Microsoft.Extensions.DependencyInjection;
using Underwire.Authentication.Steam;
using Underwire.Core.Http;
using Underwire.Server.Configuration;

public static class IServiceCollectionExtensions
{
    public static IServiceCollection UseAuthenticationServices(this IServiceCollection serviceCollection, ApplicationInitConfig initConfig)
    {
        serviceCollection.AddSingleton<IBearerTokenService, BearerTokenService>();
        serviceCollection.AddSingleton<ICredentialsValidatorService, CredentialsValidatorService>();

        serviceCollection.AddKeyedSingleton<ICredentialsValidator, AdminCredentialsValidator>("Admin");
        serviceCollection.AddKeyedSingleton<ICredentialsValidator, DevCredentialsValidator>("Dev");
        serviceCollection.AddKeyedSingleton<ICredentialsValidator, PasswordCredentialsValidator>("Password");
        serviceCollection.AddKeyedSingleton<ICredentialsValidator, SecretCredentialsValidator>("Secret");
        serviceCollection.AddKeyedSingleton<ICredentialsValidator, SteamCredentialsValidator>("Steam");

        serviceCollection.AddSingleton<SteamUserAuthClient>();
        serviceCollection.AddSingleton<SteamUserClient>();
        serviceCollection.AddSingleton<SteamMicroTxnClient>();

        serviceCollection.AddSingleton<ServiceClientHelper>();


        return serviceCollection;
    }
}
