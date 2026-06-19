using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Lims6000.ClientUIApiBusiness.Admin.Responses.BatchSops;

namespace Lims6000.ClientUIApiBusiness.Admin.Responses.PrepBatchSops;

[JsonDerivedType(typeof(PrepBatchSopControlSampleRs), typeDiscriminator: nameof(PrepBatchSopControlSampleRs))]
[JsonDerivedType(typeof(PrepBatchSopDupControlSampleRs), typeDiscriminator: nameof(PrepBatchSopDupControlSampleRs))]
public partial class PrepBatchSopControlSampleRs
{
    // Primary Key.   No display.
    public int PrepBatchSopControlSampleId { get; set; }

    // Dropdown control.  Use AdminSelectors.SopBatchPositionTypes
    [Required]
    public string? SopBatchPositionType { get; set; }
    [Required]
    public int? ControlSampleOrder { get; set; }
    public int? QCFactor1 { get; set; }
    public int? QCFactor2 { get; set; }
    public int? QCTargetRangeLow { get; set; }
    public int? QCTargetRangeHigh { get; set; }
    public int? HistoricalDays { get; set; }
    // Dropdown Control. Use AdminSelectors.ControlSampleSpecifications
    [Required]
    public int? ControlSampleSpecification { get; set; }

    [JsonPropertyOrder(100)]
    public List<PrepBatchControlSampleAnalyteSopSpecificationRs> ControlSampleAnalyteSpecificationRss { get; set; } = [];
}

public partial class PrepBatchSopDupControlSampleRs : PrepBatchSopControlSampleRs
{
    public int? PartnerSopControlSampleId { get; set; }
}
