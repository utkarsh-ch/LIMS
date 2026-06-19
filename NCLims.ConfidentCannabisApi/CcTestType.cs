using System.Text.Json.Serialization;

namespace NCLims.ConfidentCannabisApi;

public class CcTestType
{
    [JsonPropertyName("abbreviation")]
    public string Abbreviation { get; set; }
    [JsonPropertyName("id")]
    public int Id { get; set; }
    [JsonPropertyName("name")]
    public string Name { get; set; }
}