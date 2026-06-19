using System.Collections.Generic;

namespace Lims6000.ClientUIApiBusiness.Receiving.Responses
{
    /// <summary>
    /// Response model for cannabinoid results
    /// TODO: Implement full structure based on UiReporterFactory requirements
    /// </summary>
    public class CannabinoidResultsRs
    {
        public bool HasResults { get; set; }
        public string OverallStatus { get; set; }
        public List<CannabinoidAnalyteRs> Analytes { get; set; } = new List<CannabinoidAnalyteRs>();
    }

    public class CannabinoidAnalyteRs
    {
        public string AnalyteName { get; set; }
        public decimal? Rep1MgG { get; set; }
        public decimal? Rep2MgG { get; set; }
        public decimal? ReportableMgG { get; set; }
        public decimal? ReportablePercent { get; set; }
    }
}
