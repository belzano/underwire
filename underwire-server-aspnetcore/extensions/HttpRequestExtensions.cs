// -----------------------------------------------------------------
// Underwire 2026.
// -----------------------------------------------------------------
namespace Underwire.Core.Extensions;

using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Primitives;

public static class HttpRequestExtensions
{
    public static bool TryGetHeader(this HttpRequest request, string paramName, out string? paramValue)
    {
        paramValue = null;
        if (!request.Headers.TryGetValue(paramName, out StringValues paramValues))
            return false;

        paramValue = paramValues.First();
        return true;
    }

    public static bool TryGetQueryParam(this HttpRequest request, string paramName, out string? paramValue)
    {
        paramValue = null;
        if (!request.Query.ContainsKey(paramName))
            return false;

        paramValue = request.Query[paramName];
        return true;
    }
}
