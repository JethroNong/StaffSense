using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using StaffSense.Web.Data;
using StaffSense.Web.Data.Entities;
using StaffSense.Web.Models;

namespace StaffSense.Web.Services;

public interface IAccountService
{
    IReadOnlyCollection<AccountRoleOption> GetAvailableRoles();
    Task<bool> EmailExistsAsync(string email, CancellationToken cancellationToken = default);
    Task<AccountOperationResult> RegisterAsync(AccountRegistrationInput input, CancellationToken cancellationToken = default);
    Task<AccountOperationResult> AuthenticateAsync(string email, string password, CancellationToken cancellationToken = default);
}

public sealed record AccountRoleOption(string Role, string Description);

public sealed record AccountUser(int Id, string Email, string DisplayName, string Role)
{
    public DemoUser ToDemoUser() => new(Role, DisplayName, Email);
}

public sealed record AccountRegistrationInput(string Email, string Password, string DisplayName, string Role);

public sealed record AccountOperationResult(bool Succeeded, AccountUser? User, string? Error)
{
    public static AccountOperationResult Success(AccountUser user) => new(true, user, null);
    public static AccountOperationResult Failure(string error) => new(false, null, error);
}

public sealed class AccountService : IAccountService
{
    private static readonly AccountRoleOption[] DefaultRoles =
    {
        new("Admin", "Full access to staff management and compliance"),
        new("Manager", "Manage teams, approvals, and compliance tasks"),
        new("Employee", "View personal information and submit requests")
    };

    private const string DefaultTenantId = "demo";

    private readonly StaffSenseDbContext _dbContext;
    private readonly ILogger<AccountService> _logger;
    private readonly IPasswordHasher<UserAccountEntity> _passwordHasher;

    public AccountService(StaffSenseDbContext dbContext, ILogger<AccountService> logger)
    {
        _dbContext = dbContext;
        _logger = logger;
        _passwordHasher = new PasswordHasher<UserAccountEntity>();
    }

    public IReadOnlyCollection<AccountRoleOption> GetAvailableRoles() => DefaultRoles;

    public async Task<bool> EmailExistsAsync(string email, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(email))
        {
            return false;
        }

        var normalized = NormalizeEmail(email);
        return await _dbContext.UserAccounts
            .AsNoTracking()
            .AnyAsync(u => u.TenantId == DefaultTenantId && u.NormalizedEmail == normalized, cancellationToken);
    }

    public async Task<AccountOperationResult> RegisterAsync(AccountRegistrationInput input, CancellationToken cancellationToken = default)
    {
        if (!IsValidRole(input.Role))
        {
            return AccountOperationResult.Failure("Selected role is not permitted.");
        }

        if (string.IsNullOrWhiteSpace(input.Email) || string.IsNullOrWhiteSpace(input.Password))
        {
            return AccountOperationResult.Failure("Email and password are required.");
        }

        var normalizedEmail = NormalizeEmail(input.Email);
        if (await _dbContext.UserAccounts.AnyAsync(u => u.TenantId == DefaultTenantId && u.NormalizedEmail == normalizedEmail, cancellationToken))
        {
            return AccountOperationResult.Failure("An account with this email already exists.");
        }

        var displayName = string.IsNullOrWhiteSpace(input.DisplayName)
            ? input.Email.Split('@').FirstOrDefault() ?? "User"
            : input.DisplayName.Trim();

        var account = new UserAccountEntity
        {
            TenantId = DefaultTenantId,
            Email = input.Email.Trim(),
            NormalizedEmail = normalizedEmail,
            DisplayName = displayName,
            Role = input.Role,
            CreatedAtUtc = DateTime.UtcNow
        };

        account.PasswordHash = _passwordHasher.HashPassword(account, input.Password);

        _dbContext.UserAccounts.Add(account);
        await _dbContext.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Created new account {Email} with role {Role}.", account.Email, account.Role);
        return AccountOperationResult.Success(MapToUser(account));
    }

    public async Task<AccountOperationResult> AuthenticateAsync(string email, string password, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
        {
            return AccountOperationResult.Failure("Email and password are required.");
        }

        var normalized = NormalizeEmail(email);
        var account = await _dbContext.UserAccounts
            .FirstOrDefaultAsync(u => u.TenantId == DefaultTenantId && u.NormalizedEmail == normalized, cancellationToken);

        if (account is null)
        {
            return AccountOperationResult.Failure("Invalid email or password.");
        }

        var verification = _passwordHasher.VerifyHashedPassword(account, account.PasswordHash, password);
        if (verification == PasswordVerificationResult.Failed)
        {
            return AccountOperationResult.Failure("Invalid email or password.");
        }

        if (verification == PasswordVerificationResult.SuccessRehashNeeded)
        {
            account.PasswordHash = _passwordHasher.HashPassword(account, password);
        }

        account.LastLoginAtUtc = DateTime.UtcNow;
        account.UpdatedAtUtc = DateTime.UtcNow;
        await _dbContext.SaveChangesAsync(cancellationToken);

        return AccountOperationResult.Success(MapToUser(account));
    }

    private static string NormalizeEmail(string email) => email.Trim().ToUpperInvariant();

    private static bool IsValidRole(string role)
        => DefaultRoles.Any(option => string.Equals(option.Role, role, StringComparison.OrdinalIgnoreCase));

    private static AccountUser MapToUser(UserAccountEntity entity)
        => new(entity.Id, entity.Email, entity.DisplayName, entity.Role);
}
