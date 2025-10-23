using System.Text.Json.Serialization;

namespace StaffSense.Web.Models;

public sealed class DemoUser
{
    [JsonConstructor]
    public DemoUser(string role, string displayName, string? email = null)
    {
        Role = role;
        DisplayName = displayName;
        Email = email ?? string.Empty;
    }

    public string Role { get; }

    public string DisplayName { get; }

    public string Email { get; }

    public bool IsAdmin => string.Equals(Role, "Admin", StringComparison.OrdinalIgnoreCase);
    public bool IsManager => string.Equals(Role, "Manager", StringComparison.OrdinalIgnoreCase);
    public bool IsEmployee => string.Equals(Role, "Employee", StringComparison.OrdinalIgnoreCase);
}
