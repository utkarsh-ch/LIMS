using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Ardalis.GuardClauses;
using FluentDateTime;
using Microsoft.EntityFrameworkCore;
using NCLims.Data;
using NCLims.Data.Utilities;
using NCLims.Models;
using NCLims.Models.DTOs;
using NCLims.Models.Enums;
using NCLims.Models.Lims6000;
using NCLims.Utilities.EnumOps;
using Telerik.Windows.Documents.Spreadsheet.FormatProviders.OpenXml.Xlsx;

namespace NCLims.Business.FileParsers;

public abstract class MetrcManifestExcelParser : ExcelTableParser
{
    protected int _labId;
    protected readonly int _stateId;
    protected readonly SelectorService _selectorService;

    protected SelectorVm _compositeAssaySelector;
    [DisallowNull] protected SelectorVm _itemCategorySelector;
    protected SelectorVm _itemTypeSelector;
    protected SelectorVm _locationSelector;
    protected NCLimsContextFactory _ncLimsContextFactory;
    protected SelectorVm _assaySelector;
    protected SelectorVm _potencyCategorySelector;
    [DisallowNull] protected SelectorVm _testCategorySelector;
    protected SelectorVm _unitSelector;

    protected List<ItemCategory> _allItemCategories;
    protected List<Assay> _allAssays;
    protected List<AssayBundle> _allAssayBundles;
    protected IEnumerable<string> _assaySlugs;
    protected List<TestAssaysByColumnKey> _testAssaysByColumnKey = new List<TestAssaysByColumnKey>();
    protected string _testAssayColumnKey = string.Empty;

    protected readonly string MetrcManifestNumberKey = nameof(MetrcManifestNumberKey);
    protected readonly string ClientLicenseKey = nameof(ClientLicenseKey);
    protected readonly string ReceivedOnKey = nameof(ReceivedOnKey);
    protected readonly string NeededByKey = nameof(NeededByKey);
    protected readonly string CCOrderNumberKey = nameof(CCOrderNumberKey);
    protected readonly string CCIdKey = nameof(CCIdKey);
    protected readonly string TestCategoryKey = nameof(TestCategoryKey);
    protected readonly string PackageKey = nameof(PackageKey);
    protected readonly string BundleAdditionalKeys = nameof(BundleAdditionalKeys);
    protected readonly string ResearchDevelopmentKey = nameof(ResearchDevelopmentKey);
    protected readonly string RetestKey = nameof(RetestKey);
    protected readonly string RushTestsKey = nameof(RushTestsKey);
    protected readonly string SourceHarvestKey = nameof(SourceHarvestKey);
    protected readonly string SourcePackageKey = nameof(SourcePackageKey);
    protected readonly string ItemKey = nameof(ItemKey);
    protected readonly string ItemCategoryKey = nameof(ItemCategoryKey);
    protected readonly string PotencyCategoryKey = nameof(PotencyCategoryKey);
    protected readonly string InhaledKey = nameof(InhaledKey);
    protected readonly string SolventKey = nameof(SolventKey);
    protected readonly string ServingSizeKey = nameof(ServingSizeKey);
    protected readonly string ServingSizeUnitKey = nameof(ServingSizeUnitKey);
    protected readonly string ServingsPerContainerKey = nameof(ServingsPerContainerKey);
    protected readonly string StrainKey = nameof(StrainKey);
    protected readonly string ShippedQtyKey = nameof(ShippedQtyKey);
    protected readonly string OriginalQtyKey = nameof(OriginalQtyKey);
    protected readonly string GrossWtKey = nameof(GrossWtKey);
    protected readonly string PotencyTargetUnit = nameof(PotencyTargetUnit);
    protected readonly string ThcPotencyTargetLow = nameof(ThcPotencyTargetLow);
    protected readonly string ThcPotencyTargetHigh = nameof(ThcPotencyTargetHigh);
    protected readonly string CbdPotencyTargetLow = nameof(CbdPotencyTargetLow);
    protected readonly string CbdPotencyTargetHigh = nameof(CbdPotencyTargetHigh);
    protected readonly string Notes = nameof(Notes);
    protected readonly string DuplicateSourcePackageReasonKey = nameof(DuplicateSourcePackageReasonKey);

    protected readonly string TcAdditional = "Additional Tests";
    protected readonly string TcResearchDevelopment = "Research/Development";

    protected List<string> VoluntaryTestCategories = new List<string>() { "Voluntary Testing - Terpenes (Plant Material)", "Voluntary Testing - Terpenes (Processed Products)" };

