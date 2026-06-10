// -----------------------------------------------------------------
// Underwire 2026.
// -----------------------------------------------------------------

namespace Underwire.Core.Extensions;

using Microsoft.Extensions.Configuration;

public static class IConfigurationBuilderExtensions
{
    public static IConfigurationBuilder Setup(this IConfigurationBuilder builder)
    {
        string? environment = Environment.GetEnvironmentVariable("GONAD_ENV");

        return builder
            .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
            .AddJsonFile($"appsettings.{environment}.json", optional: true, reloadOnChange: true)
            .AddEnvironmentVariables();
    }
}
