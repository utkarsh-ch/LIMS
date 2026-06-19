using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using NCLims.Business.Identity;
using System.Threading.Tasks;

namespace NCLims.App.Areas.Identity.Pages.Account
{
    [AllowAnonymous]
    public class RefreshSignInModel : PageModel
    {
        private IIdentityService _identityService { get; set; }

        public RefreshSignInModel(IIdentityService identityService)
        {
            _identityService = identityService;
        }
        public async Task<IActionResult> OnGet(int labId, int userId)
        {
            await _identityService.UpdateClaims(userId, labId);

            return Redirect("/");
        }

        public async Task<IActionResult> OnPost()
        {
            await _identityService.SignOutAsync();

            return LocalRedirect("/");
        }
    }
}
