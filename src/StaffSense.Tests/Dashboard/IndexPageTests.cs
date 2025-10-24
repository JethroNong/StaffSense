using Microsoft.AspNetCore.Mvc.Routing;
using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using StaffSense.Web.Data;
using StaffSense.Web.Data.Entities;
using StaffSense.Web.Models;
using StaffSense.Web.Pages;
using StaffSense.Web.Services;
using Xunit;

namespace StaffSense.Tests.Dashboard;

public class IndexPageTests
{
    [Fact]
    public void OnGet_InvalidChannel_SetsWarningAndDefaults()
    {
        using var context = CreateContext();
        SeedIntegrationEvents(context);

        var pageModel = CreatePageModel(context);
        pageModel.IntegrationChannel = "Unknown";

        pageModel.OnGet();

        Assert.Null(pageModel.IntegrationChannel);
        Assert.False(pageModel.HasActiveIntegrationFilters);
        Assert.False(string.IsNullOrWhiteSpace(pageModel.IntegrationFilterMessage));
        Assert.Contains("not available", pageModel.IntegrationFilterMessage!, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void OnGet_InvalidLookback_ResetsToDefault()
    {
        using var context = CreateContext();
        SeedIntegrationEvents(context);

        var pageModel = CreatePageModel(context);
        pageModel.IntegrationLookbackHours = 2;

        pageModel.OnGet();

        Assert.Equal(24, pageModel.IntegrationLookbackHours);
        Assert.False(pageModel.HasActiveIntegrationFilters);
        Assert.False(string.IsNullOrWhiteSpace(pageModel.IntegrationFilterMessage));
        Assert.Contains("unsupported", pageModel.IntegrationFilterMessage!, StringComparison.OrdinalIgnoreCase);
    }

    private static IndexModel CreatePageModel(StaffSenseDbContext context)
    {
        var pulseService = new FakePulseService();
        var simulator = new IntegrationSimulator(context);
        var userContext = new FakeUserContext();

        var model = new IndexModel(pulseService, simulator, userContext, context);
        ConfigurePage(model);
        return model;
    }

    private static StaffSenseDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<StaffSenseDbContext>()
            .UseInMemoryDatabase($"dashboard-index-{Guid.NewGuid():N}")
            .Options;

        return new StaffSenseDbContext(options);
    }

    private static void SeedIntegrationEvents(StaffSenseDbContext context)
    {
        context.IntegrationEvents.Add(new IntegrationEventEntity
        {
            Channel = "Teams",
            Message = "Test alert",
            Success = true,
            ActorRole = "System",
            TimestampUtc = DateTime.UtcNow
        });

        context.SaveChanges();
    }

    private static void ConfigurePage(PageModel page)
    {
        var httpContext = new DefaultHttpContext();
        page.PageContext = new PageContext(new ActionContext(httpContext, new RouteData(), new PageActionDescriptor()))
        {
            HttpContext = httpContext
        };
        page.TempData = new TempDataDictionary(httpContext, new TestTempDataProvider());
        page.Url = new FakeUrlHelper(page.PageContext);
    }

    private sealed class FakePulseService : IAnalyticsPulseService
    {
        public DashboardPulse GetPulse()
            => new DashboardPulse(0, 0, 0, Array.Empty<KpiTrendPoint>(), Array.Empty<KpiTrendPoint>());
    }

    private sealed class FakeUserContext : IDemoUserContext
    {
        private DemoUser? _current = new("Admin", "Demo Admin");

        public DemoUser? GetCurrentUser() => _current;

        public void SetCurrentUser(DemoUser user) => _current = user;

        public void Clear() => _current = null;
    }

    private sealed class FakeUrlHelper : IUrlHelper
    {
        public FakeUrlHelper(ActionContext actionContext)
        {
            ActionContext = actionContext;
        }

        public ActionContext ActionContext { get; }

        public string? Action(UrlActionContext actionContext) => "/";

        public string? Content(string? contentPath) => contentPath;

        public bool IsLocalUrl(string? url) => true;

        public string? Link(string? routeName, object? values) => "/";

        public string? RouteUrl(UrlRouteContext routeContext) => "/";
    }
    private sealed class TestTempDataProvider : ITempDataProvider
    {
        private readonly Dictionary<string, object?> _store = new();

        public IDictionary<string, object?> LoadTempData(HttpContext context) => _store;

        public void SaveTempData(HttpContext context, IDictionary<string, object?> values)
        {
            foreach (var (key, value) in values)
            {
                _store[key] = value;
            }
        }
    }
}

