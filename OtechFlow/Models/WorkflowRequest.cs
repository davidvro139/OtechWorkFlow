namespace OtechFlow.Models;

public class WorkflowRequest
{
    public int Id { get; set; }
    public string RequestNumber { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int RequestTypeId { get; set; }
    public int DepartmentId { get; set; }
    public int SubmittedByUserId { get; set; }
    public int? AssignedToUserId { get; set; }
    public string CurrentStatus { get; set; } = RequestStatus.Draft;
    public string Priority { get; set; } = RequestPriority.Normal;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
    public DateTime? DueDate { get; set; }
    public DateTime? CompletedAt { get; set; }

    public RequestType RequestType { get; set; } = null!;
    public Department Department { get; set; } = null!;
    public AppUser SubmittedBy { get; set; } = null!;
    public AppUser? AssignedTo { get; set; }
    public ICollection<ApprovalAction> ApprovalActions { get; set; } = [];
    public ICollection<RequestComment> Comments { get; set; } = [];
    public ICollection<AuditLog> AuditLogs { get; set; } = [];

    public bool IsOverdue => DueDate.HasValue && DueDate.Value < DateTime.UtcNow
        && CurrentStatus != RequestStatus.Completed && CurrentStatus != RequestStatus.Cancelled;

    public int DaysOpen => (int)(DateTime.UtcNow - CreatedAt).TotalDays;
}

public static class RequestStatus
{
    public const string Draft = "Draft";
    public const string Submitted = "Submitted";
    public const string UnderReview = "Under Review";
    public const string NeedsMoreInfo = "Needs More Information";
    public const string Approved = "Approved";
    public const string Rejected = "Rejected";
    public const string InProgress = "In Progress";
    public const string Completed = "Completed";
    public const string Cancelled = "Cancelled";

    public static readonly string[] All =
    [
        Draft, Submitted, UnderReview, NeedsMoreInfo,
        Approved, Rejected, InProgress, Completed, Cancelled
    ];
}

public static class RequestPriority
{
    public const string Low = "Low";
    public const string Normal = "Normal";
    public const string High = "High";
    public const string Urgent = "Urgent";

    public static readonly string[] All = [Low, Normal, High, Urgent];
}
