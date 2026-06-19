using System.ComponentModel.DataAnnotations;

namespace Lims6000.ClientUIApiBusiness.CustomerPortal.Requests
{
    public class NCLoginRequest
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; }
        
        [Required]
        public string Password { get; set; }
    }
}