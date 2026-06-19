using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace NCLims.ConfidentCannabisApi;

public class CcOrderPost
{
    #region Required
    [JsonPropertyName("client_id")]
    public int ClientId { get; set; }

    [JsonPropertyName("client_license_id")]
    public int ClientLicenseId { get; set; }

    [JsonPropertyName("lab_license_id")]
    public int LabLicenseId { get; set; }

    #endregion

    #region Required for dropoff orders
    [JsonPropertyName("address_id")]
    public int AddressId { get; set; }

    [JsonPropertyName("pickup")]
    public bool Pickup { get; set; }
    #endregion

    #region Optional
    [JsonPropertyName("price_adjustment")]
    public double PriceAdjustment { get; set; }

    [JsonPropertyName("send_client_email")]
    public bool SendCLientEmail { get; set; }

    [JsonPropertyName("lims_id")]
    public string LimsId { get; set; }

    [JsonPropertyName("samples")]
    public List<CcSample> Samples { get; set; }

    [JsonPropertyName("secondary_client_name")]
    public string SecondaryClientName { get; set; }

    public int SecondaryClientType { get; set; }

    [JsonPropertyName("secondary_client_address")]
    public string SecondaryClientAddress { get; set; }

    [JsonPropertyName("secondary_client_license")]
    public string SecondaryClientLicense { get; set; }

    [JsonPropertyName("status_id")]
    public string StatusId { get; set; } 
    #endregion
}