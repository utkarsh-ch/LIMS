using System.Text.Json.Serialization;

namespace NCLims.ConfidentCannabisApi;

public class CcSampleCategory
{
    [JsonPropertyName("id")]
    public int Id { get; set; }
    [JsonPropertyName("name")]
    public string Name { get; set; }
}