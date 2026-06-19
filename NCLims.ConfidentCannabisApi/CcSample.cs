using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace NCLims.ConfidentCannabisApi;

public class CcSample
{
    [JsonPropertyName("batch_id")]
    public string BatchId { get; set; }
    [JsonPropertyName("batch_size")]
    public double? BatchSize { get; set; }
    [JsonPropertyName("batch_size_unit")]
    public string BatchSizeUnit { get; set; }
    [JsonPropertyName("client_id")]
    public int ClientId { get; set; }
    [JsonPropertyName("coa")]
    public CcFile Coa { get; set; }
    [JsonPropertyName("coa_additions")]
    public List<CcFile> CoaAdditions { get; set; }
    [JsonPropertyName("coa_draft")]
    public CcFile CoaDraft { get; set; }
    [JsonPropertyName("container_description")]
    public string ContainerDescription { get; set; }
    [JsonPropertyName("cover_image")]
    public CcFile CoverImage { get; set; }
    [JsonPropertyName("custom_field")]
    public string CustomField { get; set; }
    [JsonPropertyName("date_samples_collected")]
    public DateTime? DateSamplesCollected { get; set; }
    [JsonPropertyName("harvest_id")]
    public string HarvestId { get; set; }
    [JsonPropertyName("has_coa")]
    public bool HasCoa { get; set; }
    [JsonPropertyName("has_coa_draft")]
    public bool HasCoaDraft { get; set; }
    [JsonPropertyName("has_lab_data")]
    public bool HasLabData { get; set; }
    [JsonPropertyName("has_lab_data_draft")]
    public bool HasLabDataDraft { get; set; }
    [JsonPropertyName("id")]
    public string Id { get; set; }
    [JsonPropertyName("images")]
    public List<CcFile> Images { get; set; }
    [JsonPropertyName("initial_weight")]
    public double? InitialWeight { get; set; }
    [JsonPropertyName("initial_weight_unit")]
    public string InitialWeightUnit { get; set; }
    [JsonPropertyName("lab")]
    public CcLab Lab { get; set; }
    [JsonPropertyName("last_modified")]
    public DateTime? LastModified { get; set; }
    [JsonPropertyName("lims_id")]
    public string LimsId { get; set; }
    [JsonPropertyName("logs")]
    public List<CcLog> Logs { get; set; }
    [JsonPropertyName("lot_id")]
    public string LotId { get; set; }
    [JsonPropertyName("lot_size")]
    public double? LotSize { get; set; }
    [JsonPropertyName("lot_size_unit")]
    public string LotSizeUnit { get; set; }
    [JsonPropertyName("manifest_id")]                   //Manifest.MetrManifestId ?
    public string ManifestId { get; set; }
    [JsonPropertyName("notes")]
    public string Notes { get; set; }
    [JsonPropertyName("order_id")]
    public string OrderId { get; set; }
    [JsonPropertyName("order_lims_id")]
    public string OrderLimsId { get; set; }
    [JsonPropertyName("order_status_id")]
    public int OrderStatusId { get; set; }
    [JsonPropertyName("order_status_name")]
    public string OrderStatusName { get; set; }
    [JsonPropertyName("production_date")]
    public DateTime? ProductionDate { get; set; }
    [JsonPropertyName("production_method_id")]
    public int ProductionMethodId { get; set; }
    [JsonPropertyName("production_method_name")]
    public string ProductionMethodName { get; set; }
    [JsonPropertyName("production_run_id")]
    public string ProductionRunId { get; set; }
    [JsonPropertyName("production_run_size")]
    public double? ProductionRunSize { get; set; }
    [JsonPropertyName("production_run_size_unit")]
    public string ProductionRunSizeUnit { get; set; }
    [JsonPropertyName("public_url")]
    public string PublicUrl { get; set; }
    [JsonPropertyName("regulator_batch_id")]        //Sample.SourcePackageNr
    public string RegulatorBatchId { get; set; }
    [JsonPropertyName("regulator_batch_id2")]
    public string RegulatorBatchId2 { get; set; }
    [JsonPropertyName("regulator_lot_id")]          // Not used
    public string RegulatorLotId { get; set; }
    [JsonPropertyName("regulator_sample_id")]       //Sample.MetrcPackageNr
    public string RegulatorSampleId { get; set; }
    [JsonPropertyName("regulator_sample_id2")]
    public string RegulatorSampleId2 { get; set; }
    [JsonPropertyName("regulatory_category_id")]
    public int? RegulatoryCategoryId { get; set; }
    [JsonPropertyName("sample_category_id")]
    public int SampleCategoryId { get; set; }
    [JsonPropertyName("sample_category_name")]
    public string SampleCategoryName { get; set; }
    [JsonPropertyName("sample_name")]
    public string SampleName { get; set; }
    [JsonPropertyName("sample_type_id")]
    public int SampleTypeId { get; set; }
    [JsonPropertyName("sample_type_name")]
    public string SampleTypeName { get; set; }
    [JsonPropertyName("servings_per_container")]
    public double? ServingsPerContainer { get; set; }
    [JsonPropertyName("solvents_used")]
    public string SolventsUsed { get; set; }
    [JsonPropertyName("strain_name")]
    public string StrainName { get; set; }
    [JsonPropertyName("test_packages")]
    public List<CcTestPackage> TestPackages { get; set; }
    [JsonPropertyName("test_types")]
    public List<CcTestType> TestTypes { get; set; }
    [JsonPropertyName("unit_description")]
    public string UnitDescription { get; set; }
    [JsonPropertyName("units_per_serving")]
    public double? UnitsPerServing { get; set; }
    [JsonPropertyName("weight_on_hand")]
    public double? WeightOnHand { get; set; }
    [JsonPropertyName("weight_on_hand_unit")]
    public string WeightOnHandUnit { get; set; }
}