using Microsoft.EntityFrameworkCore;
using OtechFlow.Data;
using OtechFlow.Models;

namespace OtechFlow.Services;

public class DashboardMetrics
{
    public int TotalOpen { get; set; }
    public int PendingApproval { get; set; }
    public int Overdue { get; set; }
    public int CompletedThisMonth { get; set; }
    public double AvgDaysToComplete { get; set; }
    public List<StatusCount> ByStatus { get; set; } = [];
    public List<DepartmentCount> ByDepartment { get; set; } = [];
    public List<WorkflowRequest> RecentActivity { get; set; } = [];
}

public class StatusCount
{
    public string Status { get; set; } = "";
    public int Count { get; set; }
}

public class DepartmentCount
{
    public string Department { get; set; } = "";
    public int Total { get; set; }
    public int Open { get; set; }
    public int Completed { get; set; }
    public int Overdue { get; set; }
}

public class ReportFilter
{
    public DateTime? DateFrom { get; set; }
    public DateTime? DateTo { get; set; }
    public int? DepartmentId { get; set; }
    public int? RequestTypeId { get; set; }
    public string? Status { get; set; }
    public int? AssignedToUserId { get; set; }
}

public class ReportRow
{
    public int Id { get; set; }
    public string RequestNumber { get; set; } = "";
    public string Title { get; set; } = "";
    public string RequestType { get; set; } = "";
    public string Department { get; set; } = "";
    public string CurrentStatus { get; set; } = "";
    public string Priority { get; set; } = "";
    public string SubmittedBy { get; set; } = "";
    public string AssignedTo { get; set; } = "";
    public DateTime CreatedAt { get; set; }
    public DateTime? DueDate { get; set; }
    public DateTime? CompletedAt { get; set; }
    public int DaysOpen { get; set; }
    public bool IsOverdue { get; set; }
}

public class ReportingService
{
    private readonly AppDbContext _db;

    public ReportingService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<DashboardMetrics> GetDashboardMetricsAsync(int? userId = null, string? role = null)
    {
        var now = DateTime.UtcNow;
        var startOfMonth = new DateTime(now.Year, now.Month, 1, 0, 0, 0, DateTimeKind.Utc);

        var closedStatuses = new[] { RequestStatus.Completed, RequestStatus.Cancelled, RequestStatus.Rejected };
        var pendingStatuses = new[] { RequestStatus.Submitted, RequestStatus.UnderReview };

        // Scope to the user's own requests if they are a Requester
        IQueryable<WorkflowRequest> scope = _db.WorkflowRequests;
        if (role == UserRoles.Requester && userId.HasValue)
        {
            var uid = userId.Value; // extract from int? before LINQ — EF Core 9 requirement
            scope = scope.Where(r => r.SubmittedByUserId == uid);
        }

        var all = await scope
            .Include(r => r.Department)
            .Include(r => r.RequestType)
            .Include(r => r.SubmittedBy)
            .Include(r => r.AssignedTo)
            .ToListAsync();

        var open = all.Where(r => !closedStatuses.Contains(r.CurrentStatus)).ToList();

        var completed = all.Where(r => r.CurrentStatus == RequestStatus.Completed).ToList();

        var avgDays = completed.Any(r => r.CompletedAt.HasValue)
            ? completed.Where(r => r.CompletedAt.HasValue)
                       .Average(r => (r.CompletedAt!.Value - r.CreatedAt).TotalDays)
            : 0;

        var byStatus = all
            .GroupBy(r => r.CurrentStatus)
            .Select(g => new StatusCount { Status = g.Key, Count = g.Count() })
            .OrderByDescending(s => s.Count)
            .ToList();

        var byDept = all
            .GroupBy(r => r.Department.Name)
            .Select(g => new DepartmentCount
            {
                Department = g.Key,
                Total = g.Count(),
                Open = g.Count(r => !closedStatuses.Contains(r.CurrentStatus)),
                Completed = g.Count(r => r.CurrentStatus == RequestStatus.Completed),
                Overdue = g.Count(r => r.IsOverdue)
            })
            .OrderByDescending(d => d.Total)
            .ToList();

        var recentActivity = all
            .OrderByDescending(r => r.UpdatedAt ?? r.CreatedAt)
            .Take(8)
            .ToList();

        return new DashboardMetrics
        {
            TotalOpen = open.Count,
            PendingApproval = all.Count(r => pendingStatuses.Contains(r.CurrentStatus)),
            Overdue = all.Count(r => r.IsOverdue),
            CompletedThisMonth = completed.Count(r => r.CompletedAt >= startOfMonth),
            AvgDaysToComplete = Math.Round(avgDays, 1),
            ByStatus = byStatus,
            ByDepartment = byDept,
            RecentActivity = recentActivity
        };
    }

    public async Task<List<ReportRow>> GetReportDataAsync(ReportFilter filter)
    {
        var query = _db.WorkflowRequests
            .Include(r => r.RequestType)
            .Include(r => r.Department)
            .Include(r => r.SubmittedBy)
            .Include(r => r.AssignedTo)
            .AsQueryable();

        if (filter.DateFrom.HasValue)
            query = query.Where(r => r.CreatedAt >= filter.DateFrom.Value.ToUniversalTime());

        if (filter.DateTo.HasValue)
            query = query.Where(r => r.CreatedAt <= filter.DateTo.Value.ToUniversalTime().AddDays(1));

        if (filter.DepartmentId.HasValue)
        {
            var deptId = filter.DepartmentId.Value;
            query = query.Where(r => r.DepartmentId == deptId);
        }

        if (filter.RequestTypeId.HasValue)
        {
            var typeId = filter.RequestTypeId.Value;
            query = query.Where(r => r.RequestTypeId == typeId);
        }

        if (!string.IsNullOrEmpty(filter.Status))
            query = query.Where(r => r.CurrentStatus == filter.Status);

        if (filter.AssignedToUserId.HasValue)
        {
            var assignedId = filter.AssignedToUserId.Value;
            query = query.Where(r => r.AssignedToUserId == assignedId);
        }

        var results = await query.OrderByDescending(r => r.CreatedAt).ToListAsync();

        return results.Select(r => new ReportRow
        {
            Id = r.Id,
            RequestNumber = r.RequestNumber,
            Title = r.Title,
            RequestType = r.RequestType.Name,
            Department = r.Department.Name,
            CurrentStatus = r.CurrentStatus,
            Priority = r.Priority,
            SubmittedBy = r.SubmittedBy.FullName,
            AssignedTo = r.AssignedTo?.FullName ?? "",
            CreatedAt = r.CreatedAt,
            DueDate = r.DueDate,
            CompletedAt = r.CompletedAt,
            DaysOpen = r.DaysOpen,
            IsOverdue = r.IsOverdue
        }).ToList();
    }
}
