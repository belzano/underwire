// -----------------------------------------------------------------
// Underwire 2026.
// -----------------------------------------------------------------
namespace Underwire.Core.Time;

public interface ITimeService
{
    DateTime UtcNow();

    DateTime ScopeUtcNow();
}
