using NCLims.Data;

namespace NCLims.Business.Lims6000.Analysis;

public class ForeignMatterSampleAnalysisMethod(
    IAnalyticalBatchUtilities anBatchUtilities,
    INCLimsContextFactory ctxFactory)
    : NonReplicateManifestSampleAnalysisMethod(anBatchUtilities, ctxFactory, null);