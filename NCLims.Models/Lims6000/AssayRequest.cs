using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using NCLims.Models.Enums;

namespace NCLims.Models.Lims6000;

public class AssayRequest : BaseModel
{
    [StringLength(150)]
    public int? AnalystId { get; set; }
    public ApplicationUser Analyst { get; set; }
    public string Comments { get; set; }
    public double? Dilution { get; set; }
    public double? ExtractionVolumeMl { get; set; }
    public ManifestSampleType ManifestSampleType { get; set; }
    [Required]
    public int ManifestSampleTypeId { get; set; }
    public DateTime NeededBy { get; set; }
    public DateTime? GoalDue { get; set; }
    public double? NominalWeightG { get; set; }
    [Required]
    public int NumberOfReplicates { get; set; } = 1;
    public bool FromManifest { get; set; }
    [MaxLength(150)]
    public string? Reason { get; set; }
    public bool Rush { get; set; }
    public int SampleAssayId { get; set; }
    public SampleAssay SampleAssay { get; set; }
    public DateTime RequestedOn { get; set; }

    #region After batch creation
    public int? PrepBatchId { get; set; }
    public PrepBatch PrepBatch { get; set; }
    public PassFailComplete? PassFailComplete { get; set; }
    public ICollection<PrepBatchManifestSample> PrepBatchManifestSamples { get; set; } = new List<PrepBatchManifestSample>();
    #endregion

}