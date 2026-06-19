using System.Text.Json.Serialization;

namespace NCLims.ConfidentCannabisApi;

public class CcSampleProductionMethod
{
    [JsonPropertyName("category_id")]
    public int CategoryId { get; set; }
    [JsonPropertyName("category_name")]
    public string CategoryName { get; set; }
    [JsonPropertyName("id")]
    public int Id { get; set; }
    [JsonPropertyName("name")]
    public string Name { get; set; }
}