using System.Text.Json.Serialization;

namespace NCLims.ConfidentCannabisApi;

public class CcCompoundTestResult
{
    [JsonPropertyName("name")]  public string Name { get; set; }
    [JsonPropertyName("value")] public string Value { get; set; }
    [JsonPropertyName("lod")] public string Lod { get; set; }
    [JsonPropertyName("loq")] public string Loq { get; set; }
    [JsonPropertyName("limit")] public string Limit { get; set; }   
    [JsonPropertyName("max")] public string Max { get; set; }
    [JsonPropertyName("stdev")] public string StDev { get; set; }
    [JsonPropertyName("regulatornotes")] public string RegulatorNotes { get; set; }
    [JsonPropertyName("rsd")] public string Rsd { get; set; }
    [JsonPropertyName("rpd")] public string Rpd { get; set; }
    [JsonPropertyName("limitrangelow")] public string LimitRangeLow { get; set; }
    [JsonPropertyName("limitrangehigh")] public string LimitRangeHigh { get; set; }
}