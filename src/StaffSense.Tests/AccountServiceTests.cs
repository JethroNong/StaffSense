using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using StaffSense.Web.Data;
using StaffSense.Web.Services;
using Xunit;

public class AccountServiceTests
{
    [Fact]
    public async Task RegisterAsync_CreatesAccountAndAllowsAuthentication()
    {
        await using var context = CreateContext();
        var service = CreateService(context);

        var registerResult = await service.RegisterAsync(new AccountRegistrationInput(
            Email: "tester@staffsense.demo",
            Password: "Test123!",
            DisplayName: "Test User",
            Role: "Employee"),
            CancellationToken.None);

        Assert.True(registerResult.Succeeded);
        Assert.NotNull(registerResult.User);
        Assert.Equal("tester@staffsense.demo", registerResult.User!.Email);

        var authResult = await service.AuthenticateAsync("tester@staffsense.demo", "Test123!", CancellationToken.None);
        Assert.True(authResult.Succeeded);
        Assert.NotNull(authResult.User);
        Assert.Equal("Employee", authResult.User!.Role);
    }

    [Fact]
    public async Task RegisterAsync_PreventsDuplicateEmail()
    {
        await using var context = CreateContext();
        var service = CreateService(context);

        await service.RegisterAsync(new AccountRegistrationInput("dupe@staffsense.demo", "Secret123!", "First", "Manager"), CancellationToken.None);
        var duplicate = await service.RegisterAsync(new AccountRegistrationInput("dupe@staffsense.demo", "Secret123!", "Second", "Manager"), CancellationToken.None);

        Assert.False(duplicate.Succeeded);
        Assert.Contains("already exists", duplicate.Error, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task AuthenticateAsync_FailsForWrongPassword()
    {
        await using var context = CreateContext();
        var service = CreateService(context);

        await service.RegisterAsync(new AccountRegistrationInput("auth@staffsense.demo", "Secret123!", "Auth User", "Admin"), CancellationToken.None);
        var result = await service.AuthenticateAsync("auth@staffsense.demo", "WrongPassword", CancellationToken.None);

        Assert.False(result.Succeeded);
    }

    private static StaffSenseDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<StaffSenseDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new StaffSenseDbContext(options);
    }

    private static AccountService CreateService(StaffSenseDbContext context)
        => new(context, NullLogger<AccountService>.Instance);
}
