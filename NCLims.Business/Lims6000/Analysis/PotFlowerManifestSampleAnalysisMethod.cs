using NCLims.Data;

namespace NCLims.Business.Lims6000.Analysis;

public class PotFlowerManifestSampleAnalysisMethod(
    IAnalyticalBatchUtilities analyticalBatchUtilities,
    INCLimsContextFactory ctxFactory,
    IMoistureContentService moistureContentService)
    : ManifestSampleAnalysisMethod(analyticalBatchUtilities, ctxFactory, moistureContentService);