// -----------------------------------------------------------------
// Underwire 2026.
// -----------------------------------------------------------------
namespace Underwire.Authentication;

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System;
using System.Threading.Tasks;
using Underwire.Authentication.Models;

public class CredentialsValidatorService : ICredentialsValidatorService
{
    private readonly ILogger logger;
    private readonly IServiceProvider serviceProvider;

    public CredentialsValidatorService(
        ILogger<CredentialsValidatorService> logger,
        IServiceProvider serviceProvider)
    {
        this.logger = logger;
        this.serviceProvider = serviceProvider;
    }

    public async Task<CredentialsValidationResult> Authenticate(string authorization)
    {
        if (string.IsNullOrEmpty(authorization))
            return new CredentialsValidationResult { ResultCode = CredentialsValidationResultCode.NotAuthorized };

        string[] authorizationParts = authorization.Split(' ');
        if (authorizationParts.Length != 2)
            return new CredentialsValidationResult { ResultCode = CredentialsValidationResultCode.NotAuthorized };

        string scheme = authorizationParts[0];
        string credentials = authorizationParts[1];

        CredentialsValidationRequest validationParams = new CredentialsValidationRequest
        {
            Credentials = credentials,
        };
        return await this.Authenticate(scheme, validationParams);
    }

    public async Task<CredentialsValidationResult> Authenticate(string scheme, string token)
    {
        CredentialsValidationRequest validationParams = new CredentialsValidationRequest
        {
            Credentials = token,
        };
        return await this.Authenticate(scheme, validationParams);
    }

    public async Task<CredentialsValidationResult> Authenticate(string scheme, CredentialsValidationRequest request)
    {
        ICredentialsValidator? validator = this.serviceProvider.GetKeyedService<ICredentialsValidator>(scheme);
        if (validator is null)
        {
            return new CredentialsValidationResult { ResultCode = CredentialsValidationResultCode.NotAuthorized };
        }

        CredentialsValidationResult authResult = await validator.Authenticate(request);
        return authResult;
    }

}
