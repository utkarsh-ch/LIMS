using System.Collections.Generic;

namespace Lims6000.ClientUIApiBusiness.Receiving.Responses
{
    /// <summary>
    /// Response model for mycotoxins results
    /// TODO: Implement full structure based on UiReporterFactory requirements
    /// </summary>
    public class MycotoxinsResultsRs
    {
        public bool HasResults { get; set; }
        public string OverallStatus { get; set; }
        public List<MycotoxinAnalyteRs> Analytes { get; set; } = new List<MycotoxinAnalyteRs>();
    }

    public class MycotoxinAnalyteRs
    {
        public string AnalyteName { get; set; }
        public decimal? ResultPpb { get; set; }
        public decimal? LimitPpb { get; set; }
        public string Status { get; set; }
    }
}
