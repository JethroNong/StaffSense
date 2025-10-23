using Microsoft.EntityFrameworkCore;
using StaffSense.Web.Data;
using StaffSense.Web.Data.Entities;
using StaffSense.Web.Models;

namespace StaffSense.Web.Services;

public interface IIntegrationSimulator
{
    IReadOnlyCollection<IntegrationEvent> GetEvents(IntegrationEventQuery? query = null);
    IntegrationStatus GetStatus();
    void TriggerAutoRun(string channel, string message, string? actorRole = null);
    void ToggleOutage(bool enabled, string? actorRole = null);
}

public sealed record IntegrationEvent(DateTime TimestampUtc, string Channel, string Message, bool Success, string ActorRole);

public sealed record IntegrationStatus(bool OutageMode, DateTime? LastFailureUtc, int EventsSentLastHour, int FailuresLastHour);

public sealed record IntegrationEventQuery(string? Channel = null, bool? Success = null, TimeSpan? Lookback = null, string? ActorRole = null);

public sealed class IntegrationSimulator : IIntegrationSimulator
{
    private readonly StaffSenseDbContext _dbContext;

    public IntegrationSimulator(StaffSenseDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public IReadOnlyCollection<IntegrationEvent> GetEvents(IntegrationEventQuery? query = null)
    {
        query ??= new IntegrationEventQuery();

        var lookbackUtc = query.Lookback.HasValue ? DateTime.UtcNow.Subtract(query.Lookback.Value) : (DateTime?)null;

        var eventsQuery = _dbContext.IntegrationEvents
            .AsNoTracking()
            .OrderByDescending(e => e.TimestampUtc)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(query.Channel))
        {
            eventsQuery = eventsQuery.Where(e => e.Channel == query.Channel);
        }

        if (query.Success.HasValue)
        {
            eventsQuery = eventsQuery.Where(e => e.Success == query.Success.Value);
        }

        if (lookbackUtc.HasValue)
        {
            eventsQuery = eventsQuery.Where(e => e.TimestampUtc >= lookbackUtc.Value);
        }

        if (!string.IsNullOrWhiteSpace(query.ActorRole))
        {
            eventsQuery = eventsQuery.Where(e => e.ActorRole == query.ActorRole);
        }

        return eventsQuery
            .Take(100)
            .Select(e => new IntegrationEvent(e.TimestampUtc, e.Channel, e.Message, e.Success, e.ActorRole))
            .ToArray();
    }

    public IntegrationStatus GetStatus()
    {
        var state = EnsureState();
        var horizon = DateTime.UtcNow.AddHours(-1);

        var recentEvents = _dbContext.IntegrationEvents
            .AsNoTracking()
            .Where(e => e.TimestampUtc >= horizon)
            .ToArray();

        var total = recentEvents.Length;
        var failures = recentEvents.Count(e => !e.Success);

        return new IntegrationStatus(state.OutageMode, state.LastFailureUtc, total, failures);
    }

    public void TriggerAutoRun(string channel, string message, string? actorRole = null)
    {
        var now = DateTime.UtcNow;
        var state = EnsureState();
        var success = !state.OutageMode || string.Equals(channel, "System", StringComparison.OrdinalIgnoreCase);

        var entity = new IntegrationEventEntity
        {
            Channel = channel,
            Message = message,
            ActorRole = actorRole ?? string.Empty,
            Success = success,
            TimestampUtc = now
        };

        _dbContext.IntegrationEvents.Add(entity);
        _dbContext.SaveChanges();

        PurgeOldEvents();
    }

    public void ToggleOutage(bool enabled, string? actorRole = null)
    {
        var state = EnsureState();
        state.OutageMode = enabled;
        if (enabled)
        {
            state.LastFailureUtc = DateTime.UtcNow;
        }
        _dbContext.SaveChanges();

        if (enabled)
        {
            TriggerAutoRun("System", "External endpoint outage triggered", actorRole);
        }
        else
        {
            TriggerAutoRun("System", "External endpoint recovered", actorRole);
        }
    }

    private IntegrationStateEntity EnsureState()
    {
        var state = _dbContext.IntegrationState.FirstOrDefault();
        if (state is not null)
        {
            return state;
        }

        state = new IntegrationStateEntity { Id = IntegrationStateEntity.DefaultId, OutageMode = false };
        _dbContext.IntegrationState.Add(state);
        _dbContext.SaveChanges();
        return state;
    }

    private void PurgeOldEvents()
    {
        var cutoff = DateTime.UtcNow.AddDays(-14);
        var old = _dbContext.IntegrationEvents
            .Where(e => e.TimestampUtc < cutoff)
            .ToArray();

        if (old.Length == 0)
        {
            return;
        }

        _dbContext.IntegrationEvents.RemoveRange(old);
        _dbContext.SaveChanges();
    }
}
