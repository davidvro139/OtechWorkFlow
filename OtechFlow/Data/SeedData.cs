using OtechFlow.Models;
using Microsoft.EntityFrameworkCore;

namespace OtechFlow.Data;

public static class SeedData
{
    public static async Task SeedAsync(AppDbContext db)
    {
        if (!db.Departments.Any())
            await SeedReferenceDataAsync(db);

        if (db.WorkflowRequests.Count() < 25)
            await SeedRequestsAsync(db);
    }

    private static async Task SeedReferenceDataAsync(AppDbContext db)
    {
        // ── Departments — reflects Ogden Weber Technical College structure ────
        var departments = new List<Department>
        {
            new() { Name = "Information Technology" },
            new() { Name = "Instructional Services" },
            new() { Name = "Student Success Center" },
            new() { Name = "Financial Aid & Veterans Services" },
            new() { Name = "Custom Fit & Workforce Development" },
            new() { Name = "Development & Communications" },
            new() { Name = "College Services & Finance" }
        };
        db.Departments.AddRange(departments);
        await db.SaveChangesAsync();

        var it       = departments[0];
        var instSvc  = departments[1];
        var ssc      = departments[2];
        var finAid   = departments[3];
        var customFit= departments[4];
        var devComm  = departments[5];
        var finance  = departments[6];

        // ── Users — fictional names, no real OTech staff ─────────────────────
        // Default password: OtechFlow1!
        var users = new List<AppUser>
        {
            // Admin
            new() { FirstName = "Robert",   LastName = "Kimball",
                    Email = "admin@otech.edu",           PasswordHash = Hash("OtechFlow1!"),
                    Role = UserRoles.Admin,             DepartmentId = it.Id },
            // Department Managers
            new() { FirstName = "Sandra",   LastName = "Hendrix",
                    Email = "manager@otech.edu",         PasswordHash = Hash("OtechFlow1!"),
                    Role = UserRoles.DepartmentManager, DepartmentId = it.Id },
            new() { FirstName = "Linda",    LastName = "Osgood",
                    Email = "manager2@otech.edu",        PasswordHash = Hash("OtechFlow1!"),
                    Role = UserRoles.DepartmentManager, DepartmentId = ssc.Id },
            // Approvers
            new() { FirstName = "Derek",    LastName = "Ballard",
                    Email = "approver@otech.edu",        PasswordHash = Hash("OtechFlow1!"),
                    Role = UserRoles.Approver,          DepartmentId = it.Id },
            new() { FirstName = "Melissa",  LastName = "Christensen",
                    Email = "approver2@otech.edu",       PasswordHash = Hash("OtechFlow1!"),
                    Role = UserRoles.Approver,          DepartmentId = finance.Id },
            // Requesters — one from each key department
            new() { FirstName = "Teresa",   LastName = "Monsen",
                    Email = "requester@otech.edu",       PasswordHash = Hash("OtechFlow1!"),
                    Role = UserRoles.Requester,         DepartmentId = instSvc.Id },
            new() { FirstName = "Kevin",    LastName = "Larsen",
                    Email = "requester2@otech.edu",      PasswordHash = Hash("OtechFlow1!"),
                    Role = UserRoles.Requester,         DepartmentId = customFit.Id },
            new() { FirstName = "Patricia", LastName = "Holt",
                    Email = "requester3@otech.edu",      PasswordHash = Hash("OtechFlow1!"),
                    Role = UserRoles.Requester,         DepartmentId = finAid.Id }
        };
        db.Users.AddRange(users);
        await db.SaveChangesAsync();

        // ── Request Types ─────────────────────────────────────────────────────
        var requestTypes = new List<RequestType>
        {
            new() { Name = "Software Access Request",
                    Description = "Request access to a college system, application, or software license.",
                    DefaultDepartmentId = it.Id, EstimatedDaysToComplete = 3 },
            new() { Name = "Student Record Update",
                    Description = "Request a correction or update to a student enrollment record, transcript, or program status.",
                    DefaultDepartmentId = ssc.Id, EstimatedDaysToComplete = 5 },
            new() { Name = "Report Request",
                    Description = "Request a custom data report, dashboard, or data extract from college systems.",
                    DefaultDepartmentId = it.Id, EstimatedDaysToComplete = 7 },
            new() { Name = "Process Improvement Request",
                    Description = "Propose an improvement to an existing administrative, academic, or student-facing process.",
                    DefaultDepartmentId = it.Id, EstimatedDaysToComplete = 14 },
            new() { Name = "Form Automation Request",
                    Description = "Request to convert a paper or manual form into a digital workflow with routing and notifications.",
                    DefaultDepartmentId = it.Id, EstimatedDaysToComplete = 10 },
            new() { Name = "Equipment & Lab Support",
                    Description = "Request lab equipment repair, workstation replacement, or classroom technology support.",
                    DefaultDepartmentId = it.Id, EstimatedDaysToComplete = 5 }
        };
        db.RequestTypes.AddRange(requestTypes);
        await db.SaveChangesAsync();

        var rtSoftware  = requestTypes[0]; var rtStudent   = requestTypes[1];
        var rtReport    = requestTypes[2]; var rtProcess   = requestTypes[3];
        var rtForm      = requestTypes[4]; var rtEquipment = requestTypes[5];

        // ── Workflow Steps ────────────────────────────────────────────────────
        db.WorkflowSteps.AddRange(
            new WorkflowStep { RequestTypeId = rtSoftware.Id,  StepName = "IT Review",                 StepOrder = 1, AssignedRole = UserRoles.Approver,          RequiredAction = "Review",   IsFinalStep = false },
            new WorkflowStep { RequestTypeId = rtSoftware.Id,  StepName = "Provision & Confirm",        StepOrder = 2, AssignedRole = UserRoles.Approver,          RequiredAction = "Approve",  IsFinalStep = true  },
            new WorkflowStep { RequestTypeId = rtStudent.Id,   StepName = "Registrar Review",           StepOrder = 1, AssignedRole = UserRoles.Approver,          RequiredAction = "Approve",  IsFinalStep = true  },
            new WorkflowStep { RequestTypeId = rtReport.Id,    StepName = "Requirements Gathering",     StepOrder = 1, AssignedRole = UserRoles.Approver,          RequiredAction = "Review",   IsFinalStep = false },
            new WorkflowStep { RequestTypeId = rtReport.Id,    StepName = "Report Delivery",            StepOrder = 2, AssignedRole = UserRoles.Approver,          RequiredAction = "Complete", IsFinalStep = true  },
            new WorkflowStep { RequestTypeId = rtProcess.Id,   StepName = "Department Head Review",     StepOrder = 1, AssignedRole = UserRoles.DepartmentManager, RequiredAction = "Approve",  IsFinalStep = false },
            new WorkflowStep { RequestTypeId = rtProcess.Id,   StepName = "Implementation Sign-off",    StepOrder = 2, AssignedRole = UserRoles.Approver,          RequiredAction = "Complete", IsFinalStep = true  },
            new WorkflowStep { RequestTypeId = rtForm.Id,      StepName = "Scope & Feasibility Review", StepOrder = 1, AssignedRole = UserRoles.Approver,          RequiredAction = "Approve",  IsFinalStep = false },
            new WorkflowStep { RequestTypeId = rtForm.Id,      StepName = "Build & User Testing",       StepOrder = 2, AssignedRole = UserRoles.Approver,          RequiredAction = "Complete", IsFinalStep = true  },
            new WorkflowStep { RequestTypeId = rtEquipment.Id, StepName = "Assessment & Procurement",   StepOrder = 1, AssignedRole = UserRoles.Approver,          RequiredAction = "Approve",  IsFinalStep = true  }
        );
        await db.SaveChangesAsync();
    }