    public static MetrcManifestExcelParser Create(
        NCLimsContextFactory ncLimsContextFactory,
        SelectorService selectorService,
        int stateId,
        string stateAbbreviation,
        int labId)
    {
        MetrcManifestExcelParser newParser = stateAbbreviation switch
        {
            "OH" => new OhMetrcManifestExcelParser(ncLimsContextFactory, selectorService, stateId, labId),
            "MI" => new MiMetrcManifestExcelParser(ncLimsContextFactory, selectorService, stateId, labId),
            _ => throw new ArgumentOutOfRangeException(nameof(stateAbbreviation), stateAbbreviation,
                "Unknown state abbreviation.")
        };
        return newParser;
    }

    protected MetrcManifestExcelParser(
        NCLimsContextFactory ncLimsContextFactory,
        SelectorService selectorService,
        int stateId,
        int labId)
    {
        _labId = labId;
        _ncLimsContextFactory = ncLimsContextFactory;
        _selectorService = selectorService;
        _stateId = stateId;

        _compositeAssaySelector = Task.Run(async () => await _selectorService.CompositeAssays(labId, false, false)).Result;
        _itemCategorySelector = Task.Run(async () => await _selectorService.ItemCategories(stateId, false, false)).Result;
        _itemTypeSelector = Task.Run(async () => await _selectorService.ItemTypes(stateId, false, false)).Result;
        _testCategorySelector = Task.Run(async () => await _selectorService.TestCategories(stateId, false, false)).Result;

        _allItemCategories = Task.Run(async () => await AllItemCategories()).Result;
        _allAssays = Task.Run(async () => await AllAssays()).Result;
        _allAssayBundles = Task.Run(async () => await AllAssayBundles()).Result;
        _locationSelector = _selectorService.SampleLocationsSelector(false);
        _assaySelector = Task.Run(async () => await _selectorService.Assays(labId, false, false)).Result;
        _assaySlugs = Task.Run(async () => await AssaySlugs(labId)).Result;
        _potencyCategorySelector = Task.Run(async () => await _selectorService.PotencyCategories(stateId, false, false)).Result;
        _unitSelector = _selectorService.SampleServingUnitSelector(false);
    }

    public virtual void GenerateFieldSpecs()
    {
        FieldSpecs = new List<FileParserFieldSpec>
        {
            new FileParserFieldSpec(MetrcManifestNumberKey, "METRC Manifest Number", typeof(long), true, 50),
            new FileParserFieldSpec(ClientLicenseKey, "Client License", typeof(string), true, 150),
            new FileParserFieldSpec(ReceivedOnKey, "Received On", typeof(DateTime), true),
            new FileParserFieldSpec(NeededByKey, "Needed By", typeof(DateTime), true),
            new FileParserFieldSpec(CCOrderNumberKey, "CC Order Number", typeof(string), true, 50),
            new FileParserFieldSpec(CCIdKey, "CC ID #", typeof(string), true, 5),
            new FileParserFieldSpec(BundleAdditionalKeys, "Bundle/Additional", typeof(string), false, 150),
            new FileParserFieldSpec(ResearchDevelopmentKey, "Research/Development", typeof(string), false, 150),
            new FileParserFieldSpec(RetestKey, "Re-test", typeof(string), false, 5),
            new FileParserFieldSpec(PackageKey, "Package", typeof(string), true, 50),
            new FileParserFieldSpec(RushTestsKey, "Rush Tests", typeof(string), false, 150),
            new FileParserFieldSpec(SourceHarvestKey, "Source Harvest", typeof(string), false, 2000),
            new FileParserFieldSpec(SourcePackageKey, "Source Package", typeof(string), false, 50),
            new FileParserFieldSpec(ItemKey, "Item", typeof(string), true, 150),
            new FileParserFieldSpec(ItemCategoryKey, "Metrc Category", typeof(string), true, 150),
            new FileParserFieldSpec(PotencyCategoryKey, "Potency Category", typeof(string), false, 150),
            new FileParserFieldSpec(InhaledKey, "Inhaled?", typeof(string), false, 5),
            new FileParserFieldSpec(SolventKey, "Solvent?", typeof(string), false, 5),
            new FileParserFieldSpec(ServingSizeKey, "Serving Size", typeof(double), false),
            new FileParserFieldSpec(ServingSizeUnitKey, "Serving Size Units", typeof(string), false, 50),
            new FileParserFieldSpec(ServingsPerContainerKey, "Servings per Container", typeof(int), false),
            new FileParserFieldSpec(StrainKey, "Item Strain", typeof(string), false, 150),
            new FileParserFieldSpec(ShippedQtyKey, "Shipped Qty.", typeof(double), true),
            new FileParserFieldSpec(GrossWtKey, "Gross Wgt.", typeof(double), false),
            new FileParserFieldSpec(OriginalQtyKey, "Original Qty", typeof(double), false),
            new FileParserFieldSpec(Notes, "Notes", typeof(string), false, 4000 ),
            new FileParserFieldSpec(PotencyTargetUnit, "Potency Target Unit", typeof(string), false),
            new FileParserFieldSpec(ThcPotencyTargetLow, "Thc Potency Target Low", typeof(float), false),
            new FileParserFieldSpec(ThcPotencyTargetHigh, "Thc Potency Target High", typeof(float), false),
            new FileParserFieldSpec(CbdPotencyTargetLow, "Cbd Potency Target Low", typeof(float), false),
            new FileParserFieldSpec(CbdPotencyTargetHigh, "Cbd Potency Target High", typeof(float), false),
            new FileParserFieldSpec(DuplicateSourcePackageReasonKey, "Duplicate Reason", typeof(string), false, 500),
        };
    }

