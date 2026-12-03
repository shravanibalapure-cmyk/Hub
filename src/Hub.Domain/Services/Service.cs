namespace Hub.Domain.Services;

/// <summary>A catalog entry (e.g. "Payments API"). Deactivated, never deleted: incidents reference it.</summary>
public class Service
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public Guid? OwnerUserId { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAtUtc { get; set; }
}
