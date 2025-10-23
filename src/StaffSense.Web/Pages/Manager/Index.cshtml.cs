using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using StaffSense.Web.Models;
using StaffSense.Web.Services;

namespace StaffSense.Web.Pages.Manager;

public class IndexModel : PageModel
{
    private readonly ILeaveRequestEvaluator _evaluator;
    private readonly IDemoUserContext _userContext;

    public IndexModel(ILeaveRequestEvaluator evaluator, IDemoUserContext userContext)
    {
        _evaluator = evaluator;
        _userContext = userContext;
    }

    public IReadOnlyCollection<LeaveRequestRecord> Pending { get; private set; } = Array.Empty<LeaveRequestRecord>();

    public IReadOnlyCollection<LeaveRequestRecord> RecentlyClosed { get; private set; } = Array.Empty<LeaveRequestRecord>();

    public IActionResult OnGet()
    {
        if (!EnsureLoggedIn(out var redirect))
        {
            return redirect!;
        }

        LoadData();
        return Page();
    }

    public IActionResult OnPostDecision(Guid requestId, string decision, string? managerNotes)
    {
        if (!EnsureLoggedIn(out var redirect))
        {
            return redirect!;
        }

        if (requestId != Guid.Empty && !string.IsNullOrWhiteSpace(decision))
        {
            var notes = string.IsNullOrWhiteSpace(managerNotes) ? null : managerNotes.Trim();
            _evaluator.RecordManagerDecision(requestId, decision, notes);
        }

        return RedirectToPage();
    }

    private bool EnsureLoggedIn(out IActionResult? redirect)
    {
        var user = _userContext.GetCurrentUser();
        if (user is null)
        {
            redirect = RedirectToPage("/Login/Index", new { returnUrl = Url.Page("/Manager/Index") });
            return false;
        }

        if (!user.IsAdmin && !user.IsManager)
        {
            TempData["AccessMessage"] = "Leave management is limited to managers.";
            redirect = RedirectToPage("/Leave/Index");
            return false;
        }

        redirect = null;
        return true;
    }

    private void LoadData()
    {
        var requests = _evaluator.GetRequests();

        Pending = requests
            .Where(r => r.ResolvedAtUtc is null)
            .OrderByDescending(r => r.SubmittedAtUtc)
            .ToArray();

        RecentlyClosed = requests
            .Where(r => r.ResolvedAtUtc is not null)
            .OrderByDescending(r => r.ResolvedAtUtc)
            .Take(10)
            .ToArray();
    }
}
