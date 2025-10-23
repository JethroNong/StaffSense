using System.Linq;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using StaffSense.Web.Services;

namespace StaffSense.Web.Data;

public sealed class StaffSenseDbSeeder : IHostedService
{
    private static readonly AccountRegistrationInput[] DefaultAccounts =
    {
        new("admin@staffsense.demo", "Admin@123!", "System Admin", "Admin"),
        new("manager@staffsense.demo", "Manager@123!", "Demo Manager", "Manager"),
        new("employee@staffsense.demo", "Employee@123!", "Demo Employee", "Employee")
    };

    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<StaffSenseDbSeeder> _logger;

    public StaffSenseDbSeeder(IServiceProvider serviceProvider, ILogger<StaffSenseDbSeeder> logger)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        try
        {
            using var scope = _serviceProvider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<StaffSenseDbContext>();
            var demoDataProvider = scope.ServiceProvider.GetRequiredService<IDemoDataProvider>();
            var accountService = scope.ServiceProvider.GetRequiredService<IAccountService>();

            var pendingMigrations = await context.Database.GetPendingMigrationsAsync(cancellationToken);
            if (pendingMigrations.Any())
            {
                _logger.LogInformation("Applying {Count} pending database migrations...", pendingMigrations.Count());
            }

            await context.Database.MigrateAsync(cancellationToken);

            var seededEmployees = await context.Employees.AnyAsync(cancellationToken);
            if (!seededEmployees)
            {
                _logger.LogInformation("Seeding default demo dataset into SQL database.");
                demoDataProvider.Refresh();
                _logger.LogInformation("Seeded demo dataset into SQL database.");
            }
            else
            {
                _logger.LogDebug("Employee data detected; skipping demo reseed.");
            }

            await EnsureDefaultAccountsAsync(accountService, cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to seed Staff Sense database.");
        }
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;

    private async Task EnsureDefaultAccountsAsync(IAccountService accountService, CancellationToken cancellationToken)
    {
        foreach (var account in DefaultAccounts)
        {
            if (await accountService.EmailExistsAsync(account.Email, cancellationToken))
            {
                continue;
            }

            var result = await accountService.RegisterAsync(account, cancellationToken);
            if (!result.Succeeded)
            {
                _logger.LogWarning("Unable to create default account {Email}: {Error}", account.Email, result.Error ?? "Unknown error");
            }
            else
            {
                _logger.LogInformation("Provisioned default account {Email} ({Role}).", account.Email, account.Role);
            }
        }
    }
}
