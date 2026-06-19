using System.Collections.Generic;

namespace Lims6000.ClientUIApiBusiness.Receiving.Responses;

public class SendToCcResponse
{
    public int TotalRequested { get; set; }
    public int Successful { get; set; }
    public int Failed { get; set; }
    public List<CcResult> Results { get; set; } = new();
}

public class CcResult
{
    public int SampleId { get; set; }
    public bool Success { get; set; }
    public string Error { get; set; } = string.Empty;
    public string CcOrderId { get; set; } = string.Empty;
}