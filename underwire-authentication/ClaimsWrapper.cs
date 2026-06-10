// -----------------------------------------------------------------
// Underwire 2026.
// -----------------------------------------------------------------

namespace Underwire.Authentication;

using System.Security.Claims;

public class ClaimsWrapper
{
    private List<Claim> Claims { get; }

    public ClaimsWrapper()
    {
        this.Claims = new List<Claim>();
    }

    public ClaimsWrapper(List<Claim> claims)
    {
        this.Claims = claims;
    }

    // --------------------------------------------------------------

    public ClaimsWrapper With(string key, string value)
    {
        this.Claims.Add(new Claim(key, value));
        return this;
    }

    public string? Get(string key) => this.Claims.FirstOrDefault(c => c.Type == key)?.Value;

    // --------------------------------------------------------------

    public ClaimsWrapper WithUserId(string value) => this.With(ClaimTypes.NameIdentifier, value);
    public string? UserId => this.Get(ClaimTypes.NameIdentifier);

    public ClaimsWrapper WithUsername(string value) => this.With(ClaimTypes.Name, value);
    public string? Username => this.Get(ClaimTypes.Name);

    public ClaimsWrapper WithIssuer(string value) => this.With("Issuer", value);
    public string? Issuer => this.Get("Issuer");

    public ClaimsWrapper WithAuthorizedParty(string value) => this.With("AuthorizedParty", value);
    public string? AuthorizedParty => this.Get("AuthorizedParty");

    //public ClaimsWrapper WithPlatform(string value) => this.With("Platform", value);
    //public string? Platform => this.claimsPrincipal.FindFirst("Platform")?.Value;

    public ClaimsWrapper WithRole(string value) => this.With(ClaimTypes.Role, value);
    public string? Role => this.Get(ClaimTypes.Role);

    public ClaimsWrapper WithCountry(string value) => this.With(ClaimTypes.Country, value);
    public string? Country => this.Get(ClaimTypes.Country);

    public ClaimsWrapper WithCurrency(string value) => this.With("Currency", value);
    public string? Currency => this.Get("Currency");
}
