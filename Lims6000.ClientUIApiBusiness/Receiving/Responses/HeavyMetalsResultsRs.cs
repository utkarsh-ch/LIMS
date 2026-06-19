using System.Collections.Generic;

namespace Lims6000.ClientUIApiBusiness.Receiving.Responses
{
    /// <summary>
    /// Response model for heavy metals results
    /// TODO: Implement full structure based on UiReporterFactory requirements
    /// </summary>
    public class HeavyMetalsResultsRs
    {
        public bool HasResults { get; set; }
        public string OverallStatus { get; set; }
        public List<HeavyMetalAnalyteRs> Analytes { get; set; } = new List<HeavyMetalAnalyteRs>();
    }

    public class HeavyMetalAnalyteRs
    {
        public string AnalyteName { get; set; }
        public decimal? ResultPpm { get; set; }
        public decimal? LimitPpm { get; set; }
        public string Status { get; set; }
    }
}
