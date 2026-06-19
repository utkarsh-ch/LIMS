using System.Collections.Generic;

namespace Lims6000.ClientUIApiBusiness.Receiving.Responses
{
    /// <summary>
    /// Response model for residual solvents results
    /// </summary>
    public class ResidualSolventsResultsRs
    {
        public bool HasResults { get; set; }
        public string OverallStatus { get; set; }
        public List<ResidualSolventAnalyteRs> Analytes { get; set; } = new List<ResidualSolventAnalyteRs>();
    }

    public class ResidualSolventAnalyteRs
    {
        public string AnalyteName { get; set; }
        public decimal? ResultPpm { get; set; }
        public decimal? LimitPpm { get; set; }
        public string Status { get; set; }
    }
}
