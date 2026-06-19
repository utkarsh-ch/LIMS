using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using NCLims.Business.Identity;

namespace NCLims.App.Areas.Identity.Pages.Account;

[AllowAnonymous]
public class ForgotPasswordModel : PageModel
{
    private IIdentityService _identityService { get; set; }
    private IEmailSender _emailService { get; set; }
    public ForgotPasswordModel(IIdentityService identityService, IEmailSender emailService)
    {
        _identityService = identityService;
        _emailService = emailService;
    }

    [BindProperty]
    public InputModel Input { get; set; }

    public class InputModel
    {
        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email")]
        public string Email { get; set; }
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid) return Page();

        var user = await _identityService.VerifyUserByEmail(Input.Email);
        if (user == null)
        {
            // Don't reveal that the user does not exist or is not confirmed
            return RedirectToPage("./ForgotPasswordConfirmation");
        }

        var code = await _identityService.GeneratePasswordResetToken(user);
        var callbackUrl = Url.Page(
            "/Account/ResetPassword",
            pageHandler: null,
            values: new { code },
            protocol: Request.Scheme);
        var messageBody = "Hi";
        messageBody += "<br /> <br />";
        messageBody += "Please click <a href='" + callbackUrl + "'>here</a> to reset the password.";
        messageBody += "<br /> <br />";
        messageBody += "Thanks, <br /> NCLims Team";
        await _emailService.SendEmailAsync(user.Email, "Reset Password", messageBody);

        //var user = await _userManager.FindByEmailAsync(Input.Email);
        //if (user == null || !(await _userManager.IsEmailConfirmedAsync(user)))
        //{
        //    // Don't reveal that the user does not exist or is not confirmed
        //    return RedirectToPage("./ForgotPasswordConfirmation");
        //}

        // For more information on how to enable account confirmation and password reset please 
        // visit https://go.microsoft.com/fwlink/?LinkID=532713


        return RedirectToPage("./ForgotPasswordConfirmation");
    }
}