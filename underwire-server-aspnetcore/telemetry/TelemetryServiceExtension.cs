// -----------------------------------------------------------------
// Underwire 2026.
// -----------------------------------------------------------------
namespace Underwire.Server.Telemetry;

using Microsoft.Extensions.DependencyInjection;
using Underwire.AspNetCore.Daemon;
using Underwire.Server.Telemetry.Configuration;
using Underwire.Server.Telemetry.DAL;

public static class TelemetryServiceExtension
{
    public static void AddTelemetry(
        this IServiceCollection services,
        TelemetryConfig telemetryConfig)
    {
        services.AddSingleton<TelemetryConfig>(telemetryConfig);

        switch (telemetryConfig.EventsPublicationTarget)
        {
            case Configuration.EventsPublicationTargetType.None:
                services.AddSingleton<ITelemetryService, TelemetryService>();
                services.AddSingleton<ITelemetryEventDAL, TelemetryEventNullDAL>();
                break;
            case EventsPublicationTargetType.Logging:
                services.AddSingleton<ITelemetryService, TelemetryService>();
                services.AddSingleton<ITelemetryEventDAL, TelemetryEventLoggingDAL>();
                break;
            case EventsPublicationTargetType.BatchLogging:
                services.AddSingletonAndDaemonize<TelemetryBatchService>();
                services.AddSingleton<ITelemetryService>(s => s.GetRequiredService<TelemetryBatchService>());
                services.AddSingleton<ITelemetryEventDAL, TelemetryEventLoggingDAL>();
                break;
            case EventsPublicationTargetType.UriContent:
                services.AddSingleton<ITelemetryService, TelemetryService>();
                services.AddSingleton<ITelemetryEventDAL, TelemetryEventUriContentDAL>();
                break;
            case EventsPublicationTargetType.AmazonS3:
                services.AddSingletonAndDaemonize<TelemetryBatchService>();
                services.AddSingleton<ITelemetryService>(s => s.GetRequiredService<TelemetryBatchService>());
                services.AddSingleton<ITelemetryEventDAL, TelemetryEventS3DAL>();
                break;
        }
    }
}
