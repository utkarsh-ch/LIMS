using System.ComponentModel.DataAnnotations;

namespace Lims6000.ClientUIApiBusiness.CustomerPortal.Requests
{
    public class NCRegisterRequest
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; }
        
        [Required]
        [MinLength(8)]
        public string Password { get; set; }
        
        [Required]
        [StringLength(150)]
        public string FirstName { get; set; }
        
        [Required]
        [StringLength(150)]
        public string LastName { get; set; }
        
        [Required]
        public int ClientId { get; set; }
    }
}