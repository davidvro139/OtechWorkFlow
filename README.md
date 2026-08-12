# OtechFlow

A workflow request management system — submit requests, route them through an approval process, track status, and report on outcomes. Built with ASP.NET Core Blazor and MySQL.

I built this to understand the implementation side of workflow automation tools rather than just knowing how to configure them. It covers the things those platforms handle under the hood: state machines, role-based routing, audit trails, and the edge cases that come up when real users interact with a multi-step process.

---

## Live Demo

**[https://otechworkflow.onrender.com](https://otechworkflow.onrender.com)**

Hosted on Render (free tier). The first load may take 30–60 seconds if the instance has spun down.

Sign in with any of these accounts — password is `OtechFlow1!` for all of them:

| Role | Email | What you can do |
|---|---|---|
| Admin | admin@otech.edu | Everything — users, departments, request types |
| Dept Manager | manager@otech.edu | Approval queue, all requests, reports + CSV export |
| Approver | approver@otech.edu | Approval queue, take actions on requests |
| Requester | requester@otech.edu | Submit requests, track status, view history |

The demo runs on SQLite with 30 pre-seeded requests across all statuses. Data resets to this state on each redeploy.

---

## Screenshots

![Dashboard](docs/screenshots/dashboard.png)

![Approval Queue](docs/screenshots/approval-queue.png)

![Request Detail](docs/screenshots/request-detail.png)

![All Requests](docs/screenshots/all-request.png)

![Help Documentation](docs/screenshots/help-docs.png)

---

## Features

**Four roles** — Requester, Approver, Department Manager, Admin — each with different views and permissions enforced throughout.

**Requesters** can submit requests (type, department, priority, description), track status, and view the full approval history on each request.

**Approvers** get a priority-sorted queue with overdue indicators. Available actions (Assign, Approve, Reject, Request More Info, Complete) depend on the request's current status. Comments are required on rejections and info requests — enforced, not just suggested.

**Managers** get everything approvers have plus a cross-department All Requests view and a Reports page with volume by status/department, resolution times, and CSV export.

**Admins** can manage users, departments, and request types through the UI without touching the database.

Every request has a full audit trail. There's also built-in user documentation under the Help page with role-specific guides.

---

## Features

### For Requesters
- Submit requests with title, type, department, priority, and description
- Track request status in real time under My Requests
- View approval history and comments on each request

### For Approvers
- Priority-sorted approval queue with overdue indicators
- Actions: Assign, Approve, Reject, Request More Information, Complete
- Required comments on rejections and information requests (enforced)

### For Department Managers
- All approver capabilities
- Cross-department All Requests view with status and department filters
- Reports page: volume by status, by department, resolution times, CSV export

### For Administrators
- All of the above
- User management: create accounts, assign roles, activate/deactivate
- Department management: add, rename, deactivate
- Request type management: configure available request categories

---

## Workflow Lifecycle

```
Draft → Submitted → Under Review → Approved → In Progress → Completed
                          ↘              ↘
                     Needs More Info    Rejected
                           ↗
                  (requester adds info)
```

Any open request can be cancelled by an approver or admin.

---

## Database

Eight tables plus four reporting views:

| Table | Purpose |
|---|---|
| Departments | College departments |
| Users | Accounts with role assignment |
| RequestTypes | Configurable request categories |
| WorkflowRequests | Core request record |
| WorkflowSteps | Step definitions per request type |
| ApprovalActions | Every action taken on a request |
| RequestComments | Threaded comments (internal/external) |
| AuditLogs | Full change history |

Reporting views: `vw_request_summary`, `vw_requests_by_department`, `vw_requests_by_status`, `vw_approval_bottlenecks` — designed for direct Power BI Desktop connection. See [OtechFlow/Docs/PowerBI_Reporting_Guide.md](OtechFlow/Docs/PowerBI_Reporting_Guide.md) for setup.

---

## Tech Stack

- **Frontend/Backend:** ASP.NET Core 10 Blazor (Server-side Interactive rendering)
- **Database:** MySQL via Entity Framework Core 9 (Pomelo provider)
- **Auth:** Cookie authentication with claims-based role enforcement
- **Styling:** Bootstrap 5 + Bootstrap Icons, custom school color scheme
- **Testing:** Playwright + NUnit (34 E2E tests)

---

## Architecture Notes

**Auth is custom, not ASP.NET Identity.** A lightweight `AppUser` model with BCrypt password hashing keeps the schema simple and auditable. Cookie auth with an 8-hour sliding expiration handles sessions.

**Blazor Server was chosen over WebAssembly** because the app is data-intensive and benefits from direct server-side EF Core queries without an API layer. All component state lives on the server.

**The approval workflow is status-machine based.** `WorkflowService.GetAvailableActions()` maps current status × user role to the set of valid next actions. `ResolveNewStatus()` maps action type to the resulting status. This keeps the state transitions explicit and testable.

**EF Core queries load into memory before filtering** on several list endpoints. This trades a small amount of performance for reliability — EF Core 9 has known translation issues with certain local-array `Contains()` patterns on nullable columns against MySQL.

---

## Getting Started

### Prerequisites
- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- MySQL 8+ (or MariaDB 10.6+)

### 1. Configure the database connection

Copy `appsettings.json` and add your connection string:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=localhost;Database=otechflow;User=root;Password=yourpassword;"
}
```

### 2. Run the application

```bash
cd OtechFlow
dotnet run
```

On first launch the app auto-runs EF Core migrations and seeds demo data. No manual migration step needed.

### 3. Sign in with a demo account

| Role | Email | Password |
|---|---|---|
| Admin | admin@otech.edu | OtechFlow1! |
| Dept Manager | manager@otech.edu | OtechFlow1! |
| Approver | approver@otech.edu | OtechFlow1! |
| Requester | requester@otech.edu | OtechFlow1! |

The app runs on **http://localhost:5266** by default.

---

## Running the E2E Tests

The tests use Playwright and require the app to be running.

**1. Start the app** (in a separate terminal):
```bash
cd OtechFlow
dotnet run
```

**2. Install Playwright browsers** (first time only):
```powershell
cd OtechFlow.E2ETests
pwsh bin\Debug\net10.0\playwright.ps1 install
```

**3. Run the tests:**
```bash
cd OtechFlow.E2ETests
dotnet test --settings playwright.runsettings
```

Tests run against Chrome (installed system browser via Playwright's `channel = chrome` setting). 34 tests covering login, navigation, role enforcement, approval flows, and dashboard rendering.

---

## Project Structure

```
OtechWorkFlowMain/
├── OtechFlow/                   # Main application
│   ├── Components/
│   │   ├── Pages/               # Blazor pages (Dashboard, ApprovalQueue, etc.)
│   │   ├── Layout/              # MainLayout, NavMenu, EmptyLayout
│   │   └── Routes.razor         # Auth-aware router with NotAuthorized handler
│   ├── Models/                  # Domain models + status/role/action constants
│   ├── Services/                # WorkflowService, RequestService, ReportingService
│   ├── Auth/                    # OtechAuthStateProvider
│   ├── Data/                    # AppDbContext, SeedData
│   └── Migrations/
└── OtechFlow.E2ETests/          # Playwright + NUnit E2E tests
    ├── Tests/                   # Test classes by feature area
    ├── Helpers/                 # OtechTestBase (shared login, wait helpers)
    └── playwright.runsettings   # Browser configuration
```
