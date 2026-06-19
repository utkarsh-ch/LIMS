using System.ComponentModel.DataAnnotations;

namespace Lims6000.ClientUIApiBusiness.CustomerPortal.Requests
{
    public class ResetPasswordRequest
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; }
        
        [Required]
        public string Token { get; set; }
        
        [Required]
        [MinLength(8)]
        public string NewPassword { get; set; }
    }
}