// -----------------------------------------------------------------
// Underwire 2026.
// -----------------------------------------------------------------

namespace Underwire.Server.Http.Exceptions;

using System.Net;

public class BadRequestException : HttpApiException
{
    public BadRequestException(string errorCategory, int errorCode, string debugMessage)
        : base(HttpStatusCode.BadRequest, errorCategory, errorCode, debugMessage)
    {
    }

    public BadRequestException(string errorCategory, int errorCode, string debugMessage, Exception innerException)
        : base(HttpStatusCode.BadRequest, errorCategory, errorCode, debugMessage, innerException)
    {
    }
}
