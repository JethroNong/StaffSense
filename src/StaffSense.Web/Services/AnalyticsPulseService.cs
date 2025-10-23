using Microsoft.EntityFrameworkCore;
using StaffSense.Web.Data;
using StaffSense.Web.Models;

namespace StaffSense.Web.Services;

public interface IAnalyticsPulseService
{
    DashboardPulse GetPulse();
}

public sealed class AnalyticsPulseService : IAnalyticsPulseService
{
    private const string DefaultTenantId = "demo";
    private readonly StaffSenseDbContext _dbContext;

    public AnalyticsPulseService(StaffSenseDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public DashboardPulse GetPulse()
    {
        var requests = _dbContext.LeaveRequests
            .AsNoTracking()
            .Where(r => r.TenantId == DefaultTenantId)
            .Include(r => r.Employee)
            .Include(r => r.Alerts)
            .OrderByDescending(r => r.SubmittedAtUtc)
            .ToArray();

        var total = requests.Length;
        var autoApproved = requests.Count(r => r.IsAutoApproved);
        var pending = requests.Count(r => !r.IsAutoApproved && r.ResolvedAtUtc is null);

        var autoApprovalRate = total == 0 ? 0 : (double)autoApproved / total * 100;
        var readiness = CalculateReadiness(autoApprovalRate, pending);

        var trendPoints = BuildTrendSeries(requests);

        return new DashboardPulse(
            AutoApprovalRate: Math.Round(autoApprovalRate, 1),
            PendingEscalations: pending,
            ReadinessScore: readiness,
            AutoApprovalTrend: trendPoints.autoApproval,
            EscalationTrend: trendPoints.pending
        );
    }

    private static double CalculateReadiness(double autoApprovalRate, int pending)
    {
        var readiness = autoApprovalRate - pending * 5;
        return Math.Clamp(readiness, 0, 100);
    }

    private static (IReadOnlyCollection<KpiTrendPoint> autoApproval, IReadOnlyCollection<KpiTrendPoint> pending) BuildTrendSeries(IReadOnlyCollection<Data.Entities.LeaveRequestEntity> records)
    {
        if (!records.Any())
        {
            var now = DateTime.UtcNow;
            return (new[] { new KpiTrendPoint(now, 0) }, new[] { new KpiTrendPoint(now, 0) });
        }

        var grouped = records
            .GroupBy(r => new DateTime(r.SubmittedAtUtc.Year, r.SubmittedAtUtc.Month, r.SubmittedAtUtc.Day))
            .OrderBy(g => g.Key)
            .ToArray();

        var approvals = grouped.Select(g =>
        {
            var total = g.Count();
            var auto = g.Count(r => r.IsAutoApproved);
            var rate = total == 0 ? 0 : (double)auto / total * 100;
            return new KpiTrendPoint(g.Key, Math.Round(rate, 1));
        }).ToArray();

        var pending = grouped.Select(g =>
        {
            var outstanding = g.Count(r => !r.IsAutoApproved && r.ResolvedAtUtc is null);
            return new KpiTrendPoint(g.Key, outstanding);
        }).ToArray();

        return (approvals, pending);
    }
}
