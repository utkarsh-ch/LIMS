using System.Collections.Generic;

namespace Lims6000.ClientUIApiBusiness.Receiving.Responses;

public class SendToMetrcResponse
{
    public int TotalRequested { get; set; }
    public int Successful { get; set; }
    public int Failed { get; set; }
    public List<MetrcResult> Results { get; set; } = new();
}

public class MetrcResult
{
    public int SampleId { get; set; }
    public bool Success { get; set; }
    public string Error { get; set; } = string.Empty;
    public string MetrcTransactionId { get; set; } = string.Empty;
}