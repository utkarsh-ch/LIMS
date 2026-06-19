using NCLims.Data;

namespace NCLims.Business.Lims6000.Analysis;

public class NonReplicateManifestSampleAnalysisMethod(
    IAnalyticalBatchUtilities anBatchUtilities,
    INCLimsContextFactory ctxFactory,
    IMoistureContentService moistureContentService)
    : ManifestSampleAnalysisMethod(anBatchUtilities, ctxFactory, moistureContentService)
{
    //public override void AnalyzeSampleConcentration(AnalyticalBatchPrepManifestSample manSampleGraph)
    //{
    //    ArgumentNullException.ThrowIfNull(manSampleGraph);
    //    foreach (var sar in manSampleGraph.SampleAnalyteResults)
    //    {
    //        sar.Concentration = sar.MeasuredResult;
    //        sar.LLoq = sar.InstrumentLLoq;
    //        sar.ULoq = sar.InstrumentULoq;
    //    }
    //}
}