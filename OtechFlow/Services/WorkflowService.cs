using Microsoft.EntityFrameworkCore;
using OtechFlow.Data;
using OtechFlow.Models;

namespace OtechFlow.Services;

public class WorkflowService
{
    private readonly AppDbContext _db;

    public WorkflowService(AppDbContext db)
    {
        _db = db;
    }

    // Returns requests that need action from the current user's role
    public async Task<List<WorkflowRequest>> GetApprovalQueueAsync(string role, int userId)
    {
        // Load into memory first — avoids EF Core 9 translation issues with
        // local-array Contains() and nullable int comparisons on string columns.
        var all = await _db.WorkflowRequests
            .Include(r => r.RequestType)
            .Include(r => r.Department)
            .Include(r => r.SubmittedBy)
            .Include(r => r.AssignedTo)
            .OrderBy(r => r.CreatedAt)
            .ToListAsync();

        var actionable = new HashSet<string>
        {
            RequestStatus.Submitted,
            RequestStatus.UnderReview,
            RequestStatus.NeedsMoreInfo,
            RequestStatus.Approved,
            RequestStatus.InProgress
        };

        return all
            .Where(r => actionable.Contains(r.CurrentStatus))
            .Where(r => role == UserRoles.Admin
                     || r.AssignedToUserId == null
                     || r.AssignedToUserId == userId)
            .OrderBy(r => r.Priority switch
            {
                RequestPriority.Urgent => 0,
                RequestPriority.High   => 1,
                RequestPriority.Normal => 2,
                _                      => 3
            })
            .ThenBy(r => r.CreatedAt)
            .ToList();
    }

    public async Task<List<WorkflowRequest>> GetAllRequestsAsync(string? statusFilter = null, int? departmentFilter = null)
    {
        var all = await _db.WorkflowRequests
            .Include(r => r.RequestType)
            .Include(r => r.Department)
            .Include(r => r.SubmittedBy)
            .Include(r => r.AssignedTo)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();

        return all
            .Where(r => string.IsNullOrEmpty(statusFilter) || r.CurrentStatus == statusFilter)
            .Where(r => !departmentFilter.HasValue || r.DepartmentId == departmentFilter.Value)
            .ToList();
    }

    public async Task<List<AppUser>> GetApproversAsync()
    {
        return await _db.Users
            .Where(u => u.IsActive && (u.Role == UserRoles.Approver
                                    || u.Role == UserRoles.DepartmentManager
                                    || u.Role == UserRoles.Admin))
            .Include(u => u.Department)
            .OrderBy(u => u.LastName)
            .ToListAsync();
    }

    // Returns the action types the current role can take given the request's current status
    public static List<string> GetAvailableActions(string currentStatus, string role)
    {
        if (role == UserRoles.Requester) return [];

        return currentStatus switch
        {
            RequestStatus.Submitted =>
            [
                ActionTypes.Assigned,
                ActionTypes.Approved,
                ActionTypes.Rejected,
                ActionTypes.NeedsMoreInfo
            ],
            RequestStatus.UnderReview =>
            [
                ActionTypes.Approved,
                ActionTypes.Rejected,
                ActionTypes.NeedsMoreInfo
            ],
            RequestStatus.NeedsMoreInfo =>
            [
                ActionTypes.Approved,
                ActionTypes.Rejected,
                ActionTypes.Assigned
            ],
            RequestStatus.Approved =>
            [
                ActionTypes.Completed,
                ActionTypes.Cancelled
            ],
            RequestStatus.InProgress =>
            [
                ActionTypes.Completed,
                ActionTypes.Cancelled
            ],
            _ => []
        };
    }

    public async Task<(bool success, string message)> TakeActionAsync(
        int requestId, string actionType, int byUserId, string? comments, int? assignToUserId = null)
    {
        var request = await _db.WorkflowRequests.FindAsync(requestId);
        if (request is null) return (false, "Request not found.");

        var oldStatus = request.CurrentStatus;
        var newStatus = ResolveNewStatus(request.CurrentStatus, actionType, assignToUserId);

        if (newStatus is null)
            return (false, $"Action '{actionType}' is not valid for status '{request.CurrentStatus}'.");

        request.CurrentStatus = newStatus;
        request.UpdatedAt = DateTime.UtcNow;

        if (actionType == ActionTypes.Assigned && assignToUserId.HasValue)
            request.AssignedToUserId = assignToUserId.Value;

        if (actionType == ActionTypes.Completed)
            request.CompletedAt = DateTime.UtcNow;

        _db.ApprovalActions.Add(new ApprovalAction
        {
            WorkflowRequestId = requestId,
            ActionByUserId = byUserId,
            ActionType = actionType,
            Comments = comments,
            CreatedAt = DateTime.UtcNow
        });

        if (oldStatus != newStatus)
        {
            _db.AuditLogs.Add(new AuditLog
            {
                WorkflowRequestId = requestId,
                UserId = byUserId,
                EventType = "StatusChanged",
                OldValue = oldStatus,
                NewValue = newStatus,
                Notes = comments,
                CreatedAt = DateTime.UtcNow
            });
        }

        await _db.SaveChangesAsync();
        return (true, "Action recorded successfully.");
    }

    private static string? ResolveNewStatus(string currentStatus, string actionType, int? assignToUserId)
    {
        return (currentStatus, actionType) switch
        {
            (RequestStatus.Submitted, ActionTypes.Assigned) =>
                assignToUserId.HasValue ? RequestStatus.UnderReview : null,

            (RequestStatus.Submitted, ActionTypes.Approved) => RequestStatus.Approved,
            (RequestStatus.Submitted, ActionTypes.Rejected) => RequestStatus.Rejected,
            (RequestStatus.Submitted, ActionTypes.NeedsMoreInfo) => RequestStatus.NeedsMoreInfo,

            (RequestStatus.UnderReview, ActionTypes.Approved) => RequestStatus.Approved,
            (RequestStatus.UnderReview, ActionTypes.Rejected) => RequestStatus.Rejected,
            (RequestStatus.UnderReview, ActionTypes.NeedsMoreInfo) => RequestStatus.NeedsMoreInfo,

            (RequestStatus.NeedsMoreInfo, ActionTypes.Assigned) =>
                assignToUserId.HasValue ? RequestStatus.UnderReview : null,
            (RequestStatus.NeedsMoreInfo, ActionTypes.Approved) => RequestStatus.Approved,
            (RequestStatus.NeedsMoreInfo, ActionTypes.Rejected) => RequestStatus.Rejected,

            (RequestStatus.Approved, ActionTypes.Completed) => RequestStatus.Completed,
            (RequestStatus.Approved, ActionTypes.Cancelled) => RequestStatus.Cancelled,

            (RequestStatus.InProgress, ActionTypes.Completed) => RequestStatus.Completed,
            (RequestStatus.InProgress, ActionTypes.Cancelled) => RequestStatus.Cancelled,

            _ => null
        };
    }
}
