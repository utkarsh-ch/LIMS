using System.Collections.Generic;

namespace Lims6000.ClientUIApiBusiness.Receiving.Responses
{
    /// <summary>
    /// Response model for microbials results
    /// TODO: Implement full structure based on UiReporterFactory requirements
    /// </summary>
    public class MicrobialsResultsRs
    {
        public bool HasResults { get; set; }
        public string OverallStatus { get; set; }
        public List<MicrobialAnalyteRs> Analytes { get; set; } = new List<MicrobialAnalyteRs>();
    }

    public class MicrobialAnalyteRs
    {
        public string TestName { get; set; }
        public string Status { get; set; }
        public string Result { get; set; }
        public string Analyst { get; set; }
        public string Batch { get; set; }
        public string ReadoutEta { get; set; }
    }
}
