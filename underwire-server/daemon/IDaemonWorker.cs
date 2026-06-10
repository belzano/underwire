// -----------------------------------------------------------------
// Underwire 2026.
// -----------------------------------------------------------------

namespace Underwire.Server.Daemon;

public interface IDaemonWorker
{
    public DaemonWorkerConfig DaemonWorkerConfig() => new DaemonWorkerConfig();

    public Task<TimeSpan> DaemonWork(CancellationToken stoppingToken);
}
