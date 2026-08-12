namespace OtechFlow.Models;

public class Department
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;

    public ICollection<AppUser> Users { get; set; } = [];
    public ICollection<WorkflowRequest> Requests { get; set; } = [];
    public ICollection<RequestType> RequestTypes { get; set; } = [];
}
