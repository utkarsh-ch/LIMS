using System;

namespace Lims6000.ClientUIApiBusiness.Receiving.Responses
{
    public class MetrcReceiveResult
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public int ManifestId { get; set; }
        public string ManifestNumber { get; set; }
        public DateTime ReceivedDate { get; set; }
        public int SamplesCount { get; set; }
    }
}