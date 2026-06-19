using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;

namespace NCLims.Models.Lims6000.Analytical;

public class AnalyticalBatchSampleAnalyteResult : BaseModel
{
    public int AnalyticalBatchSopAnalyteId { get; set; }
    public AnalyticalBatchSopAnalyte AnalyticalBatchSopAnalyte { get; set; }
    public int AnalyticalBatchSampleId { get; set; }
    public AnalyticalBatchSample AnalyticalBatchSample { get; set; }
    [NotMapped]
    public double? PercentScaling { get; set; }
    public double? MeasuredResult { get; set; }
    public double? InstrumentLLoq { get; set; }
    public double? InstrumentULoq { get; set; }
    public double? PeakArea { get; set; }
    public double? Concentration { get; set; }
    public double? ServingConcentration { get; set; }
    public double? ContainerConcentration { get; set; }
    public double? LLoq { get; set; }
    public double? ULoq { get; set; }
    public bool? BelowLLoq { get; set; }
    public bool? AboveULoq { get; set; }

    #region QC Results
    public double? DuplicateRpd { get; set; }
    [Column(TypeName = "nvarchar(50)")]
    public QCStatus? QCStatus { get; set; }
    public double? QCPercentRecovery { get; set; }
    #endregion

    public int? SampleAnalyteReportableResultId { get; set; }
    public SampleAnalyteReportableResult SampleAnalyteReportableResult { get; set; }

    [NotMapped]
    public bool HasConcentration => Concentration.HasValue;

    [NotMapped] public bool IsDetectable => HasConcentration && !(BelowLLoq ?? false);
    
    [NotMapped]
    public bool IsOutOfRange => HasConcentration && !(AboveULoq ?? false);
    [NotMapped] public bool IsExcluded => AnalyticalBatchSample?.Excluded ?? false;
    

    public void ClearAllButMeasuredResult()
    {
        Concentration = null;
        LLoq = null;
        ULoq = null; 
        BelowLLoq = null;
        AboveULoq = null;
        DuplicateRpd = null;
        QCPercentRecovery = null;
        QCStatus = null;
    }

    [NotMapped] 
    public AnalyticalBatchSop NavToAnalyticalBatchSop => AnalyticalBatchSopAnalyte.AnalyticalBatchSop;

    [NotMapped]
    public AnalyticalBatchPrepManifestSample AnalyticalBatchPrepManifestSample => (AnalyticalBatchSample as AnalyticalBatchPrepManifestSample);

    [NotMapped]
    public List<(AnalyticalBatchSampleAnalyteResult sampleAnalyteResult, ComputedAnalyteConstituent constituentInfo)> ConstituentSampleAnalyteResults {
        get
        {
            if (!AnalyticalBatchSopAnalyte.Computed)
                throw new InvalidOperationException("This is not a computed analyte.");

            var constituentSars = this.AnalyticalBatchSopAnalyte.ComputedAnalyteConstituents
                .Select(constituentInfo =>
                (
                    this.AnalyticalBatchSample.NonComputedSampleAnalyteResults
                        .Single(nsar => nsar.AnalyticalBatchSopAnalyte.Analyte.Cas.Equals(constituentInfo.Cas,
                            StringComparison.InvariantCultureIgnoreCase)),
                        constituentInfo
                    )
                ).ToList();

            return constituentSars;
        }}
}

public enum QCStatus
{
    [Description("No QC")]
    NoQCPerCondition,
    [Description("Fail")]
    Fail,
    [Description("Pass")]
    Pass,
    [Description("Missing Data")]
    MissingData
}