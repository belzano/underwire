// -----------------------------------------------------------------
// Underwire 2026.
// -----------------------------------------------------------------

namespace Underwire.Server.Http.Exceptions;

using System.Net;

public class InternalServerErrorException : HttpApiException
{
    public InternalServerErrorException(string errorCategory, int errorCode, string debugMessage)
        : base(HttpStatusCode.InternalServerError, errorCategory, errorCode, debugMessage)
    {
    }

    public InternalServerErrorException(string errorCategory, int errorCode, string debugMessage, Exception innerException)
        : base(HttpStatusCode.InternalServerError, errorCategory, errorCode, debugMessage, innerException)
    {
    }
}
