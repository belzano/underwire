// -----------------------------------------------------------------
// Underwire 2026.
// -----------------------------------------------------------------
namespace Underwire.Server.CallContext;

using Microsoft.AspNetCore.Http;
using System.Security.Claims;
using Underwire.Core.CallContext;
using Underwire.Core.Extensions;

public class HttpCallContextAccessor : ICallContextAccessor
{
    private readonly IHttpContextAccessor httpContextAccessor;

    public override bool TryGetData<T>(string name, out T? data)
        where T : default
    {
        if (this.HttpContext.Items.TryGetValue(name, out object? result) &&
            result != null)
        {
            data = (T)result;
            return true;
        }

        data = default(T);
        return false;
    }

    public override void SetData(string name, object data)
    {
        this.HttpContext.Items[name] = data;
    }

    public override void RemoveData(string name)
    {
        this.HttpContext.Items.Remove(name);
    }

    public override ClaimsPrincipal User => this.HttpContext.User;

    public override CancellationToken RequestAborted => this.HttpContext.RequestAborted;

    public override bool HasActiveContext() => this.httpContextAccessor.HttpContext != null;

    private HttpContext HttpContext => this.httpContextAccessor.HttpContext.Ensure();

    public HttpCallContextAccessor(IHttpContextAccessor httpContextAccessor)
    {
        this.httpContextAccessor = httpContextAccessor;
    }
}
