using System.Text.Json.Serialization;

namespace NCLims.ConfidentCannabisApi;

public class CcTestResults
{
    [JsonPropertyName("categories")] public CcCategories Categories { get; set; }
}