    public virtual async Task AddTestAssaysToSamples(Sample sample, IEnumerable<TestAssaysByColumnKey> allSampleTests, NCLimsContext ctx, Dictionary<string, object> sampleSpec)
    {
        var rushAssays = allSampleTests.Where(tp => tp.ColumnName == RushTestsKey).SelectMany(sm => sm.Assays).ToList();
        var samplesTests = allSampleTests.Where(tp => tp.ColumnName != RushTestsKey).ToList();

        foreach (var sampleTest in samplesTests)
        {
            foreach (var assay in sampleTest.Assays)
            {
                var isRush = rushAssays.Any(r => r.Id == assay.Id);
                var neededBy = isRush ? DateTime.Today : (DateTime)sampleSpec[NeededByKey];
                var testCategoryId = sampleTest.TestCategoryId ?? samplesTests.FirstOrDefault(st => st.TestCategoryId != null)?.TestCategoryId;

                var sampleAssay = new SampleAssay
                {
                    AssayId = assay.Id,
                    TestCategoryId = testCategoryId
                };

                var assayRequest = new AssayRequest
                {
                    SampleAssay = sampleAssay,
                    NeededBy = neededBy,
                    Rush = isRush,
                    FromManifest = true,
                    ManifestSampleTypeId = sample.ManifestSampleTypeId ?? 0
                };

                sampleAssay.AssayRequests.Add(assayRequest);
                sample.SampleAssays.Add(sampleAssay);
            }
        }
    }

    protected int BuildTestAssaysByColumn(int row, string columnName, bool itemTypeIsPlant)
    {
        var toBeParsed = Values[row][columnName] as string;

        if (string.IsNullOrWhiteSpace(toBeParsed)) return 0;

        var testItems = toBeParsed.Split(',', StringSplitOptions.RemoveEmptyEntries);
        if (testItems.Length == 0) return 0;

        testItems = testItems.Select(t => t.Trim()).ToArray();

        foreach (var item in testItems)
        {
            var itemSlug = item.ToUpper();

            // First check if it's an AssayBundle (composite)
            var foundBundle = _allAssayBundles.FirstOrDefault(ab => ab.Slug == itemSlug);
            if (foundBundle != null)
            {
                // It's an AssayBundle - get the child assays
                var requestedAssaysFromBundle = foundBundle.Assays.ToList();

                CorrectCannabinoidForItemType(itemTypeIsPlant, requestedAssaysFromBundle);

                // Create a placeholder Assay to represent the bundle for tracking
                var bundleAsAssay = new Assay { Id = foundBundle.Id, Name = foundBundle.Name, Slug = foundBundle.Slug };
                UpdateTestAssaysByColumnKey(row, columnName, bundleAsAssay, requestedAssaysFromBundle);
                continue;
            }

            // Check for individual assays
            var foundAssays = _allAssays.Where(c => c.Slug == itemSlug).ToList();
            foreach (var foundAssay in foundAssays)
            {
                // Check if this is a cannabinoid assay (by name convention - contains "cannabinoid" or "potency")
                var isCannabinoidAssay = foundAssay.Name.ToLower().Contains("cannabinoid") ||
                                         foundAssay.Name.ToLower().Contains("potency");

                if (isCannabinoidAssay)
                {
                    var assayIsFlower = foundAssay.Name.ToLower().Contains("flower");
                    if (assayIsFlower != itemTypeIsPlant) continue;
                }

                UpdateTestAssaysByColumnKey(row, columnName, foundAssay);
            }
        }

        return testItems.Count();
    }

    protected virtual void BuildAllTestAssaysByColumn(int row, bool itemTypeIsPlant)
    {
        if (BuildTestAssaysByColumn(row, BundleAdditionalKeys, itemTypeIsPlant) > 0)
            _testAssayColumnKey = BundleAdditionalKeys;
        if (BuildTestAssaysByColumn(row, ResearchDevelopmentKey, itemTypeIsPlant) > 0)
            _testAssayColumnKey = ResearchDevelopmentKey;
        BuildTestAssaysByColumn(row, RushTestsKey, itemTypeIsPlant);
    }

