namespace Hub.Domain.Incidents;

public enum ActionItemStatus { Open, InProgress, Done }

public class ActionItem
{
    public Guid Id { get; set; }
    public Guid IncidentId { get; set; }
    public string Title { get; set; } = string.Empty;
    public Guid? AssigneeUserId { get; set; }
    public DateTime? DueAtUtc { get; set; }
    public ActionItemStatus Status { get; set; } = ActionItemStatus.Open;
    public DateTime CreatedAtUtc { get; set; }
    public DateTime? CompletedAtUtc { get; set; }
}