    private static async Task SeedRequestsAsync(AppDbContext db)
    {
        db.AuditLogs.RemoveRange(db.AuditLogs);
        db.RequestComments.RemoveRange(db.RequestComments);
        db.ApprovalActions.RemoveRange(db.ApprovalActions);
        db.WorkflowRequests.RemoveRange(db.WorkflowRequests);
        await db.SaveChangesAsync();

        var depts = await db.Departments.ToListAsync();
        var users = await db.Users.ToListAsync();
        var types = await db.RequestTypes.ToListAsync();

        var it        = depts.First(d => d.Name == "Information Technology");
        var instSvc   = depts.First(d => d.Name == "Instructional Services");
        var ssc       = depts.First(d => d.Name == "Student Success Center");
        var finAid    = depts.First(d => d.Name == "Financial Aid & Veterans Services");
        var customFit = depts.First(d => d.Name == "Custom Fit & Workforce Development");
        var devComm   = depts.First(d => d.Name == "Development & Communications");
        var finance   = depts.First(d => d.Name == "College Services & Finance");

        var approverIT  = users.First(u => u.Email == "approver@otech.edu");
        var approverFin = users.First(u => u.Email == "approver2@otech.edu");
        var rInst       = users.First(u => u.Email == "requester@otech.edu");   // Instructional Services
        var rCF         = users.First(u => u.Email == "requester2@otech.edu");  // Custom Fit
        var rFA         = users.First(u => u.Email == "requester3@otech.edu");  // Financial Aid

        var rtSoftware  = types.First(t => t.Name == "Software Access Request");
        var rtStudent   = types.First(t => t.Name == "Student Record Update");
        var rtReport    = types.First(t => t.Name == "Report Request");
        var rtProcess   = types.First(t => t.Name == "Process Improvement Request");
        var rtForm      = types.First(t => t.Name == "Form Automation Request");
        var rtEquipment = types.First(t => t.Name == "Equipment & Lab Support");

        var now = DateTime.UtcNow;

        var requests = new List<WorkflowRequest>
        {
            // ── Completed ──────────────────────────────────────────────────────

            Req("REQ-2025-001",
                "Anthology Student Access — Health Programs Faculty",
                "Health Programs instructors need read-only access to Anthology Student to verify enrollment and completion status for the Practical Nursing and Medical Assistant cohorts prior to clinical placement paperwork.",
                rtSoftware, instSvc, rInst, approverIT, RequestStatus.Completed, RequestPriority.Normal, now, -60, null, -57, -55),

            Req("REQ-2025-002",
                "Canvas LMS — Batch Enrollment Setup for Late Registrants",
                "Fourteen students who enrolled after the term start date across Phlebotomy, Medical Coding, and Nursing Assistant programs need Canvas accounts and course shells assigned before Monday's class.",
                rtSoftware, instSvc, rInst, approverIT, RequestStatus.Completed, RequestPriority.Urgent, now, -55, null, -53, -52),

            Req("REQ-2025-003",
                "Automate Dental Assisting Program Intake Packet",
                "The Dental Assisting intake process involves 8 separate paper forms requiring wet signatures. Digitizing them would reduce intake processing from 3 days to same-day and eliminate manual data entry into Anthology.",
                rtForm, instSvc, rInst, approverIT, RequestStatus.Completed, RequestPriority.High, now, -50, null, -43, -38),

            Req("REQ-2025-004",
                "Student Completion Rate Report — Fall 2024 Cohorts",
                "VP for Instructional Services needs a department-level completion and retention report for all Fall 2024 cohorts to submit to the Council on Occupational Education for the annual accreditation self-study.",
                rtReport, instSvc, rInst, approverIT, RequestStatus.Completed, RequestPriority.High, now, -45, null, -39, -36),

            Req("REQ-2025-005",
                "Welding Lab Projector Replacement — Bay 3",
                "The projector in Welding Bay 3 has a failing DLP chip causing color distortion. Instructors cannot display weld inspection diagrams legibly. Replacement needed before the next cohort orientation.",
                rtEquipment, instSvc, rInst, approverIT, RequestStatus.Completed, RequestPriority.Normal, now, -42, null, -38, -36),

            Req("REQ-2025-006",
                "Standardize Grade Appeal Process Across All Programs",
                "The grade appeal process varies significantly between Health, Manufacturing, and Business programs. A standardized workflow would improve consistency and reduce the time department heads spend resolving procedural disputes.",
                rtProcess, instSvc, rInst, approverIT, RequestStatus.Completed, RequestPriority.Normal, now, -38, null, -29, -24),

            Req("REQ-2025-007",
                "QuickBooks Online Licenses — Accounting Fundamentals Course",
                "The Business & Technology program needs 12 additional QuickBooks Online Accountant licenses for the new Accounting Fundamentals course section starting next term.",
                rtSoftware, instSvc, rInst, approverIT, RequestStatus.Completed, RequestPriority.Normal, now, -33, null, -30, -29),

            Req("REQ-2025-008",
                "Veteran Enrollment Verification Letters — Batch Request",
                "Veterans Service Center needs to generate 22 enrollment verification letters for veterans using VA education benefits this term. Current process requires manual letter creation in Word for each student.",
                rtForm, finAid, rFA, approverFin, RequestStatus.Completed, RequestPriority.High, now, -30, null, -26, -25),

            Req("REQ-2025-009",
                "Automate Financial Aid Satisfactory Academic Progress Notifications",
                "SAP review notifications are currently sent via individual emails drafted manually by Financial Aid staff. Automating this would save approximately 6 hours per review cycle and reduce missed notifications.",
                rtProcess, finAid, rFA, approverFin, RequestStatus.Completed, RequestPriority.Normal, now, -28, null, -20, -18),

            Req("REQ-2025-010",
                "Custom Fit Client CRM Access — Workforce Development Advisors",
                "Two new Custom Fit advisors need access to the employer CRM to track business client training agreements, contacts, and billing milestones.",
                rtSoftware, customFit, rCF, approverIT, RequestStatus.Completed, RequestPriority.Normal, now, -25, null, -22, -21),

            Req("REQ-2025-011",
                "Employer Training Completion Report — Custom Fit Q3",
                "Custom Fit needs a Q3 report showing training hours delivered, employers served, employee headcount trained, and revenue per contract for the board presentation.",
                rtReport, customFit, rCF, approverIT, RequestStatus.Completed, RequestPriority.Normal, now, -22, null, -17, -16),

            Req("REQ-2025-012",
                "Network Printer Setup — Student Success Center Front Desk",
                "The new laser printer at the Student Success Center front desk needs to be joined to the domain and mapped for all advisor workstations so students can receive printed advising plans during appointments.",
                rtEquipment, ssc, rInst, approverIT, RequestStatus.Completed, RequestPriority.Low, now, -20, null, -17, -16),

            // ── Approved / In Progress ─────────────────────────────────────────

            Req("REQ-2025-013",
                "Automate Course Add/Drop Process",
                "Students submit handwritten add/drop forms requiring three wet signatures that take 2-4 days to route. An electronic workflow with automatic routing to instructors, program directors, and Financial Aid would allow same-day processing.",
                rtForm, ssc, rInst, approverIT, RequestStatus.Approved, RequestPriority.High, now, -12, 7),

            Req("REQ-2025-014",
                "Computer Workstation Replacements — Medical Coding Lab",
                "Eight workstations in the Medical Coding and Billing lab are running Windows 10 on hardware that cannot upgrade to Windows 11. They fail to run AAPC Coder software at acceptable speed, directly impacting student certification preparation.",
                rtEquipment, instSvc, rInst, approverFin, RequestStatus.InProgress, RequestPriority.High, now, -10, 5),

            Req("REQ-2025-015",
                "Student Certificate Completion Dashboard — Instructional Services",
                "VP for Instructional Services needs a live dashboard showing certificate completion rates by program, cohort start date, and instructor to support accreditation reporting and program improvement decisions.",
                rtReport, instSvc, rInst, approverIT, RequestStatus.InProgress, RequestPriority.Normal, now, -8, 6),

            Req("REQ-2025-016",
                "Donor Management System Access — Development Office",
                "Development & Communications staff need access to the college's donor management platform to track alumni giving, grant applications, and OTECH Foundation donor records.",
                rtSoftware, devComm, rCF, approverIT, RequestStatus.InProgress, RequestPriority.Normal, now, -9, 10),

            // ── Under Review ───────────────────────────────────────────────────

            Req("REQ-2025-017",
                "VPN Access — IT Remote Support Technicians",
                "Two IT support technicians need VPN access to provide after-hours remote support for lab workstations and instructor systems without requiring on-site presence.",
                rtSoftware, it, rInst, approverIT, RequestStatus.UnderReview, RequestPriority.Normal, now, -5, 4),

            Req("REQ-2025-018",
                "Transfer Credit Analysis Report — Instructional Services",
                "Need a report showing how many students across all programs transferred credits from other USHE institutions in the last three terms, broken down by course, originating school, and program of enrollment.",
                rtReport, instSvc, rInst, approverIT, RequestStatus.UnderReview, RequestPriority.Normal, now, -4, 5),

            Req("REQ-2025-019",
                "Interactive Whiteboard — Manufacturing Training Room",
                "The Manufacturing & Trades training room uses a 2012 projector. An interactive whiteboard would support hybrid delivery for Controls Technician and Automation Technology programs and enable recording for absent students.",
                rtEquipment, instSvc, rInst, approverIT, RequestStatus.UnderReview, RequestPriority.High, now, -6, 3),

            // ── Submitted (awaiting action) ────────────────────────────────────

            Req("REQ-2025-020",
                "Canvas Admin Access — IT Help Desk Staff",
                "IT Help Desk staff need Canvas Admin access to troubleshoot LMS integration issues and manage course enrollments for instructors without routing every request through the USHE Canvas contact.",
                rtSoftware, it, rCF, approverIT, RequestStatus.Submitted, RequestPriority.Normal, now, -3, 14),

            Req("REQ-2025-021",
                "Student Address Corrections — Financial Aid Disbursement Batch",
                "Eighteen students across Cosmetology, Barbering, and Nail Technician programs have outdated mailing addresses in Anthology. Corrections are required before financial aid disbursement letters are mailed this week.",
                rtStudent, finAid, rFA, null, RequestStatus.Submitted, RequestPriority.High, now, -2, 3),

            Req("REQ-2025-022",
                "Automate Practical Nursing Program Application",
                "The Practical Nursing application is a 6-page paper packet requiring manual data entry into Anthology by Student Services staff. Digitizing it would save approximately 4 hours per cohort intake and reduce transcription errors.",
                rtForm, instSvc, rInst, null, RequestStatus.Submitted, RequestPriority.Normal, now, -1, 14),

            Req("REQ-2025-023",
                "IT Help Desk Volume and Resolution Time Dashboard",
                "IT department needs a real-time dashboard showing open ticket volume, average resolution time, and issues by department to support staffing decisions and identify recurring problems across campus.",
                rtReport, it, rCF, null, RequestStatus.Submitted, RequestPriority.Normal, now, -1, 7),

            // ── Needs More Information ─────────────────────────────────────────

            Req("REQ-2025-024",
                "New Student Orientation — Hybrid Self-Paced Option",
                "New student orientation currently requires two in-person sessions totaling 6 hours. Several programs with working adult learners have requested a hybrid or Canvas-based self-paced alternative to reduce scheduling conflicts.",
                rtProcess, ssc, rInst, approverIT, RequestStatus.NeedsMoreInfo, RequestPriority.Normal, now, -11, 3),

            Req("REQ-2025-025",
                "Program Cost and Revenue Report — Budget Planning",
                "College Services & Finance is requesting a per-program cost and revenue summary for annual budget planning. This report has not been produced before and the authoritative data sources need to be confirmed.",
                rtReport, finance, rFA, approverFin, RequestStatus.NeedsMoreInfo, RequestPriority.High, now, -7, null),

            // ── Overdue ────────────────────────────────────────────────────────

            Req("REQ-2025-026",
                "Student ID Badge System Update — Clinical Site Access",
                "The RFID badge system used for Health Programs clinical site check-in does not recognize the new badge format issued this term. Affected students cannot check in at clinical sites and are accruing unexcused absences.",
                rtStudent, instSvc, rInst, approverIT, RequestStatus.Submitted, RequestPriority.Urgent, now, -14, -3),

            Req("REQ-2025-027",
                "iPad Workstation Replacements — Cosmetology Client Intake",
                "Six iPad stations used for client intake forms and scheduling in the Cosmetology lab are running iOS 14 and can no longer receive security updates. Three have cracked screens. Students and clients share the remaining working units.",
                rtEquipment, instSvc, rInst, approverIT, RequestStatus.UnderReview, RequestPriority.Urgent, now, -16, -5),

            // ── Rejected ──────────────────────────────────────────────────────

            Req("REQ-2025-028",
                "External Vendor Portal Access — Culinary Supply Ordering",
                "Culinary Arts program requested direct login access to a food supplier's online ordering portal to allow instructors to place orders independently.",
                rtSoftware, instSvc, rInst, approverIT, RequestStatus.Rejected, RequestPriority.Normal, now, -18, null),

            Req("REQ-2025-029",
                "Unapproved Third-Party Quiz Tool — Canvas Integration",
                "Request to integrate an external quiz platform directly into Canvas for Health Programs assessments.",
                rtProcess, instSvc, rInst, approverIT, RequestStatus.Rejected, RequestPriority.Low, now, -20, null),

            // ── Draft ──────────────────────────────────────────────────────────

            Req("REQ-2025-030",
                "Mobile-Friendly Tuition Payment Portal",
                "The current tuition payment portal is not usable on mobile devices. A significant portion of our adult learner student population attempts to pay tuition from smartphones and reports inability to complete the payment flow.",
                rtProcess, finance, rFA, null, RequestStatus.Draft, RequestPriority.Normal, now, -1, null),
        };

        db.WorkflowRequests.AddRange(requests);
        await db.SaveChangesAsync();

        // ── Approval Actions, Audit Logs, Comments ────────────────────────────
        var actions  = new List<ApprovalAction>();
        var audits   = new List<AuditLog>();
        var comments = new List<RequestComment>();

        void AddAction(WorkflowRequest req, AppUser by, string type, string? note = null, DateTime? at = null)
            => actions.Add(new ApprovalAction
            {
                WorkflowRequestId = req.Id, ActionByUserId = by.Id,
                ActionType = type, Comments = note,
                CreatedAt = at ?? req.CreatedAt.AddDays(1)
            });

        void AddAudit(WorkflowRequest req, AppUser by, string oldVal, string newVal, DateTime? at = null)
            => audits.Add(new AuditLog
            {
                WorkflowRequestId = req.Id, UserId = by.Id,
                EventType = "StatusChanged", OldValue = oldVal, NewValue = newVal,
                CreatedAt = at ?? req.CreatedAt.AddDays(1)
            });

        void AddComment(WorkflowRequest req, AppUser by, string text, bool isInternal = false, DateTime? at = null)
            => comments.Add(new RequestComment
            {
                WorkflowRequestId = req.Id, UserId = by.Id,
                CommentText = text, IsInternal = isInternal,
                CreatedAt = at ?? req.CreatedAt.AddDays(1)
            });

        // Full history — completed requests
        foreach (var req in requests.Where(r => r.CurrentStatus == RequestStatus.Completed))
        {
            var approver = req.AssignedToUserId == approverFin.Id ? approverFin : approverIT;
            AddAction(req, req.SubmittedBy, ActionTypes.Submitted, at: req.CreatedAt);
            AddAudit(req,  req.SubmittedBy, RequestStatus.Draft, RequestStatus.Submitted, req.CreatedAt);
            AddAction(req, approver, ActionTypes.Approved, "Reviewed and approved.", req.CreatedAt.AddDays(2));
            AddAudit(req,  approver, RequestStatus.Submitted, RequestStatus.Approved, req.CreatedAt.AddDays(2));
            AddAction(req, approver, ActionTypes.Completed, null, req.CompletedAt);
            AddAudit(req,  approver, RequestStatus.Approved, RequestStatus.Completed, req.CompletedAt);
        }

        // Approved / In Progress
        foreach (var req in requests.Where(r => r.CurrentStatus is RequestStatus.Approved or RequestStatus.InProgress))
        {
            var approver = req.AssignedToUserId == approverFin.Id ? approverFin : approverIT;
            AddAction(req, req.SubmittedBy, ActionTypes.Submitted, at: req.CreatedAt);
            AddAudit(req,  req.SubmittedBy, RequestStatus.Draft, RequestStatus.Submitted, req.CreatedAt);
            AddAction(req, approver, ActionTypes.Approved, "Approved — work is underway.", req.CreatedAt.AddDays(1));
            AddAudit(req,  approver, RequestStatus.Submitted, RequestStatus.Approved, req.CreatedAt.AddDays(1));
        }

        // Under Review
        foreach (var req in requests.Where(r => r.CurrentStatus == RequestStatus.UnderReview))
        {
            var approver = req.AssignedToUserId == approverFin.Id ? approverFin : approverIT;
            AddAction(req, req.SubmittedBy, ActionTypes.Submitted, at: req.CreatedAt);
            AddAudit(req,  req.SubmittedBy, RequestStatus.Draft, RequestStatus.Submitted, req.CreatedAt);
            AddAction(req, approver, ActionTypes.Assigned, "Assigned for review.", req.CreatedAt.AddDays(1));
            AddAudit(req,  approver, RequestStatus.Submitted, RequestStatus.UnderReview, req.CreatedAt.AddDays(1));
        }

        // Submitted
        foreach (var req in requests.Where(r => r.CurrentStatus == RequestStatus.Submitted))
        {
            AddAction(req, req.SubmittedBy, ActionTypes.Submitted, at: req.CreatedAt);
            AddAudit(req,  req.SubmittedBy, RequestStatus.Draft, RequestStatus.Submitted, req.CreatedAt);
        }

        // Needs More Information
        var nmr024 = requests.First(r => r.RequestNumber == "REQ-2025-024");
        AddAction(nmr024, rInst, ActionTypes.Submitted, at: nmr024.CreatedAt);
        AddAudit(nmr024, rInst, RequestStatus.Draft, RequestStatus.Submitted, nmr024.CreatedAt);
        AddAction(nmr024, approverIT, ActionTypes.NeedsMoreInfo,
            "Please confirm which programs would use the self-paced option, the estimated student volume per term, and whether Canvas would host the orientation content with a completion assessment.",
            nmr024.CreatedAt.AddDays(2));
        AddAudit(nmr024, approverIT, RequestStatus.Submitted, RequestStatus.NeedsMoreInfo, nmr024.CreatedAt.AddDays(2));
        AddComment(nmr024, rInst,
            "Responding: Controls Technician, Automation Technology, and CNC Machinist programs have the most conflicts — about 85 students per term combined. Yes, we would use Canvas with a short quiz to verify completion. Student Success Center has agreed to assist with the orientation content.",
            at: nmr024.CreatedAt.AddDays(3));

        var nmr025 = requests.First(r => r.RequestNumber == "REQ-2025-025");
        AddAction(nmr025, rFA, ActionTypes.Submitted, at: nmr025.CreatedAt);
        AddAudit(nmr025, rFA, RequestStatus.Draft, RequestStatus.Submitted, nmr025.CreatedAt);
        AddAction(nmr025, approverFin, ActionTypes.NeedsMoreInfo,
            "Before building this report we need to confirm the data sources. Does 'cost' include only direct instructional costs (salary, supplies) or also facilities and overhead allocation? Is the Business Office or Anthology the authoritative revenue source?",
            nmr025.CreatedAt.AddDays(1));
        AddAudit(nmr025, approverFin, RequestStatus.Submitted, RequestStatus.NeedsMoreInfo, nmr025.CreatedAt.AddDays(1));

        // Rejected
        var rej028 = requests.First(r => r.RequestNumber == "REQ-2025-028");
        AddAction(rej028, rInst, ActionTypes.Submitted, at: rej028.CreatedAt);
        AddAudit(rej028, rInst, RequestStatus.Draft, RequestStatus.Submitted, rej028.CreatedAt);
        AddAction(rej028, approverIT, ActionTypes.Rejected,
            "Direct vendor portal access is not permitted. All food and supply purchases must be submitted through the college purchase request system per the Purchasing Policy (Section 4.2). Please work with the Business Office for procurement.",
            rej028.CreatedAt.AddDays(2));
        AddAudit(rej028, approverIT, RequestStatus.Submitted, RequestStatus.Rejected, rej028.CreatedAt.AddDays(2));

        var rej029 = requests.First(r => r.RequestNumber == "REQ-2025-029");
        AddAction(rej029, rInst, ActionTypes.Submitted, at: rej029.CreatedAt);
        AddAudit(rej029, rInst, RequestStatus.Draft, RequestStatus.Submitted, rej029.CreatedAt);
        AddAction(rej029, approverIT, ActionTypes.Rejected,
            "This tool is not on the USHE-approved third-party LMS integration list. Adding unapproved integrations violates our FERPA data governance agreement. Please submit a vendor evaluation request through USHE if you'd like it considered for future approval.",
            rej029.CreatedAt.AddDays(3));
        AddAudit(rej029, approverIT, RequestStatus.Submitted, RequestStatus.Rejected, rej029.CreatedAt.AddDays(3));

        // Comments on active requests
        var req013 = requests.First(r => r.RequestNumber == "REQ-2025-013");
        AddComment(req013, rInst,
            "The current paper form requires signatures from the instructor, program director, and Financial Aid. Students near a Pell Grant SAP deadline often wait 3-4 days just to collect all three signatures. This is creating real hardship for working students.");
        AddComment(req013, approverIT,
            "Confirmed scope. Planning a three-step digital routing to match the current signature chain. Will share a workflow diagram for review next week.", isInternal: true,
            at: req013.CreatedAt.AddDays(2));

        var req016 = requests.First(r => r.RequestNumber == "REQ-2025-016");
        AddComment(req016, rCF,
            "Our Custom Fit advisors currently manage client agreements in a shared spreadsheet with no version control. We've had two billing disputes this year due to advisors working from outdated contract data. CRM access would resolve this.");

        var req027 = requests.First(r => r.RequestNumber == "REQ-2025-027");
        AddComment(req027, rInst,
            "Three of the six units are completely non-functional. Students are sharing the remaining three during client intake appointments, which is also backing up the Barbering program that shares the space on Tuesdays and Thursdays.");
        AddComment(req027, approverIT,
            "Confirmed on-site. Recommending 6 replacement units — will spec and get quotes this week.", isInternal: true,
            at: req027.CreatedAt.AddDays(2));

        var req026 = requests.First(r => r.RequestNumber == "REQ-2025-026");
        AddComment(req026, rInst,
            "This is urgent — students are accruing unexcused absences at clinical sites because the badge readers don't recognize the new format. Clinical coordinators at two sites have already contacted the program director. We need a fix before end of week.");

        db.ApprovalActions.AddRange(actions);
        db.AuditLogs.AddRange(audits);
        db.RequestComments.AddRange(comments);
        await db.SaveChangesAsync();
    }

