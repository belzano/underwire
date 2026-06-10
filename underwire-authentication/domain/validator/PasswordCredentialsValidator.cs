// -----------------------------------------------------------------
// Underwire 2026.
// -----------------------------------------------------------------
namespace Underwire.Authentication;

using Microsoft.Extensions.Logging;
using System.Security.Claims;
using System.Text;
using Underwire.Authentication.Configuration;
using Underwire.Authentication.Models;
using Underwire.Core.Configuration;
using Underwire.Core.Extensions;

public class PasswordCredentialsValidator : ICredentialsValidator
{
    private readonly ILogger logger;
    private readonly IConfigurationProvider<PasswordCredentialsConfiguration> configurationProvider;

    public PasswordCredentialsValidator(
        ILogger<PasswordCredentialsValidator> logger,
        IConfigurationProvider<PasswordCredentialsConfiguration> configurationProvider)
    {
        this.logger = logger;
        this.configurationProvider = configurationProvider;
    }

    public async Task<CredentialsValidationResult> Authenticate(CredentialsValidationRequest validationParams)
    {
        string credentials = validationParams.Credentials;

        PasswordCredentialsConfiguration? config = this.configurationProvider.Config;
        if (config is null)
            return new CredentialsValidationResult { ResultCode = CredentialsValidationResultCode.NotAuthorized };

        (string username, string password) = this.ExtractUsernamePassword(credentials);
        if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            return new CredentialsValidationResult { ResultCode = CredentialsValidationResultCode.NotAuthorized };

        return await this.Authenticate(username, password);
    }

    private (string, string) ExtractUsernamePassword(string authHeaderParameter)
    {
        try
        {
            byte[] credentialBytes = Convert.FromBase64String(authHeaderParameter);
            string[] credentials = Encoding.UTF8.GetString(credentialBytes).Split(':', 2);
            if (credentials.Length != 2)
                return (string.Empty, string.Empty);
            string? username = credentials.ElementAt(0);
            string? password = credentials.ElementAt(1);
            return (username, password);
        }
        catch
        {
            this.logger.LogInformation($"Not valid base64 in auth header");
        }

        string[] tokens = authHeaderParameter.Split('|');
        if (tokens.Length == 2)
        {
            return (tokens[0], tokens[1]);
        }

        return (string.Empty, string.Empty);
    }

    private async Task<CredentialsValidationResult> Authenticate(string username, string password)
    {
        PasswordCredentialsConfiguration? config = this.configurationProvider.Config;
        if (config is null)
            return new CredentialsValidationResult { ResultCode = CredentialsValidationResultCode.NotAuthorized };

        if (config.PasswordAuthenticationEntries is null ||
            !config.PasswordAuthenticationEntries.TryGetValue(username, out PasswordAuthenticationEntry? entry))
            return new CredentialsValidationResult { ResultCode = CredentialsValidationResultCode.NotAuthorized };

        if (!entry.Passwords.Contains(password))
            return new CredentialsValidationResult { ResultCode = CredentialsValidationResultCode.NotAuthorized };

        return new CredentialsValidationResult
        {
            ResultCode = CredentialsValidationResultCode.Success,
            ClaimsIdentity = new ClaimsIdentity(new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, ""),
                new Claim(ClaimTypes.Name, username),
                new Claim(ClaimTypes.Role, entry.Roles.StringJoin())
            }, "password"),
        };
    }
}
