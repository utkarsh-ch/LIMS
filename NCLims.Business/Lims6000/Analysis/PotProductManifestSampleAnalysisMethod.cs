using NCLims.Data;

namespace NCLims.Business.Lims6000.Analysis;

public class PotProductManifestSampleAnalysisMethod(
    IAnalyticalBatchUtilities analyticalBatchUtilities,
    INCLimsContextFactory ctxFactory)
    : ManifestSampleAnalysisMethod(analyticalBatchUtilities, ctxFactory, null);