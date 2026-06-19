using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace NCLims.ConfidentCannabisApi;

public class CcSamplePost
{
    #region Required
    [JsonPropertyName("name")]
    public string Name { get; set; }                                    //Sample.ItemBrand

    [JsonPropertyName("strain_name")]
    public string StrainName { get; set; }                              //Sample.Strain

    [JsonPropertyName("type_id")]
    public int TypeId { get; set; }

    [JsonPropertyName("production_method_id")]
    public int ProductionMethodId { get; set; }

    [JsonPropertyName("classification_id")]
    public int ClassificationId { get; set; }

    [JsonPropertyName("test_package_ids")]
    public IEnumerable<int> TestPackageIds { get; set; }

    #endregion

    #region Optional
    [JsonPropertyName("notes")]
    public string Notes { get; set; }

    [JsonPropertyName("lims_id")]
    public string LimsId { get; set; }

    [JsonPropertyName("production_date")]
    public DateTime ProductionDate { get; set; }

    [JsonPropertyName("date_samples_collected")]
    public DateTime DateSamplesCollected { get; set; }

    [JsonPropertyName("batch_id")]
    public string BatchId { get; set; }

    [JsonPropertyName("batch_size")]
    public double BatchSize { get; set; }

    [JsonPropertyName("batch_size_unit")]
    public string BatchSizeUnit { get; set; }

    [JsonPropertyName("lot_id")]
    public string LotId { get; set; }

    [JsonPropertyName("lot_size")]
    public double LotSize { get; set; }

    [JsonPropertyName("lot_size_unit")]
    public string LotSizeUnit { get; set; }

    [JsonPropertyName("production_run_id")]
    public string ProductionRunId { get; set; }

    [JsonPropertyName("production_run_size")]
    public double ProductionRunSize { get; set; }

    [JsonPropertyName("production_run_size_unit")]
    public string ProductionRunSizeUnit { get; set; }

    [JsonPropertyName("manifest_id")]
    public string ManifestId { get; set; }

    [JsonPropertyName("harvest_id")]
    public string HarvestId { get; set; }

    [JsonPropertyName("regulator_sample_id")]
    public string RegulatorSampleId { get; set; }

    [JsonPropertyName("regulator_batch_id")]
    public string RegulatorBatchId { get; set; }

    [JsonPropertyName("regulator_lot_id")]
    public string RegulatorLotId { get; set; } 
    #endregion
}