namespace OtechFlow.Models;

public class AppUser
{
    public int Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public int? DepartmentId { get; set; }
    public bool IsActive { get; set; } = true;

    public Department? Department { get; set; }
    public ICollection<WorkflowRequest> SubmittedRequests { get; set; } = [];
    public ICollection<WorkflowRequest> AssignedRequests { get; set; } = [];
    public ICollection<ApprovalAction> ApprovalActions { get; set; } = [];
    public ICollection<RequestComment> Comments { get; set; } = [];

    public string FullName => $"{FirstName} {LastName}";
}

public static class UserRoles
{
    public const string Admin = "Admin";
    public const string DepartmentManager = "DepartmentManager";
    public const string Approver = "Approver";
    public const string Requester = "Requester";
}
