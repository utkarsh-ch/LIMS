using NCLims.Business.Lims6000.Analysis;
using NCLims.Models.Enums;
using NCLims.Models.Lims6000.Analytical;

namespace NCLims.Business.Lims6000;

public class AnalyticalBatchSampleVm
{
    public int AnalyticalBatchId { get; set; }
    public int AnalyticalBatchSampleId { get; set; }
    public string BaseSampleNr { get; set; }

    public string BatchSampleNr =>
        ControlSampleSpecification is null 
            ? BaseSampleNr 
            : $"{BaseSampleNr}-{ControlSampleSpecification.ControlSampleType}";

    public int RepNumber { get; set; }
    public ControlSampleSpecification? ControlSampleSpecification { get; set; }
    public string SampleType { get; set; }
    public string Comments { get; set; }
    public int Order { get; set; }
    public int SignificantDigits { get; set; }
    public DecimalFormatType DecimalFormatType { get; set; }

    public double? PanTareG { get; set; }
    public double? GrossWetWeightG { get; set; }

    public double? WetWeightG => MoistureContentService.WetWeightG(PanTareG, GrossWetWeightG);

    public double? WetWeightFormatted =>
        WetWeightG is null
            ? null
            : double.Parse(WetWeightG.FormatDouble(SignificantDigits, DecimalFormatType));

    public double? GrossDryWeightG { get; set; }

    public double? DryWeightG => MoistureContentService.DryWeight(PanTareG, GrossDryWeightG);

    public double? DryWeightFormatted => (DryWeightG is null) 
        ? null 
        : double.Parse(DryWeightG.FormatDouble(SignificantDigits, DecimalFormatType));

    public double? PercentLossOnDrying => MoistureContentService.PercentLossOnDrying(WetWeightG, DryWeightG);

    public double? PercentLossOnDryingFormatted => (PercentLossOnDrying is null)
        ? null
        : double.Parse(PercentLossOnDrying.FormatDouble(SignificantDigits, DecimalFormatType));

    public bool IsPrepBatchSample { get; set; }

    public IMoistureContentService MoistureContentService { get; set; }

    //public void UpdateAnalyticalBatchSample(AnalyticalBatchPrepSample sample)
    //{
    //    sample.GrossDryWeightG = GrossDryWeightG;
    //}

}