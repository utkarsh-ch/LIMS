using System.Text.Json.Serialization;

namespace NCLims.ConfidentCannabisApi;

public class CcCompound
{
    [JsonPropertyName("category")]
    public string Category { get; set; }
    [JsonPropertyName("display_name")]
    public string DisplayName { get; set; }
    [JsonPropertyName("is_synonym")]
    public bool IsSynonym { get; set; }
    [JsonPropertyName("name")]
    public string Name { get; set; }
    [JsonPropertyName("synonym_for_compound_name")]
    public string SynonymForCompoundName { get; set; }
}