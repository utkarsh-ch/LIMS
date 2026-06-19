using System.ComponentModel.DataAnnotations;

namespace Lims6000.ClientUIApiBusiness.CustomerPortal.Requests
{
    public class ConfirmEmailRequest
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; }
        
        [Required]
        public string Token { get; set; }
    }
}