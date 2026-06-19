using NCLims.Data;

namespace NCLims.Business.Lims6000.Analysis;

public class TerpenesSampleAnalysisMethod(
    IAnalyticalBatchUtilities anBatchUtilities,
    INCLimsContextFactory ctxFactory)
    : ManifestSampleAnalysisMethod(anBatchUtilities, ctxFactory, null)
{
}