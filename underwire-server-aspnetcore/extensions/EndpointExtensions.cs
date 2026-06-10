// -----------------------------------------------------------------
// Underwire 2026.
// -----------------------------------------------------------------
namespace Underwire.Core.Extensions;

using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Metadata;


public static class EndpointExtensions
{
    public static string? InvocationEntryName(this Endpoint? endpoint)
    {
        // Ex display name for controller:
        // Underwire.Services.Config.Triggers.Config.V1.ConfigHttpEndpoint.V1S2SHealthcheckMvc (config-service)
        // Display name for minimal api has to be set manually .WithDisplayName("XXX.YYY"). Default is generated from path, ex: 
        // HTTP: GET /
        string? endpointDisplayName = endpoint?.DisplayName;
        if (string.IsNullOrEmpty(endpointDisplayName))
        {
            return null;
        }

        string displayName = endpointDisplayName.Split(' ').First();
        string[] tokens = displayName.Split('.');
        if (tokens.Length < 2)
        {
            return displayName;
        }

        return $"{tokens[tokens.Length - 2]}.{tokens[tokens.Length - 1]}";
    }

    public static string? InvocationEntryRoute(this Endpoint? endpoint)
    {
        IRouteDiagnosticsMetadata? routeDiagnosticsMetadata = endpoint?.Metadata.GetMetadata<IRouteDiagnosticsMetadata>();
        return routeDiagnosticsMetadata?.Route;
    }
}
