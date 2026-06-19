using System.Collections.Generic;

namespace Lims6000.ClientUIApiBusiness.Receiving.Responses
{
    /// <summary>
    /// Response model for terpenes results
    /// TODO: Implement full structure based on UiReporterFactory requirements
    /// </summary>
    public class TerpenesResultsRs
    {
        public bool HasResults { get; set; }
        public string OverallStatus { get; set; }
        public List<TerpeneAnalyteRs> Analytes { get; set; } = new List<TerpeneAnalyteRs>();
    }

    public class TerpeneAnalyteRs
    {
        public string AnalyteName { get; set; }
        public decimal? ResultMgG { get; set; }
        public decimal? ResultPercent { get; set; }
    }
}
