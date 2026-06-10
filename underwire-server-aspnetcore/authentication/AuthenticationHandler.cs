// -----------------------------------------------------------------
// Underwire 2026.
// -----------------------------------------------------------------
namespace Underwire.AspNetCore.Authentication;

using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.Net.Http.Headers;
using System.Net.Http.Headers;
using System.Security.Claims;
using System.Text.Encodings.Web;
using Underwire.Authentication;
using Underwire.Authentication.Models;
using Underwire.Core.CallContext;
using Underwire.Core.Extensions;

public class AuthenticationHandler : AuthenticationHandler<AuthenticationSchemeOptions>
{
    private readonly ICallContextAccessor callContextAccessor;
    private readonly ICredentialsValidatorService authService;

    public AuthenticationHandler(
            IOptionsMonitor<AuthenticationSchemeOptions> options,
            ILoggerFactory logger,
            UrlEncoder encoder,
            ICallContextAccessor callContextAccessor,
            ICredentialsValidatorService authService)
            : base(options, logger, encoder)
    {
        this.callContextAccessor = callContextAccessor;
        this.authService = authService;
    }

    protected override async Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        if (!this.Request.TryGetHeader(HeaderNames.Authorization, out string? authHeader) ||
            string.IsNullOrEmpty(authHeader))
        {
            return AuthenticateResult.NoResult();
        }

        AuthenticationHeaderValue authHeaderValue = AuthenticationHeaderValue.Parse(authHeader);
        if (authHeaderValue.Parameter is null)
        {
            return AuthenticateResult.Fail("Invalid Authorization Header.");
        }

        CredentialsValidationResult result = await this.authService.Authenticate(authHeaderValue.Scheme, authHeaderValue.Parameter);

        switch (result.ResultCode)
        {
            case CredentialsValidationResultCode.Undefined:
                return AuthenticateResult.NoResult();
            case CredentialsValidationResultCode.Success:
                ClaimsPrincipal claimsPrincipal = new ClaimsPrincipal(result.ClaimsIdentity);
                var authTicket = new AuthenticationTicket(claimsPrincipal, authHeaderValue.Scheme);
                this.Logger.LogInformation($"Authentication successful for subject: {claimsPrincipal.Identity.AuthenticationType} {claimsPrincipal.Claims.Select(c => $"{c.Type}:{c.Value}").StringJoin()}");
                return AuthenticateResult.Success(authTicket);
            case CredentialsValidationResultCode.Forbidden:
                return AuthenticateResult.Fail("Forbidden");
            case CredentialsValidationResultCode.NotAuthorized:
                return AuthenticateResult.Fail("Not Authorized");
        }

        return AuthenticateResult.NoResult();
    }
}
