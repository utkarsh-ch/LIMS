
// ReSharper disable InconsistentNaming
using System.Text.Json.Serialization;

namespace NCLims.ConfidentCannabisApi;

public class CcLicense
{
    [JsonPropertyName("id")] public int Id { get; set; }
    [JsonPropertyName("license_code")] public string LicenseCode { get; set; }

    [JsonPropertyName("license_designation_name")]
    public string LicenseDesignationName { get; set; }

    [JsonPropertyName("license_number")] public string LicenseNumber { get; set; }

    [JsonPropertyName("license_type_name")]
    public string LicenseTypeName { get; set; }

    [JsonPropertyName("nickname")] public string Nickname { get; set; }
}