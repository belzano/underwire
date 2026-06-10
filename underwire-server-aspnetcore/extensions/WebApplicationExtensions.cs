// -----------------------------------------------------------------
// Underwire 2026.
// -----------------------------------------------------------------
namespace Underwire.Core;

using Microsoft.AspNetCore.Builder;
using Underwire.Server.CallContext;
using Underwire.Server.Configuration;
using Underwire.Server.Exceptions;

public static class WebApplicationExtensions
{
    public static WebApplication AddMiddlewarePipeline(this WebApplication app, ApplicationInitConfig initConfig)
    {
        //app.UseCustomRequestLogger();

        app.UseMiddleware<CallContextMiddleware>();
        app.UseMiddleware<ExceptionHandlingMiddleware>();

        return app;
    }

    public static WebApplication AddHealthcheckEndpoints(this WebApplication app, ApplicationInitConfig initConfig)
    {
        app.MapGet("/",
                    () => "Ok")
            .WithDisplayName("Minimal.Healthcheck");

        app.MapGet("/healthcheck",
                    () => "Ok")
            .WithDisplayName("Minimal.Healthcheck");

        return app;
    }

    public static WebApplication AddMaintenanceEndpoints(this WebApplication app, ApplicationInitConfig initConfig)
    {
        //var executeShell = (string cmd) => $">{cmd}\n{ConsoleCommandHelper.Execute(cmd)}";
        //app.MapPost("/exec/df-h", () => executeShell("df -h"))
        //    .RequireAuthorization(new MaintainerAuthorization())
        //    .WithDisplayName("Minimal.Exec-df-h");

        //app.MapPost("/exec/ls-tmp", () => executeShell("ls -lart /tmp"))
        //    .RequireAuthorization(new MaintainerAuthorization())
        //    .WithDisplayName("Minimal.Exec-ls-tmp");
        return app;
    }

    //sealed class MaintainerAuthorization : IAuthorizeData
    //{
    //    public static string? Policy { get => null; set { } }
    //    public string? Roles { get => Role.Admin.ToString(); set { } }
    //    public static string? AuthenticationSchemes { get => null; set { } }
    //}
}
