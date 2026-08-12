namespace OtechFlow.Models;

public class ApprovalAction
{
    public int Id { get; set; }
    public int WorkflowRequestId { get; set; }
    public int ActionByUserId { get; set; }
    public string ActionType { get; set; } = string.Empty;
    public string? Comments { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public WorkflowRequest WorkflowRequest { get; set; } = null!;
    public AppUser ActionBy { get; set; } = null!;
}

public static class ActionTypes
{
    public const string Submitted = "Submitted";
    public const string Approved = "Approved";
    public const string Rejected = "Rejected";
    public const string NeedsMoreInfo = "Needs More Information";
    public const string Assigned = "Assigned";
    public const string Completed = "Completed";
    public const string Cancelled = "Cancelled";
}
