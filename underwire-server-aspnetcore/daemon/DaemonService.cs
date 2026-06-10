// -----------------------------------------------------------------
// Underwire 2026.
// -----------------------------------------------------------------

namespace Underwire.AspNetCore.Daemon;

using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Underwire.Core.Extensions;
using Underwire.Server.Daemon;

public class DaemonService<T> : BackgroundService
       where T : IDaemonWorker
{
    private readonly T workerImpl;
    private readonly ILogger logger;

    public DaemonService(
        T workerImpl,
        ILogger<DaemonService<T>> logger)
    {
        this.workerImpl = workerImpl;
        this.logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        TimeSpan activationDelay = this.workerImpl.DaemonWorkerConfig().ActivationDelay;
        if (activationDelay > TimeSpan.Zero)
        {
            this.logger.LogInformation($"DaemonService<{typeof(T).Name}> started. (First activation delayed by {activationDelay.ToHumanReadable()})");
            await DaemonService<T>.Nap(activationDelay, stoppingToken);
        }
        else
        {
            this.logger.LogInformation($"DaemonService<{typeof(T).Name}> started.");
        }

        while (!stoppingToken.IsCancellationRequested)
        {
            TimeSpan sleepTime = await this.DoDaemonWork(stoppingToken);

            if (stoppingToken.IsCancellationRequested)
            {
                break;
            }

            if (sleepTime > TimeSpan.Zero)
            {
                await DaemonService<T>.Nap(sleepTime, stoppingToken);
            }

            if (this.workerImpl.DaemonWorkerConfig().RequiresStateFlushOnExit &&
                stoppingToken.IsCancellationRequested)
            {
                this.logger.LogInformation($"DaemonService<{typeof(T).Name}>.DoWork last invocation before termination.");
                await this.DoDaemonWork(stoppingToken);
                break;
            }
        }

        this.logger.LogInformation($"DaemonService<{typeof(T).Name}> stopped.");
        return;
    }

    private static async Task Nap(TimeSpan sleepTime, CancellationToken stoppingToken)
    {
        try
        {
            await Task.Delay(sleepTime, stoppingToken);
        }
        catch (TaskCanceledException)
        {
            // happens if task has been canceled during Task.Delay
        }
    }

    private async Task<TimeSpan> DoDaemonWork(CancellationToken stoppingToken)
    {
        try
        {
            TimeSpan sleepTime = await this.workerImpl.DaemonWork(stoppingToken);
            return sleepTime;
        }
        catch (Exception ex)
        {
            this.logger.LogError(ex, $"DaemonService<{typeof(T).Name}>.DoWork failed in Exception.");
        }

        return this.workerImpl.DaemonWorkerConfig().PostErrorDelay;
    }
}
