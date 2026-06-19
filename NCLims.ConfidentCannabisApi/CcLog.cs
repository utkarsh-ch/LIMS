using System;
using System.Text.Json.Serialization;

namespace NCLims.ConfidentCannabisApi;

public class CcLog
{
    [JsonPropertyName("log_time")]
    public DateTime LogTime { get; set; }
    [JsonPropertyName("message")]
    public string Message { get; set; }
    [JsonPropertyName("user_id")]
    public int? UserId { get; set; }
    [JsonPropertyName("user_name")]
    public string UserName { get; set; }
}