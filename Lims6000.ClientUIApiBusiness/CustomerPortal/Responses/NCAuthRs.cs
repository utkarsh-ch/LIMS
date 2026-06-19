using System;

namespace Lims6000.ClientUIApiBusiness.CustomerPortal.Responses
{
    public class NCAuthRs
    {
        public string Token { get; set; }
        public string RefreshToken { get; set; }
        public NCUserRs User { get; set; }
        public DateTime ExpiresAt { get; set; }
    }
}