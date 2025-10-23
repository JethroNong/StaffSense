using Microsoft.Extensions.Logging;
using StaffSense.Web.Models;

namespace StaffSense.Web.Services;

public interface IComplianceNotificationDispatcher
{
    Task PublishAsync(ComplianceExpiryNotification notification, CancellationToken cancellationToken = default);
}

public sealed record ComplianceExpiryNotification(
    string EmployeeId,
    string EmployeeName,
    string EmployeeEmail,
    string Document,
    DateOnly? ExpiryDate,
    int Importance,
    ComplianceStatus Status);

public sealed class LoggingComplianceNotificationDispatcher : IComplianceNotificationDispatcher
{
    private readonly ILogger<LoggingComplianceNotificationDispatcher> _logger;

    public LoggingComplianceNotificationDispatcher(ILogger<LoggingComplianceNotificationDispatcher> logger)
    {
        _logger = logger;
    }

    public Task PublishAsync(ComplianceExpiryNotification notification, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation(
            "Compliance expiry notification queued for {Employee} ({Email}) - Document {Document} expires on {ExpiryDate} (status {Status}).",
            notification.EmployeeName,
            notification.EmployeeEmail,
            notification.Document,
            notification.ExpiryDate?.ToString("yyyy-MM-dd") ?? "n/a",
            notification.Status);

        return Task.CompletedTask;
    }
}
