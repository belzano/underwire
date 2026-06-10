// -----------------------------------------------------------------
// Underwire 2026.
// -----------------------------------------------------------------
namespace Underwire.Authentication;

using Microsoft.Extensions.Logging;
using System.Security.Claims;
using Underwire.Authentication.Configuration;
using Underwire.Core.Configuration;
using Underwire.Core.Jwt;
using Underwire.Server.Configuration;

public class BearerTokenService : IBearerTokenService
{
    private readonly ILogger<BearerTokenService> logger;

    private readonly IConfigurationProvider<BearerCredentialsConfiguration> configurationProvider;

    public BearerTokenService(
        ILogger<BearerTokenService> logger,
        IConfigurationProvider<BearerCredentialsConfiguration> configurationProvider)
    {
        this.logger = logger;
        this.configurationProvider = configurationProvider;
    }

    public JwtClaims CreateClaims(ClaimsIdentity claimsIdentity)
    {
        BearerCredentialsConfiguration? config = this.configurationProvider.Config;
        if (config is null)
            throw new InvalidConfigurationException("Token creation not available.");

        ClaimsWrapper wrapper = new ClaimsWrapper(claimsIdentity.Claims.ToList());
        return new JwtClaims
        {
            AuthorizedParty = claimsIdentity.AuthenticationType,
            Issuer = wrapper.Issuer,
            Subject = wrapper.Get(ClaimTypes.NameIdentifier),
            Expiration = DateTime.UtcNow.Add(config.TokenTTL),
            Role = wrapper.Role ?? string.Empty,
            Country = wrapper.Country,
            Currency = wrapper.Currency,
        };
    }

    public string CreateBearerToken(ClaimsIdentity claimsIdentity)
    {
        JwtClaims claims = this.CreateClaims(claimsIdentity);

        BearerCredentialsConfiguration? config = this.configurationProvider.Config;
        if (config is null)
            throw new InvalidConfigurationException("Token creation not available.");

        string authToken = JwtHelper.CreateToken(claims, config.JwtSecret);
        return authToken;
    }
}