    private void CorrectCannabinoidForItemType(bool itemTypeIsPlant, List<Assay> requestedAssaysFromBundle)
    {
        // Find cannabinoid assay by name convention (contains "cannabinoid" or "potency")
        var foundCannabinoidAssay = requestedAssaysFromBundle
            .FirstOrDefault(a => a.Name.ToLower().Contains("cannabinoid") || a.Name.ToLower().Contains("potency"));

        if (foundCannabinoidAssay == null) return;

        var assayIsFlower = foundCannabinoidAssay.Name.ToLower().Contains("flower");

        if (assayIsFlower == itemTypeIsPlant) return;

        requestedAssaysFromBundle.Remove(foundCannabinoidAssay);

        // Find the correct cannabinoid assay for the item type
        var correctCannabisAssay = _allAssays.FirstOrDefault(a =>
            (a.Name.ToLower().Contains("cannabinoid") || a.Name.ToLower().Contains("potency"))
            && itemTypeIsPlant == a.Name.ToLower().Contains("flower"));

        if (correctCannabisAssay != null)
        {
            requestedAssaysFromBundle.Add(correctCannabisAssay);
        }
    }

    protected List<Assay> DuplicateAssaysBetweenBundleAdditionAndResearchDevelopment(int row)
    {
        var duplicatesBetweenBundleAdditionAndResearchDevelopment = TestAssaysByColumnKey.DuplicateAssayList(
            TestAssaysByColumnKey.Get(_testAssaysByColumnKey, row, BundleAdditionalKeys),
            TestAssaysByColumnKey.Get(_testAssaysByColumnKey, row, ResearchDevelopmentKey));

        return duplicatesBetweenBundleAdditionAndResearchDevelopment.ToList();
    }

    protected virtual int? FindTestCategory(string columnName, Assay assay)
    {
        return null;
    }

    private string FullCcId(Dictionary<string, object> sampleSpec)
    {
        var fullCcId = (string.IsNullOrWhiteSpace((string)sampleSpec[CCOrderNumberKey])
                        || (string.IsNullOrWhiteSpace((string)sampleSpec[CCIdKey])))
            ? null
            : $"{(string)sampleSpec[CCOrderNumberKey]}.{((string)sampleSpec[CCIdKey]).PadLeft(4, '0')}";
        return fullCcId;
    }

    protected bool MakeManifest(Manifest manifest)
    {
        if (manifest.Samples.Count != Values.Count)
            throw new InvalidOperationException("Sample count does not equal spreadsheet row count.");

        var ccId = Convert.ToString(Values[0][CCOrderNumberKey]);
        manifest.ConfidentCannabisId = String.IsNullOrEmpty(ccId) ? null : ccId;
        manifest.ReceivedOn = Values[0][ReceivedOnKey] as DateTime? ?? DateTime.Now;
        manifest.NeededBy = Values[0][NeededByKey] as DateTime? ?? DateTime.Today.AddBusinessDays(3);

        if (!Values.Any()) return false;

        var metrcManifestNr = Values[0][MetrcManifestNumberKey].ToString();
        metrcManifestNr = metrcManifestNr.Length < 10
            ? metrcManifestNr.PadLeft(10, '0')
            : metrcManifestNr;

        manifest.MetrcManifestId = metrcManifestNr;

        // Get duplicate reason from any row that has it
        manifest.DuplicateSourcePackageReason = Values
            .Select(v => v[DuplicateSourcePackageReasonKey] as string)
            .FirstOrDefault(r => !string.IsNullOrWhiteSpace(r));

        return true;
    }

    public virtual async Task MapValuesToModel(Manifest manifest)
    {
        await using var ctx = _ncLimsContextFactory.Create;
        var clientLicense = Values[0][ClientLicenseKey] as string;

        if (!MakeManifest(manifest)) return;

        var isValidLicense = await IsValidLicense(clientLicense, _stateId, ctx);
        if (!isValidLicense)
        {
            Errors.Add($"License {clientLicense} not found");
            return;
        }

        var licenseId = await RetrieveLicenseId(clientLicense, _stateId, ctx);

        UpdateManifestWithClientInfo(manifest, licenseId);

        var valueIndex = 0;
        foreach (var sample in manifest.Samples)
        {
            var sampleSpec = Values[valueIndex];

            ValidatePotencyTarget(sampleSpec);

            if (Errors.Count() > 0)
                return;

            UpdateSample(sample, sampleSpec);

            // SampleAssays are not created during import - they require BatchSop FKs
            // which are only available when batches are created later
            // var testAssays = _testAssaysByColumnKey.Where(tp => tp.Row == valueIndex);
            // await AddTestAssaysToSamples(sample, testAssays, ctx, sampleSpec);

            // Set BundledSlug directly from Excel (Bundle/Additional column)
            var bundleSlug = sampleSpec[BundleAdditionalKeys] as string;
            if (!string.IsNullOrWhiteSpace(bundleSlug))
            {
                sample.BundledSlug = bundleSlug.Trim().ToUpper();
            }

            valueIndex++;
        }
    }

