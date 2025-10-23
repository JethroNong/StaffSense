using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using StaffSense.Web.Data;
using StaffSense.Web.Models;

namespace StaffSense.Web.Services;

public sealed class ComplianceExpiryMonitorOptions
{
    public int ScanIntervalMinutes { get; set; } = 180;
    public int ExpiryLeadDays { get; set; } = 30;
    public int ReminderCooldownDays { get; set; } = 7;
    public bool EnableNotifications { get; set; } = true;

    internal TimeSpan GetInterval()
    {
        var minutes = ScanIntervalMinutes <= 0 ? 180 : ScanIntervalMinutes;
        return TimeSpan.FromMinutes(Math.Max(15, minutes));
    }
}

public sealed class ComplianceExpiryMonitor : BackgroundService
{
    private const string DefaultTenantId = "demo";

    private readonly IServiceScopeFactory _scopeFactory;
    private readonly IOptions<ComplianceExpiryMonitorOptions> _options;
    private readonly ILogger<ComplianceExpiryMonitor> _logger;

    public ComplianceExpiryMonitor(
        IServiceScopeFactory scopeFactory,
        IOptions<ComplianceExpiryMonitorOptions> options,
        ILogger<ComplianceExpiryMonitor> logger)
    {
        _scopeFactory = scopeFactory;
        _options = options;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var interval = _options.Value.GetInterval();
        _logger.LogInformation("Starting compliance expiry monitor with interval {Interval}.", interval);

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await RunOnceAsync(stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Compliance expiry monitor encountered an error.");
            }

            try
            {
                await Task.Delay(interval, stoppingToken);
            }
            catch (OperationCanceledException)
            {
                break;
            }
        }
    }

    private async Task RunOnceAsync(CancellationToken cancellationToken)
    {
        using var scope = _scopeFactory.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<StaffSenseDbContext>();
        var notifier = scope.ServiceProvider.GetRequiredService<IComplianceNotificationDispatcher>();
        var options = _options.Value;
        var now = DateTime.UtcNow;
        var today = DateOnly.FromDateTime(now);
        var leadDate = options.ExpiryLeadDays <= 0
            ? today
            : today.AddDays(options.ExpiryLeadDays);

        var candidates = await dbContext.ComplianceSnapshots
            .Include(c => c.Employee)
            .Where(c => c.Employee.TenantId == DefaultTenantId && c.ExpiryDate != null)
            .ToListAsync(cancellationToken);

        if (candidates.Count == 0)
        {
            return;
        }

        var notifications = new List<ComplianceExpiryNotification>();
        foreach (var snapshot in candidates)
        {
            var expiry = snapshot.ExpiryDate!.Value;
            var previous = snapshot.Status;
            var status = DetermineStatus(today, leadDate, expiry);

            if (status != previous)
            {
                snapshot.Status = status;
            }

            if (!options.EnableNotifications)
            {
                continue;
            }

            if (status is ComplianceStatus.ExpiringSoon or ComplianceStatus.Missing)
            {
                var shouldNotify = snapshot.LastRemindedAtUtc is null
                    || (now - snapshot.LastRemindedAtUtc.Value).TotalDays >= options.ReminderCooldownDays;

                if (shouldNotify)
                {
                    snapshot.LastRemindedAtUtc = now;
                    notifications.Add(new ComplianceExpiryNotification(
                        snapshot.Employee.EmployeeId,
                        snapshot.Employee.EmployeeName ?? string.Empty,
                        snapshot.Employee.Email ?? string.Empty,
                        snapshot.Document,
                        snapshot.ExpiryDate,
                        snapshot.Importance,
                        status));
                }
            }
        }

        await dbContext.SaveChangesAsync(cancellationToken);

        foreach (var notification in notifications)
        {
            await notifier.PublishAsync(notification, cancellationToken);
        }

        if (notifications.Count > 0)
        {
            _logger.LogInformation("Queued {Count} compliance expiry notifications.", notifications.Count);
        }
    }

    private static ComplianceStatus DetermineStatus(DateOnly today, DateOnly leadDate, DateOnly expiry)
    {
        if (expiry < today)
        {
            return ComplianceStatus.Missing;
        }

        if (expiry <= leadDate)
        {
            return ComplianceStatus.ExpiringSoon;
        }

        return ComplianceStatus.Valid;
    }
}
