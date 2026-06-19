using System.Text.Json.Serialization;

namespace NCLims.ConfidentCannabisApi;

public class CcAddress
{
    [JsonPropertyName("address_line_1")]
    public string AddressLine1 { get; set; }
    [JsonPropertyName("address_line_2")]
    public string AddressLine2 { get; set; }
    [JsonPropertyName("city")]
    public string City { get; set; }
    [JsonPropertyName("id")]
    public int Id { get; set; }
    [JsonPropertyName("state_abbreviation")]
    public string StateAbbreviation { get; set; }
    [JsonPropertyName("zipcode")]
    public string Zipcode { get; set; }
}