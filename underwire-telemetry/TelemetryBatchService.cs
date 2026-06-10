// -----------------------------------------------------------------
// Underwire 2026.
// -----------------------------------------------------------------
namespace Underwire.Server.Telemetry;

using Microsoft.Extensions.Logging;
using System.Collections.Concurrent;
using Underwire.Server.Daemon;
using Underwire.Server.Telemetry.DAL;

public class TelemetryBatchService : ITelemetryService, IDaemonWorker
{
    private static TimeSpan activationDelay = TimeSpan.FromSeconds(60);
    private static TimeSpan postErrorDelay = TimeSpan.FromSeconds(60);
    private static TimeSpan flushPeriodSeconds = TimeSpan.FromSeconds(60);

    private ConcurrentQueue<TelemetryEvent> pendingEvents = new ConcurrentQueue<TelemetryEvent>();

    private readonly ILogger<TelemetryBatchService> logger;

    private ITelemetryEventDAL telemetryEventDAL;

    public TelemetryBatchService(
        ILogger<TelemetryBatchService> logger,
        ITelemetryEventDAL telemetryEventDAL)
    {
        this.logger = logger;
        this.telemetryEventDAL = telemetryEventDAL;
    }

    public DaemonWorkerConfig DaemonWorkerConfig() => new DaemonWorkerConfig
    {
        ActivationDelay = activationDelay,
        PostErrorDelay = postErrorDelay,
        RequiresStateFlushOnExit = true,
    };

    public async Task<TimeSpan> DaemonWork(CancellationToken stoppingToken)
    {
        await this.SaveTelemetryEvents();

        return flushPeriodSeconds;
    }

    public Task PublishEvent(TelemetryEvent telemetryEvent)
    {
        this.pendingEvents.Enqueue(telemetryEvent);
        return Task.CompletedTask;
    }

    private async Task SaveTelemetryEvents()
    {
        List<TelemetryEvent> telemetryEvents = new List<TelemetryEvent>();

        while (this.pendingEvents.TryDequeue(out TelemetryEvent? telemetryEvent))
        {
            if (telemetryEvent is null)
                continue;
            telemetryEvents.Add(telemetryEvent);
        }

        if (telemetryEvents.Count == 0)
            return;

        await this.telemetryEventDAL.SaveTelemetryEvents(telemetryEvents);
    }
}

