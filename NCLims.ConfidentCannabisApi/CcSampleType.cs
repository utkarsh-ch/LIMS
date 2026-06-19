using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace NCLims.ConfidentCannabisApi;

public class CcSampleType
{
    [JsonPropertyName("category_id")]
    public int CategoryId { get; set; }

    [StringLength(150)]
    [JsonPropertyName("category_name")]
    public string CategoryName { get; set; }

    [JsonPropertyName("id")]
    public int Id { get; set; }

    [StringLength(150)]

    [JsonPropertyName("name")]
    public string Name { get; set; }
}