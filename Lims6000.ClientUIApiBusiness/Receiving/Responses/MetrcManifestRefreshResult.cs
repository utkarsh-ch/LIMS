using System;

namespace Lims6000.ClientUIApiBusiness.Receiving.Responses
{
    public class MetrcManifestRefreshResult
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public DateTime LastRefreshTime { get; set; }
    }
}