using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using StaffSense.Web.Data;
using StaffSense.Web.Data.Entities;
using StaffSense.Web.Models;
using StaffSense.Web.Services;

namespace StaffSense.Web.Pages;

public class IndexModel : PageModel
{
    private const string DefaultTenantId = "demo";

    private readonly IAnalyticsPulseService _pulseService;
    private readonly IIntegrationSimulator _integrationSimulator;
    private readonly IDemoUserContext _userContext;
    private readonly StaffSenseDbContext _dbContext;

    private List<KpiTrendPoint> _teamAutoTrend = new();
    private List<KpiTrendPoint> _teamEscalationTrend = new();
    private List<KpiTrendPoint> _personalAutoTrend = new();
    private List<KpiTrendPoint> _personalEscalationTrend = new();

    public IndexModel(
        IAnalyticsPulseService pulseService,
        IIntegrationSimulator integrationSimulator,
        IDemoUserContext userContext,
        StaffSenseDbContext dbContext)
    {
        _pulseService = pulseService;
        _integrationSimulator = integrationSimulator;
        _userContext = userContext;
        _dbContext = dbContext;
    }

    public DashboardPulse Pulse { get; private set; } = new DashboardPulse(0, 0, 0, Array.Empty<KpiTrendPoint>(), Array.Empty<KpiTrendPoint>());

    public IReadOnlyCollection<IntegrationEvent> IntegrationEvents { get; private set; }
        = Array.Empty<IntegrationEvent>();

    public IntegrationStatus IntegrationStatus { get; private set; }
        = new IntegrationStatus(false, null, 0, 0);

    [BindProperty(SupportsGet = true)]
    public string? IntegrationChannel { get; set; }

    [BindProperty(SupportsGet = true)]
    public bool? IntegrationSuccess { get; set; }

    [BindProperty(SupportsGet = true)]
    public int? IntegrationLookbackHours { get; set; }

    [BindProperty(SupportsGet = true)]
    public string? IntegrationActor { get; set; }

    public IReadOnlyList<string> AvailableIntegrationChannels { get; private set; }
        = Array.Empty<string>();
    [TempData]
    public string? IntegrationFilterMessage { get; set; }

    public bool HasActiveIntegrationFilters { get; private set; }


    public DemoUser? CurrentUser { get; private set; }
        = null;

    public string DisplayName => string.IsNullOrWhiteSpace(CurrentUser?.DisplayName)
        ? "Operations team"
        : CurrentUser!.DisplayName;

    public string RoleLabel => string.IsNullOrWhiteSpace(CurrentUser?.Role)
        ? "Administrator"
        : CurrentUser!.Role;

    public bool IsAdmin => CurrentUser?.IsAdmin ?? true;

    public bool IsManager => CurrentUser?.IsManager ?? false;

    public bool IsEmployee => CurrentUser?.IsEmployee ?? false;

    public IReadOnlyCollection<DashboardQuickAction> QuickActions { get; private set; }
        = Array.Empty<DashboardQuickAction>();

    public IReadOnlyCollection<DashboardPriority> PriorityItems { get; private set; }
        = Array.Empty<DashboardPriority>();

    public IReadOnlyCollection<ManagerRequestSummary> ManagerPendingRequests { get; private set; }
        = Array.Empty<ManagerRequestSummary>();

    public IReadOnlyCollection<EmployeeComplianceGap> EmployeeComplianceGaps { get; private set; }
        = Array.Empty<EmployeeComplianceGap>();

    public IReadOnlyCollection<UpcomingLeaveSummary> EmployeeUpcomingLeave { get; private set; }
        = Array.Empty<UpcomingLeaveSummary>();

    public IReadOnlyCollection<SparklineSeries> Sparklines { get; private set; }
        = Array.Empty<SparklineSeries>();

    public int EmployeesWithComplianceGaps { get; private set; }
        = 0;

    public int CriticalComplianceCount { get; private set; }
        = 0;

    public int ExpiringComplianceCount { get; private set; }
        = 0;

    public int PendingManagerReviews { get; private set; }
        = 0;

    public string? ManagerEmployeeId { get; private set; }
        = null;

    public string? EmployeeEmployeeId { get; private set; }
        = null;

