using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using NCLims.Business.Identity;

namespace NCLims.App.Areas.Identity.Pages.Account.Manage;

public class TwoFactorAuthenticationModel : PageModel
{
    private const string AuthenicatorUriFormat = "otpauth://totp/{0}:{1}?secret={2}&issuer={0}";

    private IIdentityService _identityService { get; set; }

    public TwoFactorAuthenticationModel(IIdentityService identityService)
    {
        _identityService = identityService;
    }
    public bool HasAuthenticator { get; set; }

    public int RecoveryCodesLeft { get; set; }

    [BindProperty]
    public bool Is2faEnabled { get; set; }

    public bool IsMachineRemembered { get; set; }

    [TempData]
    public string StatusMessage { get; set; }

    public async Task<IActionResult> OnGet()
    {
        var user = await _identityService.GetUser(User);
        if (user == null)
        {
            return NotFound();
        }

        HasAuthenticator = !string.IsNullOrEmpty(await _identityService.GetAuthenticatorKeyAsync(user));
        Is2faEnabled = await _identityService.GetTwoFactorEnabledAsync(user);
        IsMachineRemembered = await _identityService.IsTwoFactorClientRememberedAsync(user);
        RecoveryCodesLeft = await _identityService.CountRecoveryCodesAsync(user);

        return Page();
    }

    public async Task<IActionResult> OnPost()
    {
        var user = await _identityService.GetUser(User);
        if (user == null)
        {
            return NotFound();
        }

        await _identityService.ForgetTwoFactorClientAsync();
        StatusMessage = "The current browser has been forgotten. When you login again from this browser you will be prompted for your 2fa code.";
        return RedirectToPage();
    }
}