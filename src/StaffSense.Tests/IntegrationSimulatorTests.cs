using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using StaffSense.Web.Data;
using StaffSense.Web.Data.Entities;
using StaffSense.Web.Services;
using Xunit;

public class IntegrationSimulatorTests
{
    private static StaffSenseDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<StaffSenseDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new StaffSenseDbContext(options);
    }

    [Fact]
    public void TriggerAutoRun_PersistsSuccessEvent()
    {
        using var context = CreateContext();
        var simulator = new IntegrationSimulator(context);

        simulator.TriggerAutoRun("Teams", "Leave update pushed", "Manager");

        var evt = context.IntegrationEvents.Single();
        Assert.Equal("Teams", evt.Channel);
        Assert.Equal("Leave update pushed", evt.Message);
        Assert.Equal("Manager", evt.ActorRole);
        Assert.True(evt.Success);
        Assert.True(evt.TimestampUtc <= DateTime.UtcNow);
    }

    [Fact]
    public void ToggleOutage_RecordsStateAndCreatesSystemEvent()
    {
        using var context = CreateContext();
        var simulator = new IntegrationSimulator(context);

        simulator.ToggleOutage(true, "Admin");

        var state = context.IntegrationState.Single();
        Assert.True(state.OutageMode);
        Assert.NotNull(state.LastFailureUtc);

        var evt = context.IntegrationEvents.Single();
        Assert.Equal("System", evt.Channel);
        Assert.Equal("Admin", evt.ActorRole);
        Assert.True(evt.Success);
    }

    [Fact]
    public void GetEvents_AppliesAllFilters()
    {
        using var context = CreateContext();
        context.IntegrationEvents.AddRange(
            new IntegrationEventEntity
            {
                Channel = "Teams",
                Message = "Recent success",
                Success = true,
                ActorRole = "Manager",
                TimestampUtc = DateTime.UtcNow.AddMinutes(-10)
            },
            new IntegrationEventEntity
            {
                Channel = "Webhook",
                Message = "Recent failure",
                Success = false,
                ActorRole = "Admin",
                TimestampUtc = DateTime.UtcNow.AddMinutes(-20)
            },
            new IntegrationEventEntity
            {
                Channel = "Teams",
                Message = "Stale success",
                Success = true,
                ActorRole = "Manager",
                TimestampUtc = DateTime.UtcNow.AddHours(-5)
            });
        context.SaveChanges();

        var simulator = new IntegrationSimulator(context);

        var result = simulator.GetEvents(new IntegrationEventQuery(
            Channel: "Teams",
            Success: true,
            Lookback: TimeSpan.FromHours(1),
            ActorRole: "Manager"));

        var evt = Assert.Single(result);
        Assert.Equal("Recent success", evt.Message);
    }

    [Fact]
    public void TriggerAutoRun_WhenOutage_ShouldPersistFailure()
    {
        using var context = CreateContext();
        var simulator = new IntegrationSimulator(context);

        simulator.ToggleOutage(true, "Admin");
        simulator.TriggerAutoRun("Webhook", "Payload sent", "Admin");

        var events = context.IntegrationEvents
            .OrderBy(e => e.TimestampUtc)
            .ToArray();

        var systemEvent = Assert.Single(events, e => e.Channel == "System");
        Assert.True(systemEvent.Success);

        var failureEvent = Assert.Single(events, e => e.Channel == "Webhook");
        Assert.False(failureEvent.Success);
        Assert.Equal("Admin", failureEvent.ActorRole);
    }

    [Fact]
    public void TriggerAutoRun_RemovesEventsOlderThanRetention()
    {
        using var context = CreateContext();
        context.IntegrationEvents.Add(new IntegrationEventEntity
        {
            Channel = "Teams",
            Message = "Very old",
            Success = true,
            ActorRole = "Manager",
            TimestampUtc = DateTime.UtcNow.AddDays(-30)
        });
        context.SaveChanges();

        var simulator = new IntegrationSimulator(context);
        simulator.TriggerAutoRun("Teams", "Fresh", "Manager");

        Assert.DoesNotContain(context.IntegrationEvents, e => e.Message == "Very old");
        Assert.Contains(context.IntegrationEvents, e => e.Message == "Fresh");
    }
}

