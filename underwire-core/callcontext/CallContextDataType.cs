// -----------------------------------------------------------------
// Underwire 2026.
// -----------------------------------------------------------------
namespace Underwire.Core.CallContext;

public static class CallContextDataType
{
    public static readonly string InvocationStartDateTime = "invocation_start_datetime";
    public static readonly string ScopeUtcNow = "utc_now";
    public static readonly string TimeshiftPlayer = "timeshift_player";

    public static readonly string TransactionRandom = "transaction_random";
    public static readonly string TransactionRandomSeed = "transaction_random_seed";

    public static readonly string FlagHttpQueryLogging = "flag_http_query_logging";
}
