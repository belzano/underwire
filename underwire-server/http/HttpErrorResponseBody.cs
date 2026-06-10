// -----------------------------------------------------------------
// Underwire 2026.
// -----------------------------------------------------------------
namespace Underwire.Server.Http;

using System.Text.Json.Serialization;
using Underwire.Core.Json;
using Underwire.Server.Http.Exceptions;

public class HttpErrorResponseBody
{
    public HttpErrorResponseBody(Exception exception, bool includeDebugInfo)
    {
        this.ErrorCode = 0;
        this.ErrorCategory = "base";
        this.DebugMessage = includeDebugInfo ? exception.Message : exception.GetType().ToString();
        this.Stacktrace = includeDebugInfo ? exception.StackTrace : null;
    }

    public HttpErrorResponseBody(HttpApiException exception, bool includeDebugInfo)
    {
        this.ErrorCode = exception.ErrorCode;
        this.ErrorCategory = exception.ErrorCategory;
        this.DebugMessage = includeDebugInfo ? $"{exception.DebugMessage} {exception.Message}" : exception.GetType().ToString();
        this.Stacktrace = includeDebugInfo ? exception.StackTrace : null;
    }

    public HttpErrorResponseBody()
    {
    }

    [JsonPropertyName("errorCode")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? ErrorCode { get; set; }

    [JsonPropertyName("errorCategory")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? ErrorCategory { get; set; }

    [JsonPropertyName("errorMessage")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? ErrorMessage { get; set; }

    [JsonPropertyName("debugMessage")]
    [JsonConverter(typeof(JsonStringRelaxedConverter))]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? DebugMessage { get; set; }

    [JsonPropertyName("debugStack")]
    [JsonConverter(typeof(JsonStringRelaxedConverter))]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Stacktrace { get; set; }
}
