using System.Collections.Generic;

namespace Lims6000.ClientUIApiBusiness.Receiving.Requests
{
    public class DownloadReportRequest
    {
        public List<int> SelectedAssayIds { get; set; } = new List<int>();
        public string Format { get; set; } = "both"; // "coa", "csv", or "both"
    }
}