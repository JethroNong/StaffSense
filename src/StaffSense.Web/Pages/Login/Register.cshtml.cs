using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using StaffSense.Web.Services;

namespace StaffSense.Web.Pages.Login;

public class RegisterModel : PageModel
{
    private readonly IAccountService _accountService;
    private readonly IDemoUserContext _userContext;

    public RegisterModel(IAccountService accountService, IDemoUserContext userContext)
    {
        _accountService = accountService;
        _userContext = userContext;
    }

    [BindProperty]
    public RegisterInput Input { get; set; } = new();

    [BindProperty(SupportsGet = true)]
    public string? ReturnUrl { get; set; }
        = null;

    public IReadOnlyCollection<AccountRoleOption> AvailableRoles { get; private set; }
        = Array.Empty<AccountRoleOption>();

    public void OnGet()
    {
        AvailableRoles = _accountService.GetAvailableRoles();
    }

    public async Task<IActionResult> OnPostAsync(CancellationToken cancellationToken)
    {
        AvailableRoles = _accountService.GetAvailableRoles();

        if (!ModelState.IsValid)
        {
            return Page();
        }

        if (!string.Equals(Input.Password, Input.ConfirmPassword, StringComparison.Ordinal))
        {
            ModelState.AddModelError(nameof(Input.ConfirmPassword), "Passwords do not match.");
            return Page();
        }

        var result = await _accountService.RegisterAsync(new AccountRegistrationInput(Input.Email, Input.Password, Input.DisplayName, Input.Role), cancellationToken);
        if (!result.Succeeded || result.User is null)
        {
            ModelState.AddModelError(string.Empty, result.Error ?? "Unable to create the account.");
            return Page();
        }

        _userContext.SetCurrentUser(result.User.ToDemoUser());
        var redirect = string.IsNullOrWhiteSpace(ReturnUrl) ? Url.Page("/Index") : ReturnUrl;
        return Redirect(redirect ?? "/");
    }

    public sealed class RegisterInput
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Display(Name = "Display name")]
        [MaxLength(100)]
        public string DisplayName { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Role")]
        public string Role { get; set; } = "Employee";

        [Required]
        [DataType(DataType.Password)]
        [MinLength(6)]
        public string Password { get; set; } = string.Empty;

        [Required]
        [DataType(DataType.Password)]
        [Display(Name = "Confirm password")]
        public string ConfirmPassword { get; set; } = string.Empty;
    }
}
