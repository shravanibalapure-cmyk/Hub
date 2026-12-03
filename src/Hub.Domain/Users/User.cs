using Microsoft.AspNetCore.Identity;

namespace Hub.Domain.Users;

/// <summary>An account. Users are deactivated, never deleted (they are referenced by incidents).</summary>
public class User : IdentityUser<Guid>
{
    public string DisplayName { get; set; } = string.Empty;
    public GlobalRole GlobalRole { get; set; } = GlobalRole.Member;
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAtUtc { get; set; }
}
