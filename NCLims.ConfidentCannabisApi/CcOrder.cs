using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace NCLims.ConfidentCannabisApi;

public class CcOrder
{
    [JsonPropertyName("address")]
    public CcAddress Address { get; set; }
    [JsonPropertyName("client")]
    public CcClient Client { get; set; }
    [JsonPropertyName("client_id")]
    public int ClientId { get; set; }
    [JsonPropertyName("client_license_number")]
    public string ClientLicenseNumber { get; set; }
    [JsonPropertyName("comments")]
    public string Comments { get; set; }
    [JsonPropertyName("completed_date")]
    public DateTime? CompletedDate { get; set; }
    [JsonPropertyName("completed_message")]
    public string CompletedMessage { get; set; }
    [JsonPropertyName("discount")]
    public decimal Discount { get; set; }
    [JsonPropertyName("files")]
    public List<CcFile> Files { get; set; }
    [JsonPropertyName("id")]
    public string Id { get; set; }
    [JsonPropertyName("lab_adjustment")]
    public decimal LabAdjustment { get; set; }
    [JsonPropertyName("lab_license_number")]
    public string LabLicenseNumber { get; set; }
    [JsonPropertyName("last_modified")]
    public DateTime? LastModified { get; set; }
    [JsonPropertyName("lims_id")]
    public string LimsId { get; set; }
    [JsonPropertyName("logs")]
    public List<CcLog> Logs { get; set; }
    [JsonPropertyName("ordered_date")]
    public DateTime? OrderedDate { get; set; }
    [JsonPropertyName("pickup")]
    public bool Pickup { get; set; }
    [JsonPropertyName("rejected_message")]
    public string RejectedMessage { get; set; }
    [JsonPropertyName("sales_tax_cents")]
    public decimal SalesTaxCents { get; set; }
    [JsonPropertyName("sales_tax_rate")]
    public decimal SalesTaxRate { get; set; }
    [JsonPropertyName("samples")]
    public List<CcSample> Samples { get; set; }
    [JsonPropertyName("secondary_client_address")]
    public string SecondaryClientAddress { get; set; }
    [JsonPropertyName("secondary_client_license")]
    public string SecondaryClientLicense { get; set; }
    [JsonPropertyName("secondary_client_name")]
    public string SecondaryClientName { get; set; }
    [JsonPropertyName("secondary_client_type")]
    public int? SecondaryClientType { get; set; }
    [JsonPropertyName("status_id")]
    public int StatusId { get; set; }
    [JsonPropertyName("status_name")]
    public string StatusName { get; set; }
    [JsonPropertyName("subtotal_cents")]
    public int SubtotalCents { get; set; }
    [JsonPropertyName("total_price_cents")]
    public int TotalPriceCents { get; set; }
    [JsonPropertyName("verified_date")]
    public DateTime? VerifiedDate { get; set; }
    [JsonPropertyName("verified_message")]
    public string VerifiedMessage { get; set; }
}