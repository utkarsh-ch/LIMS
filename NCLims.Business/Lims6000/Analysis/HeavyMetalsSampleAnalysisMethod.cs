using NCLims.Data;

namespace NCLims.Business.Lims6000.Analysis;

public class HeavyMetalsSampleAnalysisMethod(
    IAnalyticalBatchUtilities anBatchUtilities,
    INCLimsContextFactory ctxFactory)
    : ManifestSampleAnalysisMethod(anBatchUtilities, ctxFactory, null)
{
}