    public void OnGet()
    {
        CurrentUser = _userContext.GetCurrentUser();
        Pulse = _pulseService.GetPulse();
        IntegrationStatus = _integrationSimulator.GetStatus();

        LoadIntegrationFilters();
        IntegrationEvents = _integrationSimulator.GetEvents(BuildIntegrationQuery());

        LoadRoleScopedData();
        BuildQuickActions();
        BuildPriorities();
        BuildSparklines();
    }

    public IActionResult OnPostTrigger(string channel, string message)
    {
        _integrationSimulator.TriggerAutoRun(channel, message);
        return RedirectToPage();
    }

    public IActionResult OnPostToggleOutage(bool enable)
    {
        _integrationSimulator.ToggleOutage(enable);
        return RedirectToPage();
    }

    private void LoadIntegrationFilters()
    {
        var channels = _dbContext.IntegrationEvents
            .AsNoTracking()
            .Select(e => e.Channel)
            .Where(channel => !string.IsNullOrWhiteSpace(channel))
            .AsEnumerable()
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(channel => channel, StringComparer.OrdinalIgnoreCase)
            .ToList();

        if (channels.Count == 0)
        {
            channels.AddRange(new[] { "System", "HRIS", "Payroll", "Notifications" });
        }

        AvailableIntegrationChannels = channels
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(channel => channel, StringComparer.OrdinalIgnoreCase)
            .ToArray();

        var warnings = new List<string>();
        var requestedChannel = string.IsNullOrWhiteSpace(IntegrationChannel)
            ? null
            : IntegrationChannel.Trim();

        if (!string.IsNullOrEmpty(requestedChannel))
        {
            var match = AvailableIntegrationChannels.FirstOrDefault(option =>
                string.Equals(option, requestedChannel, StringComparison.OrdinalIgnoreCase));
            if (match is null)
            {
                warnings.Add($"Channel '{requestedChannel}' is not available. Showing all channels.");
            }
            IntegrationChannel = match;
        }
        else
        {
            IntegrationChannel = null;
        }

        var allowedLookbacks = new[] { 1, 24, 168 };
        var requestedLookback = IntegrationLookbackHours;

        if (requestedLookback.HasValue && !allowedLookbacks.Contains(requestedLookback.Value))
        {
            warnings.Add($"Lookback '{requestedLookback.Value}' hours is unsupported. Reset to 24 hours.");
            IntegrationLookbackHours = 24;
        }
        else
        {
            IntegrationLookbackHours = requestedLookback ?? 24;
        }

        IntegrationActor = string.IsNullOrWhiteSpace(IntegrationActor)
            ? null
            : IntegrationActor.Trim();

        HasActiveIntegrationFilters =
            !string.IsNullOrEmpty(IntegrationChannel) ||
            IntegrationSuccess.HasValue ||
            (requestedLookback.HasValue && allowedLookbacks.Contains(requestedLookback.Value) && requestedLookback.Value != 24) ||
            !string.IsNullOrEmpty(IntegrationActor);

        IntegrationFilterMessage = warnings.Count > 0 ? string.Join(" ", warnings) : null;
    }

