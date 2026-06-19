using System.Diagnostics.CodeAnalysis;
using System.Linq;
using NCLims.Data;
using NCLims.Models.Lims6000;

namespace NCLims.Business.FileParsers;

public class OhMetrcManifestExcelParser : MetrcManifestExcelParser
{
    public OhMetrcManifestExcelParser(
        NCLimsContextFactory ncLimsContextFactory,
        SelectorService selectorService,
        int stateId,
        int labId)
        : base(ncLimsContextFactory, selectorService, stateId, labId) { }

    protected override int? FindTestCategory([DisallowNull] string columnName, Assay assay)
    {
        if (columnName == BundleAdditionalKeys)
        {
            // Check if this assay belongs to an AssayBundle and get TestCategoryId from there
            var containingBundle = _allAssayBundles.FirstOrDefault(ab =>
                ab.Assays.Any(a => a.Id == assay.Id));
            return containingBundle?.TestCategoryId;
        }

        if (columnName == ResearchDevelopmentKey)
        {
            return _testCategorySelector.Value(TcResearchDevelopment).Value;
        }

        return null;
    }
}
