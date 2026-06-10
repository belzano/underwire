// -----------------------------------------------------------------
// Underwire 2026.
// -----------------------------------------------------------------
namespace Underwire.Server.Configuration;

public class InvalidConfigurationException : Exception
{
    public InvalidConfigurationException(string configurationType)
    : base($"Invalid configuration for {configurationType}")
    {
    }

    public InvalidConfigurationException(string configurationType, IEnumerable<string> missingFields)
    : base($"Missing field for {configurationType}: {string.Join(',', missingFields)}")
    {
    }
}