    private IntegrationEventQuery BuildIntegrationQuery()
    {
        var channelFilter = string.IsNullOrWhiteSpace(IntegrationChannel)
            ? null
            : IntegrationChannel;

        var lookbackFilter = IntegrationLookbackHours.HasValue
            ? TimeSpan.FromHours(IntegrationLookbackHours.Value)
            : (TimeSpan?)null;

        return new IntegrationEventQuery(
            Channel: channelFilter,
            Success: IntegrationSuccess,
            Lookback: lookbackFilter,
            ActorRole: string.IsNullOrWhiteSpace(IntegrationActor) ? null : IntegrationActor);

    }
    private void LoadRoleScopedData()
    {
        _teamAutoTrend = new List<KpiTrendPoint>();
        _teamEscalationTrend = new List<KpiTrendPoint>();
        _personalAutoTrend = new List<KpiTrendPoint>();
        _personalEscalationTrend = new List<KpiTrendPoint>();

        var employees = _dbContext.Employees
            .AsNoTracking()
            .Include(e => e.Compliance)
            .Where(e => e.TenantId == DefaultTenantId)
            .ToArray();

        if (employees.Length == 0)
        {
            return;
        }

        var leaveRequests = _dbContext.LeaveRequests
            .AsNoTracking()
            .Include(r => r.Employee)
            .Where(r => r.TenantId == DefaultTenantId)
            .OrderBy(r => r.SubmittedAtUtc)
            .ToArray();

        PendingManagerReviews = leaveRequests.Count(r => !r.IsAutoApproved && r.ResolvedAtUtc is null);

        var managerRecord = employees.FirstOrDefault(e => string.IsNullOrWhiteSpace(e.ManagerEmployeeId));
        var employeeRecord = employees.FirstOrDefault(e => !string.IsNullOrWhiteSpace(e.ManagerEmployeeId));

        ManagerEmployeeId = managerRecord?.EmployeeId;
        EmployeeEmployeeId = employeeRecord?.EmployeeId;

        if (IsManager && managerRecord is not null)
        {
            var teamRequests = leaveRequests
                .Where(r => string.Equals(r.Employee.ManagerEmployeeId, managerRecord.EmployeeId, StringComparison.OrdinalIgnoreCase))
                .ToArray();

            if (teamRequests.Any())
            {
                _teamAutoTrend = BuildAutoApprovalTrend(teamRequests);
                _teamEscalationTrend = BuildEscalationTrend(teamRequests);

                ManagerPendingRequests = teamRequests
                    .Where(r => !r.IsAutoApproved && r.ResolvedAtUtc is null)
                    .OrderByDescending(r => r.SubmittedAtUtc)
                    .Take(5)
                    .Select(r => new ManagerRequestSummary(
                        r.Id,
                        r.Employee.EmployeeName,
                        r.LeaveType.ToString(),
                        r.StartDate,
                        r.EndDate,
                        r.RequestedDays,
                        r.EvaluationStatus()))
                    .ToArray();
            }
        }

        if (IsEmployee && employeeRecord is not null)
        {
            var personalRequests = leaveRequests
                .Where(r => r.EmployeeId == employeeRecord.Id)
                .ToArray();

            if (personalRequests.Any())
            {
                _personalAutoTrend = BuildAutoApprovalTrend(personalRequests);
                _personalEscalationTrend = BuildEscalationTrend(personalRequests);

                EmployeeUpcomingLeave = personalRequests
                    .Where(r => r.ResolvedAtUtc is not null && r.IsApproved())
                    .OrderBy(r => r.StartDate)
                    .Take(5)
                    .Select(r => new UpcomingLeaveSummary(r.Id, r.Status, r.StartDate, r.EndDate, r.RequestedDays))
                    .ToArray();
            }

            EmployeeComplianceGaps = employeeRecord.Compliance
                .Where(c => c.Status != ComplianceStatus.Valid)
                .OrderBy(c => c.Importance)
                .Select(c => new EmployeeComplianceGap(c.Document, c.Status, c.ExpiryDate, c.Importance))
                .ToArray();
        }

        CriticalComplianceCount = employees.Sum(e => e.Compliance.Count(c => c.Importance == 1 && c.Status == ComplianceStatus.Missing));
        ExpiringComplianceCount = employees.Sum(e => e.Compliance.Count(c => c.Status == ComplianceStatus.ExpiringSoon));
        EmployeesWithComplianceGaps = employees.Count(e => e.Compliance.Any(c => c.Status != ComplianceStatus.Valid));
    }

