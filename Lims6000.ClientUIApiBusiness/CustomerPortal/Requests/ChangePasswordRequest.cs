using System.ComponentModel.DataAnnotations;

namespace Lims6000.ClientUIApiBusiness.CustomerPortal.Requests
{
    public class ChangePasswordRequest
    {
        [Required]
        public string CurrentPassword { get; set; }
        
        [Required]
        [MinLength(8)]
        public string NewPassword { get; set; }
    }
}