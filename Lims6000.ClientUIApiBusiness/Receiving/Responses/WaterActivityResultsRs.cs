using System.Collections.Generic;

namespace Lims6000.ClientUIApiBusiness.Receiving.Responses
{
    /// <summary>
    /// Response model for water activity results
    /// TODO: Implement full structure based on UiReporterFactory requirements
    /// </summary>
    public class WaterActivityResultsRs
    {
        public bool HasResults { get; set; }
        public string OverallStatus { get; set; }
        public List<WaterActivityAnalyteRs> Analytes { get; set; } = new List<WaterActivityAnalyteRs>();
    }

    public class WaterActivityAnalyteRs
    {
        public string AnalyteName { get; set; }
        public decimal? ResultPpm { get; set; }
        public decimal? LimitPpm { get; set; }
        public string Status { get; set; }
    }
}