    private void ValidatePotencyTarget(Dictionary<string, object> sampleSpec)
    {
        if (sampleSpec[PotencyTargetUnit] != null)
        {
            try
            {
                var potencyTargetUnit = Convert.ToString(sampleSpec[PotencyTargetUnit]).FromDescription<PotencyTargetUnitEnum>();
            }
            catch
            {
                Errors.Add($"Invalid PotencyTargetUnit");
            }
        }
        if (Convert.ToDouble(sampleSpec[ThcPotencyTargetLow]) > Convert.ToDouble(sampleSpec[ThcPotencyTargetHigh]))
        {
            Errors.Add($"ThcPotencyTargetLow cannot be higher than ThcPotencyTargetHigh");
        }
        if (Convert.ToDouble(sampleSpec[CbdPotencyTargetLow]) > Convert.ToDouble(sampleSpec[CbdPotencyTargetHigh]))
        {
            Errors.Add($"CbdPotencyTargetLow cannot be higher than CbdPotencyTargetHigh");
        }
    }

    private void MapBundleSlugs(Sample sample, NCLimsContext ctx)
    {
        var assayIds = sample.SampleAssays.Select(sa => sa.AssayId).Distinct().ToList();
        var testCategoryIds = sample.SampleAssays.Select(sa => sa.TestCategoryId).Distinct().ToList();
        var assaySlugs = ctx.Assays.Where(a => assayIds.Contains(a.Id)).Select(a => a.Slug).ToList();
        var testCategories = ctx.TestCategory.Where(t => testCategoryIds.Contains(t.Id)).Select(t => t.Name);
        if (testCategories.Any(p => p == TcResearchDevelopment))
        {
            sample.BundledSlug = "R&D";
        }
        else
        {
            var testCategory = testCategories.Where(p => p != TcResearchDevelopment && p != TcAdditional && !VoluntaryTestCategories.Contains(p)).SingleOrDefault();
            sample.BundledSlug = ctx.Assays.FirstOrDefault(a => a.Name == testCategory && a.LabId == sample.LabId)?.Slug;
        }
        sample.BundledPanelSlugs = string.Join(",", assaySlugs);
    }

    public virtual void ParseManifestSpreadsheet(Stream stream)
    {
        try
        {
            var workbook = new XlsxFormatProvider().Import(stream);
            var worksheet = workbook.Worksheets[0];
            Parse(worksheet, 0, 0, 0, new List<string>() { CCOrderNumberKey, CCIdKey });
        }
        catch (Exception e)
        {
            Errors.Add($"Corrupted manifest: {e.Message}");
        }
    }

    protected Task RemoveDuplicateTestAssaysBySample(int row, string columnName)
    {
        var allTestAssays = TestAssaysByColumnKey.Get(_testAssaysByColumnKey, row, columnName).ToList();

        var compositeTestAssaySlugs = allTestAssays.Where(ta => ta.IsComposite).SelectMany(a => a.Assays).Select(x => x.Slug).ToList();

        var singleTests = allTestAssays.Where(ta => !ta.IsComposite && ta.Assays.Any(x => compositeTestAssaySlugs.Contains(x.Slug)));

        foreach (var testAssaysByColumnKey in singleTests)
        {
            testAssaysByColumnKey.Assays.RemoveAll(ta => compositeTestAssaySlugs.Contains(ta.Slug));
        }

        return null;
    }

    protected Task RemoveDuplicateTestAssaysBySample(int row, string columnName, int? testCategoryIdBaseSet, int? testCategoryIdRemovingSet)
    {
        if (testCategoryIdBaseSet is null || testCategoryIdRemovingSet is null) return null;

        var baseSetListOfTestAssays = TestAssaysByColumnKey.Get(_testAssaysByColumnKey, row, columnName)
            .ToList()
            .SingleOrDefault(tas => tas.TestCategoryId == testCategoryIdBaseSet);

        var removeDuplicateFromListOfTestAssays = TestAssaysByColumnKey.Get(_testAssaysByColumnKey, row, columnName)
            .ToList()
            .SingleOrDefault(tas => tas.TestCategoryId == testCategoryIdRemovingSet);

        var baseAssays = baseSetListOfTestAssays?.Assays ?? new List<Assay>();

        var removingAssays = removeDuplicateFromListOfTestAssays?.Assays ?? new List<Assay>();

        var intersection = removingAssays?.Intersect(baseAssays).ToList();

        if (removeDuplicateFromListOfTestAssays != null)
            removeDuplicateFromListOfTestAssays.Assays = removingAssays.Except(intersection).ToList();

        return null;
    }

