namespace OtechFlow.Models;

public class RequestType
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int? DefaultDepartmentId { get; set; }
    public int EstimatedDaysToComplete { get; set; } = 5;
    public bool IsActive { get; set; } = true;

    public Department? DefaultDepartment { get; set; }
    public ICollection<WorkflowRequest> Requests { get; set; } = [];
    public ICollection<WorkflowStep> Steps { get; set; } = [];
}
