// -----------------------------------------------------------------
// Underwire 2026.
// -----------------------------------------------------------------

namespace Underwire.Authentication.Steam;

public abstract class SteamResult
{
    public string Result { get; set; }
}

public class SteamParams<T>
{
    public T Params { get; set; }
    public SteamError Error { get; set; }
}

public enum SteamResultCode
{
    OK,
    Failure
}

public class SteamParamsWithResults<T> : SteamParams<T>
{
    public SteamResultCode Result { get; set; }
}

public class SteamError
{
    public int ErrorCode { get; set; }
    public string ErrorDesc { get; set; }
}

public class SteamResponse<T>
{
    public T Response { get; set; }
}
