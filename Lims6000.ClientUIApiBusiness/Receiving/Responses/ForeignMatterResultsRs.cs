using System.Collections.Generic;

namespace Lims6000.ClientUIApiBusiness.Receiving.Responses
{
    /// <summary>
    /// Response model for foreign matter results
    /// TODO: Implement full structure based on UiReporterFactory requirements
    /// </summary>
    public class ForeignMatterResultsRs
    {
        public bool HasResults { get; set; }
        public string OverallStatus { get; set; }
        public List<ForeignMatterAnalyteRs> Analytes { get; set; } = new List<ForeignMatterAnalyteRs>();
    }

    public class ForeignMatterAnalyteRs
    {
        public string AnalyteName { get; set; }
        public decimal? ResultPercent { get; set; }
        public decimal? LimitPercent { get; set; }
        public string Status { get; set; }
    }
}
