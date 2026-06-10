// -----------------------------------------------------------------
// Underwire 2026.
// -----------------------------------------------------------------

namespace Underwire.Server.Daemon;

public class DaemonWorkerConfig
{
    public TimeSpan ActivationDelay { get; set; } = TimeSpan.Zero;

    public TimeSpan PostErrorDelay { get; set; } = TimeSpan.FromMinutes(1);

    public bool RequiresStateFlushOnExit { get; set; }
}
