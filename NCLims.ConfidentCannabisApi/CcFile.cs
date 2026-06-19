using System;
using System.Text.Json.Serialization;

namespace NCLims.ConfidentCannabisApi;

public class CcFile
{
    [JsonPropertyName("filename")]
    public string Filename { get; set; }
    [JsonPropertyName("public_key")]
    public Guid PublicKey { get; set; }
    [JsonPropertyName("url")]
    public string Url { get; set; }
}