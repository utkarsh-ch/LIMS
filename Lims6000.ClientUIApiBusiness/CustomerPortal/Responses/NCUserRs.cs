using System;
using System.Collections.Generic;

namespace Lims6000.ClientUIApiBusiness.CustomerPortal.Responses
{
    public class NCUserRs
    {
        public int Id { get; set; }
        public string Email { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public int ClientId { get; set; }
        public string ClientName { get; set; }
        public List<string> Roles { get; set; }
        public bool IsActive { get; set; }
        public bool EmailConfirmed { get; set; }
        public DateTime? LastLoginDate { get; set; }
    }
}