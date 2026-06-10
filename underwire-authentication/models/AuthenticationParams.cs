// -----------------------------------------------------------------
// Underwire 2026.
// -----------------------------------------------------------------

namespace Underwire.Authentication.Models;

public class AuthenticationParams
{
    public required string PlatformId { get; set; }
    public required string DisplayName { get; set; }
    public string? AvatarUrl { get; set; }
};

public class AuthenticationRecordDetails
{
    public required string UserId { get; set; }
    public DateTime CreationDate { get; set; }
    public DateTime LastModificationDate { get; set; }
};
