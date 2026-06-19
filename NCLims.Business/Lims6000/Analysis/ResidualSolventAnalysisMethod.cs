using NCLims.Data;

namespace NCLims.Business.Lims6000.Analysis;

public class ResidualSolventAnalysisMethod(
    IAnalyticalBatchUtilities anBatchUtilities,
    INCLimsContextFactory ctxFactory)
    : ManifestSampleAnalysisMethod(anBatchUtilities, ctxFactory, null)
{
    //public override void AnalyzeSampleConcentration(AnalyticalBatchPrepManifestSample manSampleGraph)
    //{
    //    ArgumentNullException.ThrowIfNull(manSampleGraph);

    //    var sampleAnalyteResults = manSampleGraph.SampleAnalyteResults;

    //    ClearAllButMeasuredResults(sampleAnalyteResults);
    //    AssertNoPartialMeasuredResults(manSampleGraph);

    //    var pbSample = manSampleGraph.PrepBatchManifestSample;
    //    if (pbSample.Dilution is null || pbSample.SampleWeightG is null) return;

    //    var dilution = pbSample.Dilution.Value;
    //    var sampleWeight = pbSample.SampleWeightG.Value;

    //    var sop = sampleAnalyteResults.First().NavToAnalyticalBatchSop;

    //    var sampleDryWeight = sampleWeight;

    //    var scaleFactor = sop.ConcentrationScaleFactor;

    //    if (sop.RsaUseNominalValues)
    //    {
    //        if (pbSample.ExtractionVolumeMl is null)
    //            throw new InvalidOperationException($"{pbSample.BatchSampleNr} has null ExtractionVolumeMl");
    //        if (sop.RsaNominalExtractionVolumeL is null)
    //            throw new InvalidOperationException($"RsaNominalExtractionVolume: must have a value in sop {sop.Name}.");
    //        if (sop.RsaNominalSampleWeightG is null)
    //            throw new InvalidOperationException($"RsaNominalSampleWeightG must have a value in sop {sop.Name}.");

    //        var extractionVolume = pbSample.ExtractionVolumeMl.Value;
    //        var rsaNominalExtractionVolumeL = sop.RsaNominalExtractionVolumeL.Value;
    //        var rsaNominalSampleWeightG = sop.RsaNominalSampleWeightG.Value;

    //        foreach (var sar in sampleAnalyteResults)
    //        {
    //            sar.PercentScaling = sop.PercentScaleFactor;
    //            sar.Concentration =
    //                ResidualSolventScaleToConcentrationUsingNominalValues(
    //                    sar.MeasuredResult.Value,
    //                    dilution,
    //                    sampleDryWeight,
    //                    rsaNominalSampleWeightG,
    //                    extractionVolume,
    //                    rsaNominalExtractionVolumeL);

    //            sar.LLoq = (sar.InstrumentLLoq.HasValue)
    //                ? ResidualSolventScaleToConcentrationUsingNominalValues(sar.InstrumentLLoq.Value, dilution,
    //                    sampleDryWeight,
    //                    rsaNominalSampleWeightG,
    //                    extractionVolume,
    //                    rsaNominalExtractionVolumeL)
    //                : null;
    //            sar.ULoq = (sar.InstrumentULoq.HasValue)
    //                ? ResidualSolventScaleToConcentrationUsingNominalValues(sar.InstrumentULoq.Value, dilution,
    //                    sampleDryWeight,
    //                    rsaNominalSampleWeightG,
    //                    extractionVolume,
    //                    rsaNominalExtractionVolumeL)
    //                : null;
    //        }
    //    }
    //    else
    //    {
    //        foreach (var sar in sampleAnalyteResults)
    //        {
    //            if (pbSample.InjectionVolumeUl is null)
    //                throw new InvalidOperationException($"{pbSample.BatchSampleNr} has a null InjectionVolumeUl");

    //            var injectionVolumeUl = pbSample.InjectionVolumeUl.Value;

    //            sar.Concentration =
    //                ResidualSolventScaleToConcentration(
    //                    sar.MeasuredResult.Value,
    //                    injectionVolumeUl,
    //                    dilution,
    //                    sampleDryWeight);
    //            sar.LLoq = (sar.InstrumentLLoq.HasValue)
    //                ? ResidualSolventScaleToConcentration(
    //                    sar.InstrumentLLoq.Value,
    //                    injectionVolumeUl,
    //                    dilution,
    //                    sampleDryWeight)
    //                : null;
    //            sar.ULoq = (sar.InstrumentULoq.HasValue)
    //                ? ResidualSolventScaleToConcentration(
    //                    sar.InstrumentULoq.Value,
    //                    injectionVolumeUl,
    //                    dilution,
    //                    sampleDryWeight)
    //                : null;
    //        }
    //    }
    //}


    //public virtual double ResidualSolventScaleToConcentration(
    //    double rawValue,
    //    double injectionVolumeUl,
    //    double dilutionFactor,
    //    double sampleWeightG)
    //{
    //    if (sampleWeightG <= 0D)
    //        throw new ArgumentException($"Sampleweight {sampleWeightG} must be positive number.",
    //            nameof(sampleWeightG));

    //    ArgumentOutOfRangeException.ThrowIfNegativeOrZero(injectionVolumeUl);

    //    // Measurement performed on an extraction from the sample.
    //    var volumeScaled = rawValue / injectionVolumeUl;

    //    // Scale to actual original sample weight.  
    //    var ret = volumeScaled / sampleWeightG;
    //    return ret;
    //}

    //public virtual double ResidualSolventScaleToConcentrationUsingNominalValues(
    //    double rawValue,
    //    double dilutionFactor,
    //    double sampleWeightG,
    //    double nominalSampleWeightG,
    //    double extractionVolumeL,
    //    double nominalExtractionVolumeL)
    //{
    //    if (sampleWeightG <= 0D) throw new ArgumentException("SampleWeight must be positive.");
    //    if (nominalSampleWeightG <= 0) throw new ArgumentException("nominalSampleWeight must be positive.");

    //    var conc = rawValue * dilutionFactor * nominalSampleWeightG / sampleWeightG
    //        * extractionVolumeL / nominalExtractionVolumeL;

    //    return conc;
    //}

}