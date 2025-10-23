using System;
using System.Collections.Generic;

using Microsoft.AspNetCore.Mvc.RazorPages;

namespace StaffSense.Web.Pages.Settings;

public class IndexModel : PageModel
{
    public CompanyProfileViewModel Company { get; private set; } = default!;
    public UserPreferencesViewModel UserPreferences { get; private set; } = default!;
    public IReadOnlyCollection<IntegrationConnector> Integrations { get; private set; } = Array.Empty<IntegrationConnector>();

    public void OnGet()
    {
        Company = new CompanyProfileViewModel
        {
            CompanyName = "Staff Sense Demo Co.",
            LegalName = "Staff Sense Demonstration Company (Pty) Ltd",
            Industry = "Workforce Automation & Compliance",
            Headquarters = "Cape Town, South Africa",
            FoundedYear = 2018,
            Employees = 185,
            MissionStatement = "Empower operations teams with intelligent, compliant workforce decisions in minutes, not days.",
            VisionStatement = "A world where every manager can action people decisions with confidence and context at their fingertips.",
            Website = "https://demo.staffsense.local",
            PrimaryContactEmail = "hello@staffsense.local",
            SupportEmail = "support@staffsense.local",
            BillingEmail = "billing@staffsense.local",
            PhoneNumber = "+27 87 123 4567",
            RegistrationNumber = "2018/045678/07",
            TaxNumber = "ZA-455-882-19",
            BrandPrimaryColor = "#1D4ED8",
            BrandSecondaryColor = "#0F172A",
            BrandAccentColor = "#F97316",
            OperatingRegions = new[] { "South Africa", "Namibia", "Botswana", "United Kingdom" },
            CoreValues = new[]
            {
                "Compliance without compromise",
                "Clarity in every approval",
                "Empathy for employees",
                "Operational excellence"
            },
            OfficeLocations = new List<OfficeLocation>
            {
                new("Cape Town HQ", "8 Signal Hill Road, Waterfront, Cape Town", "+27 21 555 9012", "SAST"),
                new("Johannesburg Service Centre", "45 Rivonia Road, Sandton, Johannesburg", "+27 11 345 7788", "SAST"),
                new("London Delivery Hub", "Level 4, 140 Bishopsgate, London", "+44 20 3808 1122", "GMT")
            },
            KeyContacts = new List<KeyContact>
            {
                new("Naledi Mokoena", "Chief Executive Officer", "naledi@staffsense.local", "+27 82 100 3000"),
                new("Hassan Patel", "Chief Operations Officer", "hassan@staffsense.local", "+27 83 455 7799"),
                new("Sofia Daniels", "Head of Customer Success", "sofia@staffsense.local", "+44 7700 900123")
            }
        };

        UserPreferences = new UserPreferencesViewModel
        {
            DailyDigestEnabled = true,
            DigestDeliveryTime = new TimeOnly(7, 30),
            EscalationAlerts = true,
            ComplianceAlerts = true,
            ExperimentalFeatures = false,
            Theme = "System",
            DashboardLanding = "Operations Overview",
            NotificationChannels = new[] { "Email", "Microsoft Teams" },
            Language = "English (UK)",
            WeekStartsOn = DayOfWeek.Monday,
            Timezone = "Africa/Johannesburg"
        };

        Integrations = new List<IntegrationConnector>
        {
            new(
                Name: "Microsoft Teams",
                Type: "Collaboration",
                Status: IntegrationStatus.Connected,
                LastSync: DateTime.UtcNow.AddMinutes(-12),
                Owner: "Sofia Daniels",
                Environment: "Production",
                Notes: "Auto-posts escalation summaries to #ops-escalations"),
            new(
                Name: "Workday",
                Type: "HRIS",
                Status: IntegrationStatus.RequiresAttention,
                LastSync: DateTime.UtcNow.AddHours(-5),
                Owner: "Hassan Patel",
                Environment: "Sandbox",
                Notes: "Pending refresh token rotation before go-live"),
            new(
                Name: "SAP SuccessFactors",
                Type: "Payroll",
                Status: IntegrationStatus.Connecting,
                LastSync: null,
                Owner: "Naledi Mokoena",
                Environment: "UAT",
                Notes: "Webhook URL provisioned; awaiting IP safelist"),
            new(
                Name: "Amazon S3",
                Type: "Storage",
                Status: IntegrationStatus.Connected,
                LastSync: DateTime.UtcNow.AddMinutes(-2),
                Owner: "Platform Ops",
                Environment: "Production",
                Notes: "Archiving compliance attachments nightly"),
        };
    }

    public sealed record CompanyProfileViewModel
    {
        public string CompanyName { get; init; } = string.Empty;
        public string LegalName { get; init; } = string.Empty;
        public string Industry { get; init; } = string.Empty;
        public string Headquarters { get; init; } = string.Empty;
        public int FoundedYear { get; init; }
            = 0;
        public int Employees { get; init; }
            = 0;
        public string MissionStatement { get; init; } = string.Empty;
        public string VisionStatement { get; init; } = string.Empty;
        public string Website { get; init; } = string.Empty;
        public string PrimaryContactEmail { get; init; } = string.Empty;
        public string SupportEmail { get; init; } = string.Empty;
        public string BillingEmail { get; init; } = string.Empty;
        public string PhoneNumber { get; init; } = string.Empty;
        public string RegistrationNumber { get; init; } = string.Empty;
        public string TaxNumber { get; init; } = string.Empty;
        public string BrandPrimaryColor { get; init; } = "#1D4ED8";
        public string BrandSecondaryColor { get; init; } = "#0F172A";
        public string BrandAccentColor { get; init; } = "#F97316";
        public IReadOnlyCollection<string> OperatingRegions { get; init; } = Array.Empty<string>();
        public IReadOnlyCollection<string> CoreValues { get; init; } = Array.Empty<string>();
        public IReadOnlyCollection<OfficeLocation> OfficeLocations { get; init; } = Array.Empty<OfficeLocation>();
        public IReadOnlyCollection<KeyContact> KeyContacts { get; init; } = Array.Empty<KeyContact>();
    }

    public sealed record UserPreferencesViewModel
    {
        public bool DailyDigestEnabled { get; init; }
            = true;
        public TimeOnly DigestDeliveryTime { get; init; }
            = new(8, 0);
        public bool EscalationAlerts { get; init; }
            = true;
        public bool ComplianceAlerts { get; init; }
            = true;
        public bool ExperimentalFeatures { get; init; }
            = false;
        public string Theme { get; init; } = "System";
        public string DashboardLanding { get; init; } = "Operations Overview";
        public IReadOnlyCollection<string> NotificationChannels { get; init; } = Array.Empty<string>();
        public string Language { get; init; } = "English (UK)";
        public DayOfWeek WeekStartsOn { get; init; } = DayOfWeek.Monday;
        public string Timezone { get; init; } = "Africa/Johannesburg";
    }

    public sealed record OfficeLocation(string Name, string Address, string Phone, string Timezone);

    public sealed record KeyContact(string Name, string Role, string Email, string Phone);

    public sealed record IntegrationConnector(
        string Name,
        string Type,
        IntegrationStatus Status,
        DateTime? LastSync,
        string Owner,
        string Environment,
        string Notes);

    public enum IntegrationStatus
    {
        Connected,
        Connecting,
        RequiresAttention,
        Disconnected
    }
}
