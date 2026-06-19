using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using NCLims.Models.Lims6000.Analytical;

namespace NCLims.Models.Lims6000;

public class AnalyticalBatchSop : BatchSop
{
    public int? InstrumentTypeId { get; set; }
    public InstrumentType InstrumentType { get; set; }
    public bool SuppressLoqsForComputedAnalytes { get; set; }
    public bool RequiresMoistureCorrection { get; set; }
    public bool RequiresServingAndContainerResults { get; set; }
    public ReportPercentType ReportPercentType { get; set; }
    public double ConcentrationScaleFactor { get; set; }
    public double PercentScaleFactor { get; set; }

    [StringLength(50)]
    public string MeasuredUnits { get; set; }
    [StringLength(50)]
    public string ReportingUnits { get; set; }

    public bool RsaUseNominalValues { get; set; }
    public double? RsaNominalSampleWeightG { get; set; }
    public double? RsaNominalExtractionVolumeL { get; set; }

    [Column(TypeName = "nvarchar(24)")] // Forces an EF value conversion to store the name of the enum value.
    public ManifestSampleAnalysisMethodType AnalysisMethodType { get; set; }
    [Column(TypeName = "nvarchar(24)")] // Forces an EF value conversion to store the name of the enum value.
    public AggregateRollupMethodType AggregateRollupMethodType { get; set; }
    [Column(TypeName = "nvarchar(24)")] // Forces an EF value conversion to store the name of the enum value.
    public NcComparisonType LLoqComparisonType { get; set; }
    [Column(TypeName = "nvarchar(24)")] // Forces an EF value conversion to store the name of the enum value.
    public NcComparisonType ULoqComparisonType { get; set; }
    [Column(TypeName = "nvarchar(24)")] // Forces an EF value conversion to store the name of the enum value.
    public NcComparisonType ActionLimitComparisonType { get; set; }
    public bool RollupRsd { get; set; }
    public bool AllowPartialAnalyteResults { get; set; }

    public ICollection<AnalyticalBatchSopControlSample> AnalyticalBatchSopControlSamples { get; set; } = [];
    public ICollection<AnalyticalBatchSopAnalyte> AnalyticalBatchSopAnalytes { get; set; } = [];
    public ICollection<AnalyticalBatch> AnalyticalBatches { get; set; } = [];
    public ICollection<SopAnalysisReviewComponent> SopAnalysisReviewComponents { get; set; } = [];
    public ICollection<PrepBatchSopAnalyticalBatchSop> PrepBatchSopAnalyticalBatchSops { get; set; } = [];
}