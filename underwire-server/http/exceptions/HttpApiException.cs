// -----------------------------------------------------------------
// Underwire 2026.
// -----------------------------------------------------------------

namespace Underwire.Server.Http.Exceptions;

using System.Net;

public class HttpApiException : Exception
{
    public HttpApiException(HttpStatusCode statusCode, string errorCategory, int errorCode, string debugMessage)
    {
        this.StatusCode = statusCode;
        this.ErrorCategory = errorCategory;
        this.ErrorCode = errorCode;
        this.DebugMessage = debugMessage;
    }

    public HttpApiException(HttpStatusCode statusCode, string errorCategory, int errorCode, string debugMessage, Exception innerException)
    : base("Unhandled Exception", innerException)
    {
        this.StatusCode = statusCode;
        this.ErrorCategory = errorCategory;
        this.ErrorCode = errorCode;
        this.DebugMessage = debugMessage;
    }

    public HttpStatusCode StatusCode { get; }

    public string ErrorCategory { get; }

    public int ErrorCode { get; }

    public string DebugMessage { get; }

    private string FullErrorCode => $"{this.ErrorCategory}:{this.ErrorCode}";

    public override string ToString()
    {
        var header = $"HttpException, StatusCode={this.StatusCode}, ErrorCode={this.FullErrorCode}, DebugMessage='{this.DebugMessage}'";
        var trace = this.StackTrace;
        var inner = this.InnerException?.ToString();

        return $"{header}{(trace is not null ? "\nTrace:\n" + trace : string.Empty)}{(inner is not null ? "\nInnerException\n" + inner : string.Empty)}";
    }
}
