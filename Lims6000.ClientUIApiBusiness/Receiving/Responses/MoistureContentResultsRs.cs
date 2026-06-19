using System.Collections.Generic;

namespace Lims6000.ClientUIApiBusiness.Receiving.Responses
{
    /// <summary>
    /// Response model for moisture content results
    /// TODO: Implement full structure based on UiReporterFactory requirements
    /// </summary>
    public class MoistureContentResultsRs
    {
        public bool HasResults { get; set; }
        public string OverallStatus { get; set; }
        public List<MoistureContentAnalyteRs> Analytes { get; set; } = new List<MoistureContentAnalyteRs>();
    }

    public class MoistureContentAnalyteRs
    {
        public string AnalyteName { get; set; }
        public decimal? ResultPercent { get; set; }
        public decimal? LimitPercent { get; set; }
        public string Status { get; set; }
    }
}
