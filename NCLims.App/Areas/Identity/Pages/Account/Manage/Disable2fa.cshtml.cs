using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using NCLims.Business.Identity;

namespace NCLims.App.Areas.Identity.Pages.Account.Manage;

public class Disable2faModel : PageModel
{
    [TempData]
    public string StatusMessage { get; set; }

    private IIdentityService _identityService { get; set; }

    public Disable2faModel(IIdentityService identityService)
    {
        _identityService = identityService;
    }
    public async Task<IActionResult> OnGet()
    {
        var user = await _identityService.GetUser(User);
        if (user == null)
        {
            return NotFound();
        }

        if (!await _identityService.GetTwoFactorEnabledAsync(user))
        {
            throw new InvalidOperationException($"Cannot disable 2FA for user with email '{user.Email}' as it's not currently enabled.");
        }

        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        var user = await _identityService.GetUser(User);
        if (user == null)
        {
            return NotFound();
        }

        var disable2faResult = await _identityService.SetTwoFactorEnabledAsync(user, false);
        if (!disable2faResult)
        {
            throw new InvalidOperationException($"Unexpected error occurred disabling 2FA for user with email '{user.Email}'.");
        }

        StatusMessage = "2fa has been disabled. You can reenable 2fa when you setup an authenticator app";
        return RedirectToPage("./TwoFactorAuthentication");
    }
}