using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NCLims.MetrcApi
{
    public class MetricRequest
    {
        public string VendorKey { get; set; }
        public string Userkey { get; set; }
        public string LicenseKey { get; set; }
        public string UriBaseAddress { get; set; }
        public string UriSuffix { get; set; }
        public string QueryString { get; set; }
        public string UriVersion { get; set; }
        public HttpMethod HttpMethod { get; set; }
        public StringContent? Content { get; set; }
    }
}
