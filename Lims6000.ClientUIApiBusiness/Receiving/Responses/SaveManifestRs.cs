using System.Collections.Generic;

namespace Lims6000.ClientUIApiBusiness.Receiving.Responses
{
    public class SaveManifestRs
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public int? ManifestId { get; set; }
        public List<string> ValidationErrors { get; set; } = new List<string>();
        public List<string> Warnings { get; set; } = new List<string>();
    }
}