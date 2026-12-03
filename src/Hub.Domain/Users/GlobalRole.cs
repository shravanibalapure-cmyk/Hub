namespace Hub.Domain.Users;

/// <summary>Application-wide role. Per-incident roles (Commander, ...) are separate.</summary>
public enum GlobalRole
{
    Admin,
    Member,
    Viewer,
}
