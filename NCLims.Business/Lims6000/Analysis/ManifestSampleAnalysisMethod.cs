using System;
using NCLims.Data;
using NCLims.Models.Lims6000;
using NCLims.Models.Lims6000.Analytical;

namespace NCLims.Business.Lims6000.Analysis;

public interface IManifestSampleAnalysisMethod
{
    ManifestSampleAnalysisMethod Create(ManifestSampleAnalysisMethodType methodType);

    void ManifestSampleScaleToConcentration(AnalyticalBatchPrepSample anBatchSample,
        PrepBatchManifestSample prepBatchSample);

    double? ScaleToConcentration(
        double? measuredValue,
        double? volume,
        double? dilution,
        double? sampleWeight,
        double scaleFactor);

    void PrepControlSampleScaleToConcentration1(
        AnalyticalBatchPrepControlSample anBatchPrepControlSample,
        PrepBatchSample prepBatchSample,
        ControlSampleSopSpecificationDto? controlSpecDto);
}

public class ManifestSampleAnalysisMethod(
    IAnalyticalBatchUtilities anBatchUtilities,
    INCLimsContextFactory ctxFactory,
    IMoistureContentService moistureContentService) : IManifestSampleAnalysisMethod
{
    protected readonly IAnalyticalBatchUtilities _anBatchUtilities = anBatchUtilities;
    protected readonly INCLimsContextFactory _ctxFactory = ctxFactory;

    public ManifestSampleAnalysisMethod Create(ManifestSampleAnalysisMethodType methodType)
    {
        return methodType switch
        {
            ManifestSampleAnalysisMethodType.PotFlower => new PotFlowerManifestSampleAnalysisMethod(_anBatchUtilities, _ctxFactory, moistureContentService),
            ManifestSampleAnalysisMethodType.PotProduct => new PotProductManifestSampleAnalysisMethod(_anBatchUtilities, _ctxFactory),
            ManifestSampleAnalysisMethodType.MoistureContent => new MoistureContentAnalysisMethod(_anBatchUtilities, moistureContentService, _ctxFactory),
            ManifestSampleAnalysisMethodType.ResidualSolvents => new ResidualSolventAnalysisMethod(_anBatchUtilities, _ctxFactory),
            ManifestSampleAnalysisMethodType.Microbials => new MicrobialSampleAnalysisMethod(_anBatchUtilities, _ctxFactory),
            ManifestSampleAnalysisMethodType.HeavyMetals => new HeavyMetalsSampleAnalysisMethod(_anBatchUtilities, _ctxFactory),
            ManifestSampleAnalysisMethodType.Pesticides => new PesticidesAndMycotoxinsSampleAnalysisMethod(_anBatchUtilities, _ctxFactory),
            ManifestSampleAnalysisMethodType.WaterActivity => new WaterActivityAnalysisMethod(_anBatchUtilities, _ctxFactory),
            ManifestSampleAnalysisMethodType.ForeignMatter => new ForeignMatterSampleAnalysisMethod(_anBatchUtilities, _ctxFactory),
            ManifestSampleAnalysisMethodType.Terpenes => new TerpenesSampleAnalysisMethod(_anBatchUtilities, _ctxFactory),
            _ => throw new ArgumentOutOfRangeException(nameof(methodType), methodType, null)
        };
    }

    public virtual void ManifestSampleScaleToConcentration(AnalyticalBatchPrepSample anBatchSample,
     PrepBatchManifestSample prepBatchSample)
    {
        var volume = prepBatchSample.ExtractionVolumeMl;
        var dilution = prepBatchSample.Dilution;
        var sampleWeight = prepBatchSample.SampleWeightG;
        var scaleFactor = anBatchSample.NavToAnalyticalBatchSop.ConcentrationScaleFactor;

        var useMoistureCorrection = anBatchSample.NavToAnalyticalBatchSop.RequiresMoistureCorrection;
        if (useMoistureCorrection && anBatchSample.PercentLossOnDrying is null) return;

        if (useMoistureCorrection)
        {
            var percentLossOnDrying = anBatchSample.PercentLossOnDrying;
            var wetWeight = sampleWeight;
            var dryWeight = moistureContentService.DryWeightFromPcAndWetWeight(percentLossOnDrying, wetWeight);
            sampleWeight = dryWeight;
        }

        foreach (var sar in anBatchSample.SampleAnalyteResults)
        {
            sar.Concentration = ScaleToConcentration(
                sar.MeasuredResult,
                volume,
                dilution,
                sampleWeight,
                scaleFactor);

            sar.LLoq = ScaleToConcentration(
                sar.InstrumentLLoq,
                volume,
                dilution,
                sampleWeight,
                scaleFactor);

            sar.ULoq = ScaleToConcentration(
                sar.InstrumentULoq,
                volume,
                dilution,
                sampleWeight,
                scaleFactor);
        }
    }

    public virtual void PrepControlSampleScaleToConcentration1(
        AnalyticalBatchPrepControlSample anBatchPrepControlSample,
        PrepBatchSample prepBatchSample,
        ControlSampleSopSpecificationDto? controlSpecDto)
    {
        var volume = prepBatchSample.ExtractionVolumeMl;
        var dilution = prepBatchSample.Dilution;
        var sampleWeight = prepBatchSample.SampleWeightG;
        var scaleFactor = anBatchPrepControlSample.NavToAnalyticalBatchSop.ConcentrationScaleFactor;

        var useMoistureCorrection = anBatchPrepControlSample.NavToAnalyticalBatchSop.RequiresMoistureCorrection;
        if (useMoistureCorrection && anBatchPrepControlSample.PercentLossOnDrying is null) return;

        if (useMoistureCorrection)
        {
            var percentLossOnDrying = anBatchPrepControlSample.PercentLossOnDrying;
            var wetWeight = sampleWeight;
            var dryWeight = moistureContentService.DryWeightFromPcAndWetWeight(percentLossOnDrying, wetWeight);
            sampleWeight = dryWeight;
        }


        switch (controlSpecDto.ControlSampleSpecification.AnalysisType)
        {
            case ControlSampleAnalysis.None:
                return;
            case ControlSampleAnalysis.ScaleBy_Vol_Dil_SW:
                break;
            case ControlSampleAnalysis.ScaleBy_Vol_Dil:
                sampleWeight = 1D;
                break;
            default:
                throw new ArgumentOutOfRangeException();
        }

        foreach (var sar in anBatchPrepControlSample.SampleAnalyteResults)
        {
            sar.Concentration = ScaleToConcentration(
                sar.MeasuredResult,
                volume,
                dilution,
                sampleWeight,
                scaleFactor);

            sar.LLoq = ScaleToConcentration(
                sar.InstrumentLLoq,
                volume,
                dilution,
                sampleWeight,
                scaleFactor);

            sar.ULoq = ScaleToConcentration(
                sar.InstrumentULoq,
                volume,
                dilution,
                sampleWeight,
                scaleFactor);
        }
    }

    public virtual double? ScaleToConcentration(
        double? measuredValue,
        double? volume,
        double? dilution,
        double? sampleWeight,
        double scaleFactor)
    {
        if (measuredValue == null) return null;
        if (volume == null) return null;
        if (dilution == null) return null;
        if (sampleWeight == null) return null;

        return measuredValue.Value * volume.Value * dilution.Value * scaleFactor / sampleWeight;
    }

    public virtual void ClearAllButMeasuredResults(AnalyticalBatchSample analyticalBatchSample)
    {
        foreach (var sar in analyticalBatchSample.SampleAnalyteResults)
            sar.ClearAllButMeasuredResult();
    }


    #region Obsolete, but save here for now

    //public virtual void AnalyzeAllConcentrations(AnalyticalBatchPrepManifestSample manSampleGraph)
    //{
    //    ArgumentNullException.ThrowIfNull(manSampleGraph);
    //    var sampleAnalyteResults = manSampleGraph.SampleAnalyteResults;

    //    AnalyzeSampleConcentration(manSampleGraph);

    //    var sop = manSampleGraph.AnalyticalBatch.AnalyticalBatchSop;
    //    var requiresServingAndContainerResults = sop.RequiresServingAndContainerResults;
    //    if (requiresServingAndContainerResults)
    //        AnalyzeServingAndContainerConcentrations(manSampleGraph);
    //}

    //public virtual void AnalyzeControlSampleConcentrations(AnalyticalBatchPrepControlSample anPrepControlSample,
    //    ControlSampleSpecification? controlSpecification)
    //{
    //    var sampleWeight = anPrepControlSample.PrepBatchSample.SampleWeightG;
    //    var dilution = anPrepControlSample.PrepBatchSample.Dilution;
    //    var volume = anPrepControlSample.PrepBatchSample.ExtractionVolumeMl ??
    //                 anPrepControlSample.PrepBatchSample.InjectionVolumeUl;
    //    var scaleFactor = anPrepControlSample.AnalyticalBatch.AnalyticalBatchSop.ConcentrationScaleFactor;

    //    foreach (var sar in anPrepControlSample.SampleAnalyteResults)
    //    {
    //        switch (controlSpecification.AnalysisType)
    //        {
    //            case ControlSampleAnalysis.ScaleBy_Vol_Dil_SW:
    //                if (sampleWeight is null || volume is null || dilution is null) continue;
    //                sar.Concentration = volume * dilution * scaleFactor / sampleWeight;
    //                break;
    //            case ControlSampleAnalysis.ScaleBy_Vol_Dil:
    //                if (volume is null || dilution is null) continue;
    //                sar.Concentration = volume * dilution * scaleFactor ;
    //                break;
    //            case ControlSampleAnalysis.None:
    //                break;
    //            default:
    //                throw new ArgumentOutOfRangeException();
    //        }
    //    }
    //}


    //public virtual void AnalyzeSampleConcentration(AnalyticalBatchPrepManifestSample manSampleGraph)
    //{
    //    ArgumentNullException.ThrowIfNull(manSampleGraph);

    //    var sampleAnalyteResults = manSampleGraph.SampleAnalyteResults;

    //    // AssertNoPartialMeasuredResults(sampleAnalyteResults);

    //    var pbSample = manSampleGraph.PrepBatchManifestSample;
    //    if (pbSample.Dilution is null || pbSample.ExtractionVolumeMl is null || pbSample.SampleWeightG is null) return;

    //    var dilution = pbSample.Dilution.Value;
    //    var extractionVolume = pbSample.ExtractionVolumeMl.Value;
    //    var sampleWeight = pbSample.SampleWeightG.Value;

    //    var sop = manSampleGraph.AnalyticalBatch.AnalyticalBatchSop;

    //    var requiresMoistureCorrection = sop.RequiresMoistureCorrection;
    //    var percentMoisture = manSampleGraph.PercentLossOnDrying;

    //    if (requiresMoistureCorrection && percentMoisture is null) return;

    //    var sampleDryWeight = requiresMoistureCorrection
    //        ? SampleDryWeight(sampleWeight, percentMoisture.Value)
    //        : sampleWeight;

    //    var scaleFactor = sop.ConcentrationScaleFactor;

    //    foreach (var sar in sampleAnalyteResults)
    //    {
    //        var analyte = sar.AnalyticalBatchSopAnalyte.Analyte.Name;
    //        if (analyte == "CBC")
    //        {
    //            var x = 5;
    //        }

    //        sar.PercentScaling = sop.PercentScaleFactor;
    //        sar.Concentration =
    //            ScaleToConcentration(
    //                sar.MeasuredResult,
    //                sampleDryWeight,
    //                extractionVolume,
    //                dilution,
    //                scaleFactor);
    //        sar.LLoq = (sar.InstrumentLLoq.HasValue)
    //            ? ScaleToConcentration(
    //                sar.InstrumentLLoq,
    //                sampleDryWeight,
    //                extractionVolume,
    //                dilution,
    //                scaleFactor)
    //            : null;
    //        sar.ULoq = (sar.InstrumentULoq.HasValue)
    //            ? ScaleToConcentration(
    //                sar.InstrumentULoq,
    //                sampleDryWeight,
    //                extractionVolume,
    //                dilution,
    //                scaleFactor)
    //            : null;
    //    }
    //}

    //public virtual void AnalyzeServingAndContainerConcentrations(AnalyticalBatchPrepManifestSample manSampleGraph)
    //{
    //    var sampleAnalyteResults = manSampleGraph.SampleAnalyteResults;
    //    var firstSar = sampleAnalyteResults.First();
    //    var prepBatchSample = manSampleGraph.PrepBatchManifestSample;

    //    var manifestSample = prepBatchSample.NavToSample;
    //    var servingSize = manifestSample?.ServingSize;
    //    var servingsPerContainer = manifestSample?.ServingsPerContainer;

    //    if (servingSize is null || servingsPerContainer is null) return;

    //    var servingUnit = manifestSample?.ServingUnit;
    //    var grossWeightG = manifestSample?.GrossWeightG;
    //    var shippedQty = manifestSample?.ShippedQty;
    //    var wetWeight = prepBatchSample?.SampleWeightG;
    //    var productVolume = manifestSample?.RawDataFiles.FirstOrDefault()?.ProductVolumeUl;

    //    var sop = firstSar.NavToAnalyticalBatchSop;
    //    var significantDigits = sop.SignificantDigits;
    //    var formatType = sop.DecimalFormatType;

    //    var servingSizeInGrams = ServingSizeInGrams(
    //        servingUnit,
    //        servingSize,
    //        grossWeightG,
    //        shippedQty,
    //        wetWeight,
    //        productVolume);

    //    if (servingSizeInGrams == null) return;

    //    foreach (var sar in sampleAnalyteResults)
    //    {
    //        if (sar.Concentration is null) continue;
    //        var roundedConcentration = double.Parse(sar.Concentration.FormatDouble(significantDigits, formatType));
    //        sar.ServingConcentration = roundedConcentration * servingSizeInGrams.Value;
    //        sar.ContainerConcentration = sar.ServingConcentration * servingsPerContainer.Value;
    //    }
    //}

    //public virtual double? ServingSizeInGrams(
    //    SampleServingUnit? servingUnit,
    //    double? servingSize,
    //    double? grossWeightG,
    //    double? shippedQty,
    //    double? wetWeightG,
    //    double? productVolumeUl)
    //{
    //    const double gramsPerOz = 28.3495D;
    //    const double fluidOzPerMl = 0.033814D;
    //    const double mlPerFlOz = 1D / fluidOzPerMl;
    //    const double mgPerGram = 1000D;
    //    const double gramPerMg = 1D / mgPerGram;
    //    const double mlPerUl = 1000D;
    //    const double mlPerL = 1000D;

    //    var densityGmPerMl = wetWeightG / productVolumeUl * mlPerUl;

    //    switch (servingUnit)
    //    {
    //        case null:
    //            return null;

    //        case SampleServingUnit.None:
    //            return null;

    //        case SampleServingUnit.Liters:
    //            return servingSize * mlPerL * densityGmPerMl; // (L * ml/L * g/ml = g)

    //        case SampleServingUnit.Milliliters:
    //            return servingSize * densityGmPerMl; // (ml * g/ml = g)

    //        case SampleServingUnit.Mg:
    //            return servingSize * gramPerMg; // (mg * g/mg = g)

    //        case SampleServingUnit.FlOz:
    //            return servingSize * mlPerFlOz * densityGmPerMl; // (floz * ml/floz * g/ml  = g)

    //        case SampleServingUnit.Oz:
    //            return servingSize * gramsPerOz; // (oz * g/oz = g)

    //        case SampleServingUnit.Grams:
    //            return servingSize; // (g = g)

    //        case SampleServingUnit.Each:
    //            if (grossWeightG is null) return null;
    //            if (shippedQty is null) return null;
    //            if (shippedQty == 0D) return null;
    //            return grossWeightG / shippedQty; // (g  / qty = g)

    //        default:
    //            throw new ArgumentOutOfRangeException($"Unknown ServingUnit: {servingUnit}");
    //    }
    //}

    //public virtual double SampleDryWeight(double sampleWetWeight, double percentMoisture)
    //{
    //    var sampleDryWeight = sampleWetWeight - percentMoisture / 100D * sampleWetWeight;
    //    return sampleDryWeight;
    //}

    //public virtual double? ScaleToConcentration(
    //    double? rawValue,
    //    double sampleWeightG,
    //    double extractionVolumeMl,
    //    double dilution,
    //    double scaleFactor
    //    )
    //{
    //    const double litersPerMl = .001D;
    //    if (rawValue == null) return null;
    //    var diluted = rawValue * dilution;
    //    var extracted = diluted * extractionVolumeMl;
    //    var concentration = (extracted / sampleWeightG) * litersPerMl * scaleFactor;
    //    ;
    //    return concentration;
    //}

    //public virtual void AssertNoPartialMeasuredResults(AnalyticalBatchPrepManifestSample manSampleGraph)
    //{
    //    var results = manSampleGraph.SampleAnalyteResults;
    //    var nonComputedResults = results
    //        .Where(r => !r.AnalyticalBatchSopAnalyte.Computed)
    //        .ToList();
    //    var hasMeasurements = nonComputedResults.Any(r => r.MeasuredResult.HasValue);
    //    var hasMissingMeasurements = nonComputedResults.Any(r => !r.MeasuredResult.HasValue);
    //    if (!hasMeasurements || !hasMissingMeasurements) return;
    //    {
    //        var missingAnalytes = nonComputedResults
    //            .Where(r => !r.MeasuredResult.HasValue)
    //            .Select(r => r.AnalyticalBatchSopAnalyte.Analyte.Name);

    //        var missingAnalyteList = string.Join(", ", missingAnalytes);
    //        var sampleNr = manSampleGraph.PrepBatchManifestSample.BatchSampleNr;
    //        throw new InvalidOperationException($"Sample {sampleNr} is missing analytes: {missingAnalyteList}");
    //    }
    //}

    //public virtual void ClearAllButMeasuredResults(IEnumerable<AnalyticalBatchSampleAnalyteResult> results)
    //{
    //    foreach (var r in results)
    //        r.ClearAllButMeasuredResult();
    //}


    //public void EvaluateLoqs(AnalyticalBatchPrepManifestSample manSampleGraph)
    //{
    //    ArgumentNullException.ThrowIfNull(manSampleGraph);
    //    var sop = manSampleGraph.NavToAnalyticalBatchSop;
    //    foreach (var sar in manSampleGraph.SampleAnalyteResults)
    //    {
    //        sar.BelowLLoq = _anBatchUtilities.Compare(sar.Concentration, sop.LLoqComparisonType, sar.LLoq);
    //        sar.AboveULoq = _anBatchUtilities.Compare(sar.Concentration, sop.ULoqComparisonType, sar.ULoq);
    //    }
    //}
    #endregion
}