    private void BuildQuickActions()
    {
        var actions = new List<DashboardQuickAction>
        {
            new(
                "Submit leave request",
                "Simulate a leave request with guardrails and audit visibility.",
                Url.Page("/Leave/Index") ?? string.Empty,
                "Open leave workspace")
        };

        if (IsManager)
        {
            var description = PendingManagerReviews > 0
                ? $"{PendingManagerReviews} escalation(s) awaiting your decision."
                : "No escalations waiting right now.";

            actions.Add(new DashboardQuickAction(
                "Review escalations",
                description,
                Url.Page("/Manager/Index") ?? string.Empty,
                "Go to queue"));
        }

        if (IsAdmin)
        {
            var complianceDetail = CriticalComplianceCount > 0
                ? $"{CriticalComplianceCount} critical document gap(s) across {EmployeesWithComplianceGaps} employee(s)."
                : "All critical compliance documents are current.";

            actions.Add(new DashboardQuickAction(
                "Compliance overview",
                complianceDetail,
                Url.Page("/Compliance/Index") ?? string.Empty,
                "Open compliance hub"));

            actions.Add(new DashboardQuickAction(
                "Manage employee records",
                "Update job data, managers, and staffing profiles in one workspace.",
                Url.Page("/Employees/Index") ?? string.Empty,
                "Open employee workspace"));
        }

        if (IsEmployee && EmployeeComplianceGaps.Any())
        {
            var link = Url.Page("/Employees/Compliance/Create", new { employeeId = EmployeeEmployeeId }) ?? string.Empty;
            actions.Add(new DashboardQuickAction(
                "Resolve compliance gaps",
                $"{EmployeeComplianceGaps.Count} document(s) need attention before expiry.",
                link,
                "Upload documentation"));
        }

        QuickActions = actions;
    }

    private void BuildPriorities()
    {
        var items = new List<DashboardPriority>();

        if (IsManager && PendingManagerReviews > 0)
        {
            items.Add(new DashboardPriority(
                "Escalations awaiting decision",
                $"{PendingManagerReviews} request(s) need a manager response.",
                Url.Page("/Manager/Index") ?? string.Empty,
                "text-bg-warning"));
        }

        if (IsManager && ManagerPendingRequests.Any())
        {
            var next = ManagerPendingRequests.First();
            items.Add(new DashboardPriority(
                $"Next up: {next.EmployeeName}'s {next.LeaveType} leave",
                $"{next.RequestedDays:0.#} day(s) starting {next.StartDate:dd MMM}.",
                Url.Page("/Manager/Index") ?? string.Empty,
                "text-bg-primary"));
        }

        if (IsEmployee && EmployeeComplianceGaps.Any())
        {
            var gap = EmployeeComplianceGaps.First();
            var detail = gap.ExpiryDate is DateOnly expiry
                ? $"{gap.Document} expires {expiry:dd MMM yyyy}."
                : $"{gap.Document} requires proof of completion.";

            items.Add(new DashboardPriority(
                "Compliance action required",
                detail,
                Url.Page("/Employees/Compliance/Create", new { employeeId = EmployeeEmployeeId }) ?? string.Empty,
                "text-bg-danger"));
        }

        if (IsEmployee && !EmployeeUpcomingLeave.Any())
        {
            items.Add(new DashboardPriority(
                "No approved leave scheduled",
                "Request time off early to avoid capacity conflicts during peak periods.",
                Url.Page("/Leave/Index") ?? string.Empty,
                "text-bg-info"));
        }

        if (IsAdmin && CriticalComplianceCount > 0)
        {
            items.Add(new DashboardPriority(
                "Critical compliance gap",
                $"{CriticalComplianceCount} high-importance document(s) missing across the workforce.",
                Url.Page("/Compliance/Index") ?? string.Empty,
                "text-bg-danger"));
        }

        if (IntegrationStatus.OutageMode)
        {
            items.Add(new DashboardPriority(
                "Integrations degraded",
                "Resolve the incident to resume downstream notifications.",
                "#integrations",
                "text-bg-danger"));
        }

        if (!items.Any())
        {
            items.Add(new DashboardPriority(
                "All systems healthy",
                "No urgent follow-ups right now. Monitor live metrics for new insights.",
                string.Empty,
                "text-bg-success"));
        }

        PriorityItems = items;
    }

