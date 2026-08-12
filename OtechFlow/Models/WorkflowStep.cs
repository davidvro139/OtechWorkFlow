namespace OtechFlow.Models;

public class WorkflowStep
{
    public int Id { get; set; }
    public int RequestTypeId { get; set; }
    public string StepName { get; set; } = string.Empty;
    public int StepOrder { get; set; }
    public string AssignedRole { get; set; } = string.Empty;
    public string RequiredAction { get; set; } = string.Empty;
    public bool IsFinalStep { get; set; }

    public RequestType RequestType { get; set; } = null!;
}
