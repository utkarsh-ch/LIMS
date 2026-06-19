// ReSharper disable InconsistentNaming
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace NCLims.ConfidentCannabisApi;

public class CcResponse
{
    public CcClient Client { get; set; }
    public IEnumerable<CcClient> Clients { get; set; }
    public IEnumerable<CcCompound> Compounds { get; set; }
    public CcLab Lab { get; set; }
    public CcOrder Order { get; set; }
    public IEnumerable<CcOrder> Orders { get; set; }
    [JsonPropertyName("order_statuses")]
    public IEnumerable<CcOrderStatus> OrderStatuses { get; set; }
    public CcSample Sample { get; set; }
    [JsonPropertyName("sample_categories")]
    public IEnumerable<CcSampleCategory> SampleCategories { get; set; }
    [JsonPropertyName("sample_classifications")]
    public IEnumerable<CcSampleClassification> SampleClassifications { get; set; }
    [JsonPropertyName("sample_production_methods")]
    public IEnumerable<CcSampleProductionMethod> SampleProductionMethods { get; set; }
    [JsonPropertyName("sample_types")]
    public IEnumerable<CcSampleType> SampleTypes { get; set; }
    [JsonPropertyName("test_packages")]
    public IEnumerable<CcTestPackage> TestPackages { get; set; }
    [JsonPropertyName("test_types")]
    public IEnumerable<CcTestType> TestTypes { get; set; }
    public bool Success { get; set; }
    public bool More_Results { get; set; }
    public string Error_Category { get; set; }
    public string Error_Code { get; set; }
    public string Error_Description { get; set; }
    public string Error_Field { get; set; }
    public string Error_Message { get; set; }
    public decimal Current_Server_Time { get; set; }
    public decimal Request_Timestamp { get; set; }
    public string Error_Details { get; set; }
}