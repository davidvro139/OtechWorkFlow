using Microsoft.EntityFrameworkCore;
using OtechFlow.Data;
using OtechFlow.Models;

namespace OtechFlow.Services;

public class RequestService
{
    private readonly AppDbContext _db;

    public RequestService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<List<WorkflowRequest>> GetMyRequestsAsync(int userId)
    {
        return await _db.WorkflowRequests
            .Include(r => r.RequestType)
            .Include(r => r.Department)
            .Include(r => r.AssignedTo)
            .Where(r => r.SubmittedByUserId == userId)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();
    }

    public async Task<WorkflowRequest?> GetRequestByIdAsync(int id)
    {
        return await _db.WorkflowRequests
            .Include(r => r.RequestType)
            .Include(r => r.Department)
            .Include(r => r.SubmittedBy)
            .Include(r => r.AssignedTo)
            .Include(r => r.ApprovalActions.OrderByDescending(a => a.CreatedAt))
                .ThenInclude(a => a.ActionBy)
            .Include(r => r.Comments.OrderBy(c => c.CreatedAt))
                .ThenInclude(c => c.User)
            .Include(r => r.AuditLogs.OrderByDescending(a => a.CreatedAt))
                .ThenInclude(a => a.User)
            .FirstOrDefaultAsync(r => r.Id == id);
    }

    public async Task<List<RequestType>> GetActiveRequestTypesAsync()
    {
        return await _db.RequestTypes
            .Where(rt => rt.IsActive)
            .OrderBy(rt => rt.Name)
            .ToListAsync();
    }

    public async Task<List<Department>> GetActiveDepartmentsAsync()
    {
        return await _db.Departments
            .Where(d => d.IsActive)
            .OrderBy(d => d.Name)
            .ToListAsync();
    }

    public async Task<WorkflowRequest> CreateRequestAsync(WorkflowRequest request, int submittedByUserId)
    {
        var requestType = await _db.RequestTypes.FindAsync(request.RequestTypeId);

        request.SubmittedByUserId = submittedByUserId;
        request.CurrentStatus = RequestStatus.Submitted;
        request.CreatedAt = DateTime.UtcNow;
        request.RequestNumber = await GenerateRequestNumberAsync();

        if (requestType?.EstimatedDaysToComplete > 0)
            request.DueDate = DateTime.UtcNow.AddDays(requestType.EstimatedDaysToComplete);

        _db.WorkflowRequests.Add(request);
        await _db.SaveChangesAsync();

        _db.ApprovalActions.Add(new ApprovalAction
        {
            WorkflowRequestId = request.Id,
            ActionByUserId = submittedByUserId,
            ActionType = ActionTypes.Submitted,
            CreatedAt = DateTime.UtcNow
        });

        _db.AuditLogs.Add(new AuditLog
        {
            WorkflowRequestId = request.Id,
            UserId = submittedByUserId,
            EventType = "StatusChanged",
            OldValue = RequestStatus.Draft,
            NewValue = RequestStatus.Submitted,
            CreatedAt = DateTime.UtcNow
        });

        await _db.SaveChangesAsync();
        return request;
    }

    private async Task<string> GenerateRequestNumberAsync()
    {
        var year = DateTime.UtcNow.Year;
        var count = await _db.WorkflowRequests.CountAsync(r => r.CreatedAt.Year == year);
        return $"REQ-{year}-{(count + 1):D3}";
    }
}
