# OtechFlow — Power BI Reporting Guide

This guide explains how to connect Power BI Desktop to the OtechFlow MySQL database and use the pre-built reporting views to build operational dashboards.

---

## Database Connection Details

| Setting | Value |
|---|---|
| Server | localhost |
| Port | 3306 |
| Database | otechflow |
| Username | root *(use a read-only account in production)* |

---

## Connecting Power BI to MySQL

### Step 1 — Install the MySQL ODBC Connector
Download and install the **MySQL Connector/ODBC** from the MySQL website. Power BI uses this to communicate with MySQL.

### Step 2 — Open Power BI Desktop
1. Click **Get Data** → **More...**
2. Search for **MySQL database** and select it
3. Click **Connect**

### Step 3 — Enter Connection Details
- **Server:** `localhost`
- **Database:** `otechflow`
- Click **OK**

### Step 4 — Enter Credentials
- Select **Database** authentication
- Enter your MySQL username and password
- Click **Connect**

### Step 5 — Select the Reporting Views
In the Navigator, you will see all tables and views. Select the views you want to use:

| View Name | Purpose |
|---|---|
| `vw_request_summary` | Full request detail — one row per request with all key fields |
| `vw_requests_by_department` | Department rollup — totals, open, completed, overdue, avg days |
| `vw_requests_by_status` | Status breakdown — count per status |
| `vw_approval_bottlenecks` | Approver workload — who has the most pending and oldest requests |

Click **Load** to import the selected views into Power BI.

---

## Reporting Views Reference

### vw_request_summary
The primary reporting view. Use this as the base for most visuals.

| Column | Description |
|---|---|
| RequestId | Unique ID |
| RequestNumber | Human-readable request number (REQ-2025-001) |
| Title | Request title |
| RequestType | Name of the request type |
| Department | Submitting department |
| CurrentStatus | Current workflow status |
| Priority | Low / Normal / High / Urgent |
| SubmittedBy | Full name of submitter |
| AssignedTo | Full name of assigned approver (blank if unassigned) |
| CreatedAt | Date submitted (UTC) |
| DueDate | Target completion date |
| CompletedAt | Actual completion date (null if not done) |
| DaysOpen | Days from creation to completion (or today if still open) |
| IsOverdue | 1 = overdue, 0 = on track |

### vw_requests_by_department
Use for department comparison bar charts or tables.

| Column | Description |
|---|---|
| Department | Department name |
| TotalRequests | All requests |
| OpenRequests | Not completed or cancelled |
| CompletedRequests | Completed requests |
| OverdueRequests | Past due date and not done |
| AverageDaysToComplete | Average days for completed requests |

### vw_requests_by_status
Use for a donut or pie chart showing request distribution by status.

| Column | Description |
|---|---|
| CurrentStatus | Status name |
| TotalRequests | Count of requests in this status |

### vw_approval_bottlenecks
Use to identify approvers with high workloads or stale queues.

| Column | Description |
|---|---|
| AssignedTo | Approver full name |
| Department | Their department |
| PendingCount | Number of open/pending requests |
| OldestPendingDate | Date of the oldest pending request |
| AverageDaysPending | Average age of pending requests |

---

## Suggested Power BI Report Pages

### Page 1 — Operations Overview
- **Card visuals:** Total Open, Pending Approval, Overdue, Completed This Month
- **Bar chart:** Requests by Department (from `vw_requests_by_department`)
- **Donut chart:** Requests by Status (from `vw_requests_by_status`)
- **Slicer:** Date range filter on `CreatedAt`

### Page 2 — Request Detail Table
- **Table visual:** All columns from `vw_request_summary`
- **Slicers:** Department, Status, Priority, Request Type
- **Conditional formatting:** Highlight `IsOverdue = 1` rows in red

### Page 3 — Approval Bottlenecks
- **Table visual:** `vw_approval_bottlenecks` sorted by `PendingCount` descending
- **Bar chart:** Pending count per approver
- **Card visual:** Approver with the highest average days pending

### Page 4 — Trend Analysis
- **Line chart:** Requests submitted per month (use `CreatedAt` from `vw_request_summary`)
- **Clustered bar:** Completed vs. Overdue per department
- **KPI visual:** Average days to complete vs. a target (e.g., 5 days)

---

## Alternative: CSV Export

If direct MySQL connectivity is not available, use the **Export CSV** button on the OtechFlow Reports page:

1. Sign in to OtechFlow as a Department Manager or Admin
2. Go to **Reports**, apply your filters
3. Click **Export CSV**
4. In Power BI Desktop: **Get Data** → **Text/CSV** → select the downloaded file

The CSV includes all columns from the report results and can be refreshed by re-exporting and replacing the file.

---

## Notes for Production

- Create a dedicated **read-only MySQL user** for Power BI rather than using root
- Use **scheduled refresh** in Power BI Service if publishing reports online
- The four reporting views are maintained automatically — they reflect live database data with no manual updates needed