    public virtual async Task<int> RetrieveLicenseId(string clientLicense, int stateId, NCLimsContext ctx)
    {
        Guard.Against.Null(ctx, $"Missing ( '{nameof(NCLimsContext)}'");

        var licenseId = await ctx.ClientStateLicenses
            .Where(l =>
                l.LicenseNumber == clientLicense
                && l.ClientLicenseType.StateId == stateId
                && !l.Deleted
                && l.Active)
            .Select(l => l.Id)
            .SingleAsync();

        return licenseId;
    }

    public virtual async Task<bool> IsValidLicense(string clientLicense, int stateId, NCLimsContext ctx)
    {
        Guard.Against.Null(ctx, $"Missing ( '{nameof(NCLimsContext)}'");

        var count = await ctx.ClientStateLicenses
            .Where(l =>
                l.LicenseNumber == clientLicense
                && l.ClientLicenseType.StateId == stateId
                && !l.Deleted
                && l.Active)
            .Select(l => l.Id)
            .CountAsync();

        return count == 1;
    }

    protected virtual bool IsItemTypePlant(int row)
    {
        Guard.Against.Null(_itemCategorySelector, $"Missing ( '{nameof(_testCategorySelector)}'");

        var itemCategoryId = _itemCategorySelector.Value(Values[row][ItemCategoryKey] as string).Value;
        var itemTypeIsPlant = _allItemCategories.Single(ic => ic.Id == itemCategoryId).ItemType.Name == "Plant";
        return itemTypeIsPlant;
    }

    protected virtual void UpdateManifestWithClientInfo(Manifest manifest, int licenseId)
    {
        manifest.ClientStateLicenseId = licenseId;
    }

    protected virtual void UpdateSample(Sample sample, Dictionary<string, object> sampleSpec)
    {
        sample.ReceivedOn = (DateTime?)sampleSpec[ReceivedOnKey];
        sample.MetrcPackageNr = (string)sampleSpec[PackageKey];
        sample.SourceHarvestInfo = (string)sampleSpec[SourceHarvestKey];
        sample.SourcePackageNr = (string)sampleSpec[SourcePackageKey];
        sample.ItemBrand = (string)sampleSpec[ItemKey];
        sample.ItemCategoryId = _itemCategorySelector.Value((string)sampleSpec[ItemCategoryKey]).Value;
        sample.Strain = (string)sampleSpec[StrainKey];
        sample.ShippedQty = (double?)sampleSpec[ShippedQtyKey];
        sample.GrossWeightG = (double?)sampleSpec[GrossWtKey];
        sample.OriginalPackageQuantity = (double?)sampleSpec[OriginalQtyKey];
        sample.Notes = (string)sampleSpec[Notes];
        sample.PotencyTargetUnit = sampleSpec[PotencyTargetUnit] == null ? null : Convert.ToString(sampleSpec[PotencyTargetUnit]).FromDescription<PotencyTargetUnitEnum>();
        sample.ThcPotencyTargetLow = sampleSpec[ThcPotencyTargetLow] == null ? null : (float)Convert.ToDouble(sampleSpec[ThcPotencyTargetLow]);
        sample.ThcPotencyTargetHigh = sampleSpec[ThcPotencyTargetHigh] == null ? null : (float)Convert.ToDouble(sampleSpec[ThcPotencyTargetHigh]);
        sample.CbdPotencyTargetLow = sampleSpec[CbdPotencyTargetLow] == null ? null : (float)Convert.ToDouble(sampleSpec[CbdPotencyTargetLow]);
        sample.CbdPotencyTargetHigh = sampleSpec[CbdPotencyTargetHigh] == null ? null : (float)Convert.ToDouble(sampleSpec[CbdPotencyTargetHigh]);

        sample.Location = SampleLocation.Received;

        var fullCcId = FullCcId(sampleSpec);

        sample.ConfidentCannabisId = fullCcId;

        if (sampleSpec[PotencyCategoryKey] is null)
            sample.PotencyCategoryId = (int?)null;
        else
            sample.PotencyCategoryId =
                _potencyCategorySelector.Value((string)sampleSpec[PotencyCategoryKey]).Value;
        sample.Inhaled = AsBool((string)sampleSpec[InhaledKey]);
        sample.Solvent = AsBool((string)sampleSpec[SolventKey]);
        sample.Retest = AsBool((string)sampleSpec[RetestKey]);
        sample.ServingSize = (double?)sampleSpec[ServingSizeKey];

        var servingUnit = (string)sampleSpec[ServingSizeUnitKey];
        sample.ServingUnit = (string)sampleSpec[ServingSizeUnitKey] is null
            ? SampleServingUnit.None
            : servingUnit.FromDescription<SampleServingUnit>();

        sample.ServingsPerContainer = (int?)sampleSpec[ServingsPerContainerKey];
    }

