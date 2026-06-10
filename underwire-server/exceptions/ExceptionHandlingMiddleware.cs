// -----------------------------------------------------------------
// Underwire 2026.
// -----------------------------------------------------------------
namespace Underwire.Server.Exceptions;

using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System;
using System.Net;
using System.Net.Mime;
using System.Text.Json;
using Underwire.Server.Http;
using Underwire.Server.Http.Exceptions;

public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate next;

    private readonly ILogger<ExceptionHandlingMiddleware> logger;

    private static bool IncludeDebugInfo => true;

    public ExceptionHandlingMiddleware(
        RequestDelegate next,
        ILogger<ExceptionHandlingMiddleware> logger)
    {
        this.next = next;
        this.logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await this.next(context);
        }
        catch (Exception ex)
        {
            (HttpStatusCode statusCode, HttpErrorResponseBody httpResponseBody) = this.ComputeHttpErrorResponseBody(ex);
            await SetHttpResponse(context.Response, statusCode, httpResponseBody);
        }
    }

    private (HttpStatusCode, HttpErrorResponseBody) ComputeHttpErrorResponseBody(Exception exception)
    {
        HttpApiException? httpException = exception as HttpApiException;
        if (httpException != null)
        {
            this.logger.LogWarning("Handling Http Exception {Exception}", httpException.ToString());
            return (httpException.StatusCode, new HttpErrorResponseBody(httpException, IncludeDebugInfo));
        }

        this.logger.LogError("Unexpected Exception {ExceptionType}: {ExceptionMessage} {ExceptionStackTrace}", exception.GetType().Name, exception.Message, exception.StackTrace);
        return (HttpStatusCode.InternalServerError, new HttpErrorResponseBody(exception, IncludeDebugInfo));
    }

    private static Task SetHttpResponse(HttpResponse response, HttpStatusCode statusCode, HttpErrorResponseBody responseBody)
    {
        response.StatusCode = (int)statusCode;
        response.ContentType = MediaTypeNames.Application.Json;
        return response.WriteAsync(JsonSerializer.Serialize(responseBody));
    }
}
