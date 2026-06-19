using System.Collections.Generic;

namespace Lims6000.ClientUIApiBusiness.Receiving.Responses
{
    /// <summary>
    /// Response model for pesticides results
    /// TODO: Implement full structure based on UiReporterFactory requirements
    /// </summary>
    public class PesticidesResultsRs
    {
        public bool HasResults { get; set; }
        public string OverallStatus { get; set; }
        public List<PesticideAnalyteRs> Analytes { get; set; } = new List<PesticideAnalyteRs>();
    }

    public class PesticideAnalyteRs
    {
        public string AnalyteName { get; set; }
        public decimal? ResultPpm { get; set; }
        public decimal? LimitPpm { get; set; }
        public string Status { get; set; }
    }
}
