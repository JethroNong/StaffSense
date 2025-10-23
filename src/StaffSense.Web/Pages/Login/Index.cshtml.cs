using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using StaffSense.Web.Models;
using StaffSense.Web.Services;

namespace StaffSense.Web.Pages.Login;

public class IndexModel : PageModel
{
    private readonly IDemoUserContext _userContext;
    private readonly IAccountService _accountService;

    public IndexModel(IDemoUserContext userContext, IAccountService accountService)
    {
        _userContext = userContext;
        _accountService = accountService;
    }

    [BindProperty]
    public LoginInput Input { get; set; } = new();

    [BindProperty(SupportsGet = true)]
    public string? ReturnUrl { get; set; }
        = null;

    public DemoUser? CurrentUser { get; private set; }
        = null;

    public void OnGet()
    {
        CurrentUser = _userContext.GetCurrentUser();
    }

    public async Task<IActionResult> OnPostAsync(CancellationToken cancellationToken)
    {
        CurrentUser = _userContext.GetCurrentUser();

        if (!ModelState.IsValid)
        {
            return Page();
        }

        var result = await _accountService.AuthenticateAsync(Input.Email, Input.Password, cancellationToken);
        if (!result.Succeeded || result.User is null)
        {
            ModelState.AddModelError(string.Empty, result.Error ?? "Invalid email or password.");
            return Page();
        }

        _userContext.SetCurrentUser(result.User.ToDemoUser());

        var redirect = string.IsNullOrWhiteSpace(ReturnUrl) ? Url.Page("/Index") : ReturnUrl;
        return Redirect(redirect ?? "/");
    }

    public IActionResult OnPostLogout()
    {
        _userContext.Clear();
        return RedirectToPage();
    }

    public sealed class LoginInput
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        [DataType(DataType.Password)]
        [MinLength(6)]
        public string Password { get; set; } = string.Empty;
    }
}