    private void BuildSparklines()
    {
        var series = new List<SparklineSeries>();

        var autoPoints = (Pulse.AutoApprovalTrend?.ToList() ?? new List<KpiTrendPoint>());
        var autoLabel = "Organisation auto approvals";
        var autoLegend = "Org-wide auto approval rate (sample window).";
        var autoColor = "rgba(13,110,253,1)";

        if (IsManager && _teamAutoTrend.Any())
        {
            autoPoints = _teamAutoTrend;
            autoLabel = "Team auto approvals";
            autoLegend = "Your team�s auto approval rate (last 10 days).";
        }
        else if (IsEmployee && _personalAutoTrend.Any())
        {
            autoPoints = _personalAutoTrend;
            autoLabel = "My leave outcomes";
            autoLegend = "Approved vs pending leave requests (last 10 submissions).";
        }

        series.Add(CreateSeries("sparkline-auto", autoLabel, autoLegend, autoPoints, autoColor));

        var escalationPoints = (Pulse.EscalationTrend?.ToList() ?? new List<KpiTrendPoint>());
        var escalationLabel = "Organisation escalations";
        var escalationLegend = "Pending escalations across the organisation.";
        var escalationColor = "rgba(255,193,7,1)";

        if (IsManager && _teamEscalationTrend.Any())
        {
            escalationPoints = _teamEscalationTrend;
            escalationLabel = "Team escalations";
            escalationLegend = "Pending escalations in your team (last 10 days).";
        }
        else if (IsEmployee && _personalEscalationTrend.Any())
        {
            escalationPoints = _personalEscalationTrend;
            escalationLabel = "My escalations";
            escalationLegend = "Requests requiring manager action for you.";
        }

        series.Add(CreateSeries("sparkline-escalations", escalationLabel, escalationLegend, escalationPoints, escalationColor));

        Sparklines = series;
    }

    private static SparklineSeries CreateSeries(string elementId, string label, string legend, IReadOnlyList<KpiTrendPoint> points, string color)
    {
        if (points is null || points.Count == 0)
        {
            return new SparklineSeries(
                elementId,
                label,
                legend,
                new List<double> { 0 },
                new List<string> { string.Empty },
                color);
        }

        var ordered = points
            .OrderBy(p => p.TimestampUtc)
            .TakeLast(10)
            .ToArray();

        var values = ordered
            .Select(p => Math.Round(p.Value, 2))
            .ToList();

        var labels = ordered
            .Select(p => p.TimestampUtc.ToLocalTime().ToString("dd MMM"))
            .ToList();

        return new SparklineSeries(elementId, label, legend, values, labels, color);
    }

    private static List<KpiTrendPoint> BuildAutoApprovalTrend(IEnumerable<LeaveRequestEntity> requests)
    {
        return requests
            .GroupBy(r => r.SubmittedAtUtc.Date)
            .OrderBy(g => g.Key)
            .Select(g => new KpiTrendPoint(
                g.Key,
                g.Count() == 0
                    ? 0
                    : (double)g.Count(r => r.IsApproved()) / g.Count() * 100))
            .TakeLast(10)
            .ToList();
    }

    private static List<KpiTrendPoint> BuildEscalationTrend(IEnumerable<LeaveRequestEntity> requests)
    {
        return requests
            .GroupBy(r => r.SubmittedAtUtc.Date)
            .OrderBy(g => g.Key)
            .Select(g => new KpiTrendPoint(
                g.Key,
                g.Count(r => !r.IsAutoApproved && r.ResolvedAtUtc is null)))
            .TakeLast(10)
            .ToList();
    }
}

public sealed record DashboardQuickAction(string Title, string Description, string Link, string ButtonLabel);

public sealed record DashboardPriority(string Title, string Detail, string Link, string BadgeClass);

public sealed record ManagerRequestSummary(
    Guid Id,
    string EmployeeName,
    string LeaveType,
    DateOnly StartDate,
    DateOnly EndDate,
    decimal RequestedDays,
    string Status);

public sealed record EmployeeComplianceGap(
    string Document,
    ComplianceStatus Status,
    DateOnly? ExpiryDate,
    int Importance);

public sealed record UpcomingLeaveSummary(
    Guid Id,
    string Status,
    DateOnly StartDate,
    DateOnly EndDate,
    decimal RequestedDays);

public sealed record SparklineSeries(
    string ElementId,
    string Label,
    string Legend,
    IReadOnlyList<double> Values,
    IReadOnlyList<string> Labels,
    string Color);

public static class LeaveRequestExtensions
{
    public static bool IsApproved(this LeaveRequestEntity request)
        => string.Equals(request.Status, "Auto-approved", StringComparison.OrdinalIgnoreCase)
           || string.Equals(request.Status, "Approved", StringComparison.OrdinalIgnoreCase)
           || string.Equals(request.ManagerDecision, "Approved", StringComparison.OrdinalIgnoreCase);

    public static string EvaluationStatus(this LeaveRequestEntity request)
        => request.IsAutoApproved ? "Auto-approved" : "Pending manager review";
}
