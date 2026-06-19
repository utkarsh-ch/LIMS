using System.Diagnostics.CodeAnalysis;
using System.Linq;
using Ardalis.GuardClauses;
using NCLims.Data;
using NCLims.Models.Lims6000;

namespace NCLims.Business.FileParsers;

public class MiMetrcManifestExcelParser : MetrcManifestExcelParser
{
    public MiMetrcManifestExcelParser(
        NCLimsContextFactory ncLimsContextFactory,
        SelectorService selectorService,
        int stateId, int labId)
        : base(ncLimsContextFactory, selectorService, stateId, labId) { }

    protected override int? FindTestCategory([DisallowNull] string columnName, Assay assay)
    {
        Guard.Against.Null(_testCategorySelector, nameof(_testCategorySelector));

        if (columnName == BundleAdditionalKeys)
        {
            // Check if this assay belongs to an AssayBundle and get TestCategoryId from there
            var containingBundle = _allAssayBundles.FirstOrDefault(ab =>
                ab.Assays.Any(a => a.Id == assay.Id));
            return containingBundle?.TestCategoryId ?? _testCategorySelector.Value(TcAdditional).Value;
        }

        if (columnName == ResearchDevelopmentKey)
        {
            return _testCategorySelector.Value(TcResearchDevelopment).Value;
        }

        return null;
    }

    protected override void ValidateParsedRowValuesAcrossColumns(
        int row,
        string rushTestHeader,
        string bundleAdditionalHeader,
        string researchDevelopmentHeader)
    {
        base.ValidateParsedRowValuesAcrossColumns(
            row,
            rushTestHeader,
            bundleAdditionalHeader,
            researchDevelopmentHeader);

        var sampleSpec = Values[row];
    }
}
