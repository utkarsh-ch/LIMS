using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace NCLims.ConfidentCannabisApi;

public class CcTestPackage
{
    [JsonPropertyName("description")]
    public string Description { get; set; }
    [JsonPropertyName("id")]
    public int Id { get; set; }
    [JsonPropertyName("name")]
    public string Name { get; set; }
    [JsonPropertyName("test_types")]
    public List<CcTestType> TestTypes { get; set; }
}