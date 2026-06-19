using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Lims6000.ClientUIApiBusiness.Admin.Responses.BatchSops;

namespace Lims6000.ClientUIApiBusiness.Admin.Responses.PrepBatchSops;

public partial class PrepBatchSopRs : BatchSopRs
{
    public int? MaxSamplesPerBatch { get; set; }
    public double? DefaultDilution { get; set; }
    public double? DefaultExtractionVolumeMl { get; set; }
    public double? DefaultInjectionVolumeUl { get; set; }
    public double? MaxWeightG { get; set; }
    public double? MinWeightG { get; set; }

    [JsonPropertyOrder(110)]  // Ensure this appears after primitive properties
    public List<ManifestSamplePrepBatchSopRs> ManifestSamplePrepBatchSopRss { get; set; } = [];

    [JsonPropertyOrder(120)]
    public List<PrepBatchSopControlSampleRs> PrepBatchSopControlSamples { get; set; } = [];
}