    private Task UpdateTestAssaysByColumnKey(int row, string columnName, Assay assay)
    {
        var list = new List<Assay> { assay };

        UpdateTestAssaysByColumnKey(row, columnName, assay, list);

        return null;
    }

    protected virtual Task UpdateTestAssaysByColumnKey(int row, string columnName, Assay compositeAssay, List<Assay> assays)
    {
        var testCategoryId = FindTestCategory(columnName, compositeAssay);

        var st = _testAssaysByColumnKey.SingleOrDefault(tas =>
            tas.Row == row &&
            tas.ColumnName == columnName &&
            tas.TestCategoryId == testCategoryId);

        if (st is null)
        {
            st = new TestAssaysByColumnKey()
            {
                ColumnName = columnName,
                IsComposite = assays.Count() > 1,
                Assays = assays,
                Row = row,
                TestCategoryId = testCategoryId
            };

            _testAssaysByColumnKey.Add(st);
        }
        else
            st.Assays.AddRange(assays);

        st.Assays = st.Assays.Distinct().ToList();

        return null;
    }

    public virtual void ValidateParsedValues()
    {
        HasAllSameValues(MetrcManifestNumberKey);
        IntegerWithinRange(MetrcManifestNumberKey, 1L, 9999999999L);
        HasAllSameValues(ClientLicenseKey);
        MatchesRegex(CCIdKey, "^[0-9]+$", "must only contain digits");
        HasUniqueValues(CCIdKey);
        HasAllSameValues(ReceivedOnKey);
        EarlierThan(ReceivedOnKey, DateTime.Today.AddDays(1).Date);
        LaterThan(NeededByKey, DateTime.Today.AddDays(-1).Date);
        HasStringLength(PackageKey, 24);
        HasUniqueValues(PackageKey);
        HasValidSelectorValues(ItemCategoryKey, _itemCategorySelector);

        var bundleSlugs = _allAssayBundles.Select(ab => ab.Slug);
        HasProperValuesInAssayList(BundleAdditionalKeys, _allAssays, _compositeAssaySelector, _assaySelector, bundleSlugs);
        HasProperValuesInAssayList(ResearchDevelopmentKey, _allAssays, _compositeAssaySelector, _assaySelector, bundleSlugs);
        HasProperValuesInAssayList(RushTestsKey, _allAssays, _compositeAssaySelector, _assaySelector, bundleSlugs);

        HasYesNoOrBlank(RetestKey);
        HasYesNoOrBlank(InhaledKey);
        HasYesNoOrBlank(SolventKey);
        HasValidSelectorValues(PotencyCategoryKey, _potencyCategorySelector);
        HasValidSelectorValues(ServingSizeUnitKey, _unitSelector);

        ValidateDuplicateSourcePackages();
    }

