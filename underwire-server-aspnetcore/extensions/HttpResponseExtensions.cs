// -----------------------------------------------------------------
// Underwire 2026.
// -----------------------------------------------------------------
namespace Underwire.Core.Extensions;

using Microsoft.AspNetCore.Http;
using System.Net;
using Underwire.Server.Http;
using Underwire.Server.Http.Exceptions;

public static class HttpResponseExtensions
{
    public static Task<HttpResponse?> SetFromException(this HttpResponse? response, HttpApiException exception, bool includeStackTrace)
    {
        if (response is null)
            return Task.FromResult(response);

        if (!response.HasStarted)
            response.StatusCode = (int)exception.StatusCode;

        HttpErrorResponseBody body = new HttpErrorResponseBody(exception, includeStackTrace);
        return response.WriteAsJsonAsync(body).ContinueWith<HttpResponse?>(t => response);
    }

    public static Task<HttpResponse?> SetFromException(this HttpResponse? response, Exception exception, bool includeStackTrace, bool includeUnhandledExceptionMessage)
    {
        if (response is null)
            return Task.FromResult(response);

        if (!response.HasStarted)
            response.StatusCode = (int)HttpStatusCode.InternalServerError;

        HttpErrorResponseBody body = new HttpErrorResponseBody(exception, includeStackTrace);
        return response.WriteAsJsonAsync(body).ContinueWith<HttpResponse?>(t => response);
    }
}
