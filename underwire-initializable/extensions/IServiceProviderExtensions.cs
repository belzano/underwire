// -----------------------------------------------------------------
// Underwire 2026.
// -----------------------------------------------------------------
namespace Underwire.Server.Initializable;

public static class IServiceProviderExtensions
{
    public static Task<IServiceProvider> Initialize(this IServiceProvider serviceProvider)
    {
        return serviceProvider.DoInitialize();
    }
}
