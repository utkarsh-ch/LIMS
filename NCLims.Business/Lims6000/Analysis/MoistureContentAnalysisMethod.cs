using System;
using System.Linq;
using NCLims.Data;
using NCLims.Models.Lims6000;
using NCLims.Models.Lims6000.Analytical;

namespace NCLims.Business.Lims6000.Analysis;

public class MoistureContentAnalysisMethod(
    IAnalyticalBatchUtilities analyticalBatchUtilities,
    IMoistureContentService moistureContentService,
    INCLimsContextFactory ctxFactory)
    : ManifestSampleAnalysisMethod(analyticalBatchUtilities, ctxFactory, moistureContentService)
{
    private readonly IAnalyticalBatchUtilities _analyticalBatchUtilities = analyticalBatchUtilities;
    private readonly IMoistureContentService _moistureContentService = moistureContentService;
    private readonly INCLimsContextFactory _ctxFactory = ctxFactory;

    public override void ManifestSampleScaleToConcentration(AnalyticalBatchPrepSample anBatchSample,
        PrepBatchManifestSample prepBatchSample)
    {
        var panTareG = prepBatchSample.PanTareG;
        var grossWetWeight = prepBatchSample.GrossWetWeightG;

        var grossDryWeight = anBatchSample.GrossDryWeightG;

        var wetWeight = _moistureContentService.WetWeightG(panTareG, grossWetWeight);
        var dryWeight = _moistureContentService.DryWeight(panTareG, grossDryWeight);
        var percentLossOnDrying = _moistureContentService.PercentLossOnDrying(wetWeight, dryWeight);

        var moistureSampleAnalyteResult = anBatchSample.SampleAnalyteResults.SingleOrDefault();
        if (moistureSampleAnalyteResult is null)
            throw new InvalidOperationException($"Missing moisture content sampleanalyteresult");

        moistureSampleAnalyteResult.MeasuredResult = percentLossOnDrying;
    }

    public override void PrepControlSampleScaleToConcentration1(
        AnalyticalBatchPrepControlSample anBatchPrepControlSample,
        PrepBatchSample prepBatchSample,
        ControlSampleSopSpecificationDto? controlSpecDto)
    {
    }
}