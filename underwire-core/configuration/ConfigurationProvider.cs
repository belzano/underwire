// -----------------------------------------------------------------
// Underwire 2026.
// -----------------------------------------------------------------

namespace Underwire.Core.Configuration;

public interface IConfigurationProvider<T>
    where T : class
{
    public T? Config { get; }
}

