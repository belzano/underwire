// -----------------------------------------------------------------
// Underwire 2026.
// -----------------------------------------------------------------
namespace Underwire.Core.Time;

using Microsoft.Extensions.Logging;
using Underwire.Core.CallContext;

public class TimeService : ITimeService
{
    private readonly ILogger<TimeService> logger;

    private readonly ICallContextAccessor callContextAccessor;

    public TimeService(
        ILogger<TimeService> logger,
        ICallContextAccessor callContextAccessor)
    {
        this.logger = logger;
        this.callContextAccessor = callContextAccessor;
    }

    public DateTime UtcNow() => DateTime.UtcNow;

    public DateTime ScopeUtcNow() => this.callContextAccessor.GetData<DateTime>(CallContextDataType.ScopeUtcNow);
}

