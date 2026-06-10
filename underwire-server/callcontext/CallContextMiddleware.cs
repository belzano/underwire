// -----------------------------------------------------------------
// Underwire 2026.
// -----------------------------------------------------------------

namespace Underwire.Server.CallContext;

using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using System.Threading.Tasks;
using Underwire.Core.CallContext;

public class CallContextMiddleware
{
    private readonly RequestDelegate next;

    public CallContextMiddleware(RequestDelegate next)
    {
        this.next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        ICallContextAccessor callContextAccessor = context.RequestServices.GetRequiredService<ICallContextAccessor>();
        callContextAccessor.SetData(CallContextDataType.InvocationStartDateTime, DateTime.UtcNow);

        IHeaderDictionary headers = context.Request.Headers;
        var headersAsDic = headers.ToDictionary(hdr => hdr.Key, hdr => hdr.Value.AsEnumerable());
        callContextAccessor.CollectContextInitializationContribution(headersAsDic);

        await this.next(context);
    }
}

