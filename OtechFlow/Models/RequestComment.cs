namespace OtechFlow.Models;

public class RequestComment
{
    public int Id { get; set; }
    public int WorkflowRequestId { get; set; }
    public int UserId { get; set; }
    public string CommentText { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public bool IsInternal { get; set; }

    public WorkflowRequest WorkflowRequest { get; set; } = null!;
    public AppUser User { get; set; } = null!;
}
