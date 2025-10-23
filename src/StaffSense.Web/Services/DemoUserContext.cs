using System.Text.Json;
using StaffSense.Web.Models;

namespace StaffSense.Web.Services;

public interface IDemoUserContext
{
    DemoUser? GetCurrentUser();
    void SetCurrentUser(DemoUser user);
    void Clear();
}

public sealed class DemoUserContext : IDemoUserContext
{
    private const string SessionKey = "StaffSense.DemoUser";
    private readonly IHttpContextAccessor _httpContextAccessor;

    public DemoUserContext(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public DemoUser? GetCurrentUser()
    {
        var session = _httpContextAccessor.HttpContext?.Session;
        if (session is null)
        {
            return null;
        }

        if (!session.TryGetValue(SessionKey, out var payload))
        {
            return null;
        }

        try
        {
            return JsonSerializer.Deserialize<DemoUser>(payload);
        }
        catch
        {
            session.Remove(SessionKey);
            return null;
        }
    }

    public void SetCurrentUser(DemoUser user)
    {
        var session = _httpContextAccessor.HttpContext?.Session;
        if (session is null)
        {
            return;
        }

        var payload = JsonSerializer.SerializeToUtf8Bytes(user);
        session.Set(SessionKey, payload);
    }

    public void Clear()
    {
        var session = _httpContextAccessor.HttpContext?.Session;
        session?.Remove(SessionKey);
    }
}
