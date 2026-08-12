# OtechFlow — Administrator Guide

This guide covers system configuration and administration tasks for the Admin role.

---

## Admin Access

Sign in with an Admin account (e.g., `admin@otech.edu`). The left navigation shows an **Administration** section with three management areas: Request Types, Departments, and Users.

---

## Managing Departments

Departments are the organizational units that requests are submitted from and routed to.

**To add a department:**
1. Go to **Admin → Departments**
2. Click **Add Department**
3. Enter the department name
4. Click **Save**

**To deactivate a department:**
- Toggle the **Active** switch — inactive departments are hidden from request submission dropdowns but existing requests are preserved

**Built-in departments:**
- Information Technology
- Enrollment Services
- Academic Affairs
- Finance & Operations

---

## Managing Request Types

Request types define the categories of work the system handles, including estimated completion time and the default responsible department.

**To add a request type:**
1. Go to **Admin → Request Types**
2. Click **Add Request Type**
3. Fill in:
   - **Name** — short label shown in dropdowns (e.g., "Software Access Request")
   - **Description** — brief explanation shown to requesters
   - **Default Department** — which department typically handles this type
   - **Estimated Days to Complete** — used to calculate the automatic due date
4. Click **Save**

**Workflow steps** can be added to each request type to define the approval sequence. Each step has:
- **Step Name** — displayed in the approval history (e.g., "Initial Review")
- **Step Order** — the sequence number (1, 2, 3...)
- **Assigned Role** — which role handles this step
- **Required Action** — what the assignee must do (Review, Approve, Complete)
- **Is Final Step** — marks the step that closes the request

**Built-in request types:**
| Type | Est. Days | Default Dept |
|---|---|---|
| Software Access Request | 3 | Information Technology |
| Student System Update | 5 | Enrollment Services |
| Report Request | 7 | Information Technology |
| Process Improvement Request | 14 | Academic Affairs |
| Form Automation Request | 10 | Information Technology |
| Equipment & Lab Support | 5 | Information Technology |

---

## Managing Users

**To add a user:**
1. Go to **Admin → Users**
2. Click **Add User**
3. Fill in first name, last name, email, role, and department
4. A temporary password is set — the user should change it on first login

**Roles and what they can do:**

| Role | Submit | Approval Queue | All Requests | Reports | Admin Panel |
|---|---|---|---|---|---|
| Requester | Yes | No | No | No | No |
| Approver | Yes | Yes | No | No | No |
| Department Manager | Yes | Yes | Yes | Yes | No |
| Admin | Yes | Yes | Yes | Yes | Yes |

**To deactivate a user:**
- Toggle the **Active** switch — the user can no longer sign in but their request history is preserved

**To change a user's role or department:**
- Edit the user and update the Role or Department field

---

## System Configuration

### Connection String

The database connection is configured in `appsettings.json`:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=localhost;Port=3306;Database=otechflow;User=root;Password=YOUR_PASSWORD;"
}
```

Change `Password` to match your MySQL instance. For production use a dedicated database account with least-privilege access.

### Seed Data

On first startup, the application automatically creates:
- 4 departments
- 8 demo users (all roles)
- 6 request types with workflow steps
- 30 sample requests with realistic approval history, comments, and audit logs

To reset seed data: delete all rows from `WorkflowRequests`, `ApprovalActions`, `RequestComments`, and `AuditLogs` in MySQL, then restart the application.

### Database Migrations

To apply a new migration after updating models:
```bash
dotnet ef migrations add MigrationName
dotnet ef database update
```

The application also runs `db.Database.Migrate()` on startup, so migrations apply automatically when the app restarts.

---

## Reporting Views

Four MySQL views are pre-built for Power BI and external reporting tools:

| View | Purpose |
|---|---|
| `vw_request_summary` | Full detail — one row per request |
| `vw_requests_by_department` | Department rollup with totals and averages |
| `vw_requests_by_status` | Count per status |
| `vw_approval_bottlenecks` | Approver workload and queue age |

See [PowerBI_Reporting_Guide.md](PowerBI_Reporting_Guide.md) for connection instructions.

---

## Backup Recommendations

- Back up the `otechflow` MySQL database regularly using `mysqldump`
- Store backups off-server or in cloud storage
- Test restore procedures periodically

```bash
# Example backup command
mysqldump -u root -p otechflow > otechflow_backup_$(date +%Y%m%d).sql
```

---

## Troubleshooting

**App won't start / database error**
- Verify MySQL is running: `net start MySQL80` (Windows) or `sudo systemctl start mysql` (Linux)
- Check the connection string in `appsettings.json`
- Check MySQL user has full access to the `otechflow` database

**Seed data not loading**
- If the `Departments` table is empty, seed data will run on next startup
- If requests are missing but departments exist, delete all rows from `WorkflowRequests` and restart

**Migration conflicts**
- Run `dotnet ef database update` manually to apply any pending migrations
- If migrations are out of sync, `dotnet ef database drop --force` resets everything (data loss — dev only)
