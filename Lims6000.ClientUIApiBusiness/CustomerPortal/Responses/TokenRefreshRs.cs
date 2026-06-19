using System;

namespace Lims6000.ClientUIApiBusiness.CustomerPortal.Responses
{
    public class TokenRefreshRs
    {
        public string Token { get; set; }
        public string RefreshToken { get; set; }
        public DateTime ExpiresAt { get; set; }
    }
}