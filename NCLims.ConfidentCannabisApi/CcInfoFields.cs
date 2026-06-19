using System.Text.Json.Serialization;

namespace NCLims.ConfidentCannabisApi;

public class CcInfoFields
{
    [JsonPropertyName("date_tested")] public string DateTested { get; set; }
    [JsonPropertyName("digits")] public int Digits { get; set; }
    [JsonPropertyName("footnote")] public string FootNote { get; set; }
    [JsonPropertyName("input_units")] public string InputUnits { get; set; }
    [JsonPropertyName("notes")] public string Notes { get; set; }
    [JsonPropertyName("report_units")] public string ReportUnits { get; set; }
    [JsonPropertyName("reported_as_wet")] public string ReportedAsWet { get; set; }
    [JsonPropertyName("status")] public int Status { get; set; }
}