    protected virtual void ValidateDuplicateSourcePackages()
    {
        try
        {
            if (Values == null || Values.Count == 0)
            {
                return;
            }

            var duplicateSourcePackages = new Dictionary<string, List<int>>();

            for (int i = 0; i < Values.Count; i++)
            {
                if (!Values[i].ContainsKey(SourcePackageKey))
                {
                    continue;
                }

                var sourcePackage = Values[i][SourcePackageKey] as string;
                if (!string.IsNullOrWhiteSpace(sourcePackage))
                {
                    if (!duplicateSourcePackages.ContainsKey(sourcePackage))
                    {
                        duplicateSourcePackages[sourcePackage] = new List<int>();
                    }
                    duplicateSourcePackages[sourcePackage].Add(i + 2);
                }
            }

            var duplicatesFound = duplicateSourcePackages.Where(d => d.Value.Count > 1).ToList();
            if (duplicatesFound.Any())
            {
                // Check if any row has a duplicate reason
                var hasDuplicateReason = Values.Any(v =>
                    !string.IsNullOrWhiteSpace(v[DuplicateSourcePackageReasonKey] as string));

                if (!hasDuplicateReason)
                {
                    foreach (var kvp in duplicatesFound)
                    {
                        var sourcePackage = kvp.Key;
                        var rows = kvp.Value;
                        Errors.Add($"Duplicate Source Package '{sourcePackage}' found {rows.Count} times in rows: {string.Join(", ", rows)}. If you still want to proceed, add reason in 'Duplicate Reason' column.");
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Errors.Add($"Error validating duplicate source packages: {ex.Message}");
        }
    }

    public virtual void ValidateParsedValuesAcrossColumns()
    {
        _testAssaysByColumnKey = new List<TestAssaysByColumnKey>();

        var bundleAdditionalHeader = FieldSpecs.Single(fs => fs.FieldName == BundleAdditionalKeys).HeaderSignature;
        var researchDevelopmentHeader = FieldSpecs.Single(fs => fs.FieldName == ResearchDevelopmentKey).HeaderSignature;
        var rushTestHeader = FieldSpecs.Single(fs => fs.FieldName == RushTestsKey).HeaderSignature;

        for (var row = 0; row < Values.Count; row++)
        {
            ValidateParsedRowValuesAcrossColumns(row, bundleAdditionalHeader, researchDevelopmentHeader, rushTestHeader);
        }
    }

    protected virtual void ValidateParsedRowValuesAcrossColumns(
        int row,
        string bundleAdditionalHeader,
        string researchDevelopmentHeader,
        string rushTestHeader)
    {
        var itemTypeIsPlant = IsItemTypePlant(row);

        BuildAllTestAssaysByColumn(row, itemTypeIsPlant);

        var testAssayHeader = FieldSpecs.SingleOrDefault(fs => fs.FieldName == _testAssayColumnKey)?.HeaderSignature;

        if (testAssayHeader != null)
        {
            RemoveDuplicateTestAssaysBySample(row, _testAssayColumnKey);

            var allTestAssays = TestAssaysByColumnKey.GetAssays(TestAssaysByColumnKey.Get(_testAssaysByColumnKey, row, _testAssayColumnKey));

            var rushNotContainedInTestAssays =
                TestAssaysByColumnKey.GetAssays(
                        TestAssaysByColumnKey.Get(_testAssaysByColumnKey, row, RushTestsKey))
                    .Where(rt => !allTestAssays.Contains(rt)).ToList();

            if (rushNotContainedInTestAssays.Any())
                foreach (var assay in rushNotContainedInTestAssays)
                    Errors.Add(
                        $"{rushTestHeader} {assay.Slug} ({assay.Name}) is not in either {bundleAdditionalHeader} or {researchDevelopmentHeader} in row {row + 2}");
        }
    }

    #region DB Calls
    protected async Task<List<ItemCategory>> AllItemCategories()
    {
        await using var ctx = _ncLimsContextFactory.Create;
        return await ctx.ItemCategories.AsNoTracking()
            .Include(ic => ic.ItemType)
            .Where(ic =>
                ic.StateId == _stateId
                && !ic.Deleted
                && ic.Active)
            .ToListAsync();
    }

    protected async Task<List<Assay>> AllAssays()
    {
        await using var ctx = _ncLimsContextFactory.Create;
        return await ctx.Assays.AsNoTracking()
            .Where(a =>
                a.LabId == _labId
                && !a.Deleted
                && a.Active)
            .ToListAsync();
    }

    protected async Task<List<AssayBundle>> AllAssayBundles()
    {
        await using var ctx = _ncLimsContextFactory.Create;
        return await ctx.AssayBundles.AsNoTracking()
            .Include(ab => ab.Assays)
            .Where(ab =>
                ab.LabId == _labId
                && !ab.Deleted
                && ab.Active)
            .ToListAsync();
    }

    protected async Task<IEnumerable<string>> AssaySlugs(int labId)
    {
        await using var ctx = _ncLimsContextFactory.Create;
        return await ctx.Assays.AsNoTracking()
            .Where(a =>
                a.LabId == _labId
                && !a.Deleted
                && a.Active)
            .Select(a => a.Slug)
            .OrderBy(s => s)
            .ToListAsync();
    }

    #endregion
}

public class TestAssaysByColumnKey
{
    public string ColumnName { get; set; }
    public bool IsComposite { get; set; }
    public List<Assay> Assays { get; set; }
    public int Row { get; set; }
    public int? TestCategoryId { get; set; }

    public static IEnumerable<Assay> CombinedAssayList(IEnumerable<TestAssaysByColumnKey> firstList, IEnumerable<TestAssaysByColumnKey> secondList)
    {
        var first = GetAssays(firstList);
        var second = GetAssays(secondList);
        var ret = first.Union(second);

        return ret;
    }

    public static IEnumerable<Assay> DuplicateAssayList(IEnumerable<TestAssaysByColumnKey> firstList, IEnumerable<TestAssaysByColumnKey> secondList)
    {
        var first = GetAssays(firstList);
        var second = GetAssays(secondList);
        var ret = first.Intersect(second);

        return ret;
    }

    public static IEnumerable<TestAssaysByColumnKey> Get(IEnumerable<TestAssaysByColumnKey> list, int row, string columnName)
    {
        var ret = list.Where(tas =>
            tas.Row == row &&
            tas.ColumnName == columnName);

        return ret;
    }

    public static IEnumerable<Assay> GetAssays(IEnumerable<TestAssaysByColumnKey> list)
    {
        var ret = list.SelectMany(sm => sm.Assays);

        return ret;
    }
}
