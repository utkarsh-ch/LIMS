using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace NCLims.ConfidentCannabisApi;

public class CcClient
{
    [JsonPropertyName("email")]
    public string Email { get; set; }
    [JsonPropertyName("id")]
    public int Id { get; set; }
    [JsonPropertyName("last_modified")]
    public DateTime LastModified { get; set; }
    [JsonPropertyName("licenses")]
    public List<CcLicense> Licenses { get; set; }
    [JsonPropertyName("name")]
    public string Name { get; set; }
    [JsonPropertyName("phone")]
    public string Phone { get; set; }
    [JsonPropertyName("primary_address")]
    public CcAddress PrimaryAddress { get; set; }
    [JsonPropertyName("training")]
    public bool Training { get; set; }
    [JsonPropertyName("url")]
    public string Url { get; set; }
}