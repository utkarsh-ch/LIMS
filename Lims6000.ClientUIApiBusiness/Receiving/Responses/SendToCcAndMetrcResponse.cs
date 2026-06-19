using System.Collections.Generic;

namespace Lims6000.ClientUIApiBusiness.Receiving.Responses;

public class SendToCcAndMetrcResponse
{
    public int TotalRequested { get; set; }
    public int Successful { get; set; }
    public int Failed { get; set; }
    public List<CcAndMetrcResult> Results { get; set; } = new();
}

public class CcAndMetrcResult
{
    public int SampleId { get; set; }
    public bool Success { get; set; }
    public string Error { get; set; } = string.Empty;
    public string CcOrderId { get; set; } = string.Empty;
    public string MetrcTransactionId { get; set; } = string.Empty;
    public bool CcSuccess { get; set; }
    public bool MetrcSuccess { get; set; }
    public string CcError { get; set; } = string.Empty;
    public string MetrcError { get; set; } = string.Empty;

    public static async Task<CcAndMetrcResult> Create(int sampleId, CcResult ccResult, MetrcResult metrcResult)
    {
        var ccSuccess = ccResult?.Success ?? false;
        var metrcSuccess = metrcResult?.Success ?? false;

        var result = new CcAndMetrcResult();
        result.SampleId = sampleId;
        result.Success = ccSuccess && metrcSuccess;
        result.CcSuccess = ccSuccess;
        result.MetrcSuccess = metrcSuccess;
        result.CcOrderId = ccResult?.CcOrderId ?? string.Empty;
        result.MetrcTransactionId = metrcResult?.MetrcTransactionId ?? string.Empty;
        result.CcError = ccResult?.Error ?? string.Empty;
        result.MetrcError = metrcResult?.Error ?? string.Empty;
        result.Error = ccSuccess && metrcSuccess ? string.Empty :
                      $"CC: {(ccSuccess ? "OK" : ccResult?.Error ?? "Failed")}, Metrc: {(metrcSuccess ? "OK" : metrcResult?.Error ?? "Failed")}";

        return result;
    }
}