namespace OtechFlow.Models;

public class AuditLog
{
    public int Id { get; set; }
    public int WorkflowRequestId { get; set; }
    public int? UserId { get; set; }
    public string EventType { get; set; } = string.Empty;
    public string? OldValue { get; set; }
    public string? NewValue { get; set; }
    public string? Notes { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public WorkflowRequest WorkflowRequest { get; set; } = null!;
    public AppUser? User { get; set; }
}
