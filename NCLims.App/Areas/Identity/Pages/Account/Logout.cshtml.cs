using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using NCLims.Business.Identity;

namespace NCLims.App.Areas.Identity.Pages.Account;

[AllowAnonymous]
public class LogoutModel : PageModel
{

    private IIdentityService _identityService { get; set; }
    public LogoutModel(IIdentityService identityService)
    {
        _identityService = identityService;
    }

    public void OnGet()
    {
    }

    public async Task<IActionResult> OnPost(string returnUrl = null)
    {
        await _identityService.SignOutAsync();
        if (returnUrl != null)
        {
            return LocalRedirect(returnUrl);
        }
        else
        {
            return Redirect("/Identity/Account/Login");
        }
    }
}