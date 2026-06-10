// -----------------------------------------------------------------
// Underwire 2026.
// -----------------------------------------------------------------
namespace Underwire.Core.CallContext;

public static class CallContextAccessorExtensions
{
    public static DateTime RequestStartTime(this ICallContextAccessor accessor) => accessor.GetData<DateTime>(CallContextDataType.InvocationStartDateTime);
}