    private static WorkflowRequest Req(
        string number, string title, string desc,
        RequestType type, Department dept, AppUser submittedBy, AppUser? assignedTo,
        string status, string priority, DateTime now,
        int createdDaysAgo, int? dueDaysFromNow, int? completedDaysAgo = null, int? updatedDaysAgo = null)
    {
        var created = now.AddDays(createdDaysAgo);
        return new WorkflowRequest
        {
            RequestNumber     = number,
            Title             = title,
            Description       = desc,
            RequestTypeId     = type.Id,
            DepartmentId      = dept.Id,
            SubmittedByUserId = submittedBy.Id,
            AssignedToUserId  = assignedTo?.Id,
            CurrentStatus     = status,
            Priority          = priority,
            CreatedAt         = created,
            UpdatedAt         = updatedDaysAgo.HasValue ? now.AddDays(updatedDaysAgo.Value) : null,
            DueDate           = dueDaysFromNow.HasValue ? now.AddDays(dueDaysFromNow.Value) : null,
            CompletedAt       = completedDaysAgo.HasValue ? now.AddDays(completedDaysAgo.Value) : null,
            SubmittedBy       = submittedBy,
            AssignedTo        = assignedTo
        };
    }

    private static string Hash(string password) => BCrypt.Net.BCrypt.HashPassword(password);
}
