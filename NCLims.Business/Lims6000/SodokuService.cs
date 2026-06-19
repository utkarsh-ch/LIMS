using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using NCLims.Data;
using NCLims.Data.Utilities;
using NCLims.Models;

namespace NCLims.Business.Lims6000;

public interface ISodokuService
{
    Task<List<T>> FetchDynamicRows<T>(
        IQueryable<T> drows, 
        int anBatchPrepSampleId, 
        IEnumerable<int> analyteIds,
        DateTime effectiveDate,
        NCLimsContext ncLimsContext,
        bool suppressThrowOnMultipleLimits = false) where T : IDynamicRowModel;

    List<T> FilterEffectiveDate<T>(List<T> drows, DateTime effectiveDate) where T : IDynamicRowModel;

    IQueryable<T> DynamicRowsQuery<T>(
        IQueryable<T> drows,
        int itemTypeId,
        int itemCategoryId,
        int? testCategoryId,
        int clientLicenseTypeId,
        int licenseCategoryId,
        int? potencyCategoryId,
        bool inhaled,
        bool solvent,
        bool reTest,
        IEnumerable<int> analyteIds,
        DateTime effectiveDate) where T : IDynamicRowModel;

    List<T> ChooseHighestRankingDynamicRows<T>(List<T> drows, bool suppressThrowOnMultipleLimits = false) where T : IDynamicRowModel;
    int DynamicQualificationScore(IDynamicRowModel drow);

    Task<List<SodokuService.SodokuDuplicates<T>>> DuplicateTest<T>(
        IQueryable<T> drows,
        IEnumerable<int> analyteIds,
        int stateId,
        NCLimsContext ncLimsContext) where T : IDynamicRowModel;

    Task DisplayDuplicates<T>(List<SodokuService.SodokuDuplicates<T>> dupes, SelectorService selectorService, int stateid) where T : IDynamicRowModel;
}

public class SodokuService : ISodokuService
{
    //   private readonly NCLimsContext _ctx;
    public SodokuService(NCLimsContext ctx)
    {
    }

    public async Task<List<T>> FetchDynamicRows<T>(
        IQueryable<T> drows,
        int prepBatchManifestSampleId,
        IEnumerable<int> analyteIds,
        DateTime effectiveDate,
        NCLimsContext ncLimsContext,
        bool suppressThrowOnMultipleLimits = false) where T : IDynamicRowModel
    {

        var manifestSampleInfo =
            (from pbs in ncLimsContext.PrepBatchManifestSamples
             let sampleAssay = pbs.AssayRequest.SampleAssay
             let sample = sampleAssay.Sample
             let manifest = sample.Manifest
             let clientLicense = manifest.ClientStateLicense
             where pbs.Id == prepBatchManifestSampleId
             select new
             {
                 ItemCategoryId = sample.ItemCategoryId,
                 ItemTypeId = sample.ItemCategory.ItemTypeId,
                 TestCategoryId = sampleAssay.TestCategoryId,
                 ClientLicenseTypeId = clientLicense.ClientLicenseTypeId,
                 ClientLicenseCategoryId = clientLicense.ClientLicenseType.ClientLicenseCategoryId,
                 PotencyCategoryId = sample.PotencyCategoryId,
                 Inhaled = sample.Inhaled,
                 Solvent = sample.Solvent,
                 Retest = sample.Retest,
                 SuppressLimits = sample.ItemCategory.SuppressLimits
             }).SingleOrDefault();

        var sampleInfo = manifestSampleInfo
                         //?? manifestDupSampleInfo
                         ;

        var rows = DynamicRowsQuery(
            drows,
            sampleInfo.ItemTypeId,
            sampleInfo.ItemCategoryId,
            sampleInfo.TestCategoryId,
            sampleInfo.ClientLicenseTypeId,
            sampleInfo.ClientLicenseCategoryId,
            sampleInfo.PotencyCategoryId,
            sampleInfo.Inhaled,
            sampleInfo.Solvent,
            sampleInfo.Retest,
            analyteIds,
            effectiveDate
        ).ToList();

        rows = FilterEffectiveDate(rows, effectiveDate);
        rows = ChooseHighestRankingDynamicRows(rows, suppressThrowOnMultipleLimits);
        return rows;
    }

    public async Task<List<T>> FetchDynamicRows<T>(
     IQueryable<T> drows,
     int itemTypeId,
     int itemCategoryId,
     int? testCategoryId,
     int clientLicenseTypeId,
     int licenseCategoryId,
     int? potencyCategoryId,
     bool inhaled,
     bool solvent,
     bool reTest,
     IEnumerable<int>? analyteIds,  // can be null where not applicable.
     DateTime effectiveDate,
     bool suppressThrowOnMultipleLimits = false) where T : IDynamicRowModel
    {

        var rows = DynamicRowsQuery(
            drows,
            itemTypeId,
            itemCategoryId,
            testCategoryId,
            clientLicenseTypeId,
            licenseCategoryId,
            potencyCategoryId,
            inhaled,
            solvent,
            reTest,
            analyteIds,
            effectiveDate
        ).ToList();

        rows = FilterEffectiveDate(rows, effectiveDate);
        rows = ChooseHighestRankingDynamicRows(rows, suppressThrowOnMultipleLimits);
        return rows;
    }

    public List<T> FilterEffectiveDate<T>(List<T> drows, DateTime effectiveDate) where T : IDynamicRowModel
    {
        var effectiveDrows = drows.GroupBy(d => new
        {
            d.AnalyteId,
            d.ItemTypeId,
            d.ItemCategoryId,
            d.TestCategoryId,
            d.ClientLicenseCategoryId,
            d.ClientLicenseTypeId,
            d.PotencyCategoryId,
            d.Inhaled,
            d.Solvent,
            d.Retest
        }).Select(gd => gd.OrderBy(gd => gd.EffectiveOn).Last())
            .ToList();
        return effectiveDrows;
    }

    public IQueryable<T> DynamicRowsQuery<T>(
        IQueryable<T> drows,
        int itemTypeId,
        int itemCategoryId,
        int? testCategoryId,
        int clientLicenseTypeId,
        int licenseCategoryId,
        int? potencyCategoryId,
        bool inhaled,
        bool solvent,
        bool reTest,
        IEnumerable<int>? analyteIds,
        DateTime effectiveDate) where T : IDynamicRowModel
    {
        var ret =
            from d in drows
            where d.Active
                  && d.EffectiveOn <= effectiveDate
                  && (d.ItemType == null || d.ItemTypeId == itemTypeId)
                  && (d.ItemCategory == null || d.ItemCategoryId == itemCategoryId)
                  && (d.TestCategoryId == null || testCategoryId == null || d.TestCategoryId == testCategoryId)
                  && (d.ClientLicenseTypeId == null || d.ClientLicenseTypeId == clientLicenseTypeId)
                  && (d.ClientLicenseCategoryId == null || d.ClientLicenseCategoryId == licenseCategoryId)
                  && (d.PotencyCategoryId == null || potencyCategoryId == null ||
                      d.PotencyCategoryId == potencyCategoryId)
                  && (d.Inhaled == null || d.Inhaled == inhaled)
                  && (d.Solvent == null || d.Solvent == solvent)
                  && (d.Retest == null || d.Retest == reTest)
                  && (analyteIds == null || analyteIds.Contains(d.AnalyteId))
            select d;
        return ret;
    }

    public virtual List<T> ChooseHighestRankingDynamicRows<T>(List<T> drows, bool suppressThrowOnMultipleLimits = false) where T : IDynamicRowModel
    {
        var groupedDrows = drows.GroupBy(dr => dr.AnalyteId);
        var limits = new List<T>();
        foreach (var g in groupedDrows)
        {
            var orderedLimits =
                g.OrderBy(t => t.ItemTypeId)
                    .ThenBy(t => t.ItemCategoryId)
                    .ThenBy(t => t.ClientLicenseTypeId)
                    .ThenBy(t => t.ClientLicenseCategoryId)
                    .ThenBy(t => t.TestCategoryId)
                    .ThenBy(t => t.PotencyCategoryId)
                    .ThenBy(t => t.Inhaled)
                    .ThenBy(t => t.Solvent)
                    .ToList();

            if (!orderedLimits.Any()) continue;

            var maxScore = orderedLimits.Max(ol => DynamicQualificationScore(ol));
            var winners = orderedLimits.Where(ol => DynamicQualificationScore(ol) == maxScore).ToList();
            if (!suppressThrowOnMultipleLimits)
            {
                if (winners.Count() > 1 && typeof(T) != typeof(InstrumentTypeAnalyteLoq))
                {
                    var drowType = typeof(T);
                    var drowIds = string.Join(',', winners.Select(w => w.Id));
                    throw new InvalidOperationException(
                        $"Multiple dynamicRows found {drowType} with Ids: {drowIds}");
                }
            }

            limits.AddRange(winners);
        }

        return limits;
    }

    public virtual int DynamicQualificationScore(IDynamicRowModel drow)
    {
        var score = 0;
        if (drow.ItemTypeId != null) score++;
        if (drow.ItemCategoryId != null)
        {
            score++;
            if (drow.ItemTypeId is null) score++;  // ItemCategory is a type of ItemType
        }

        if (drow.ClientLicenseCategoryId != null) score++;
        if (drow.ClientLicenseTypeId != null)
        {
            score++;
            if (drow.ClientLicenseCategoryId is null) score++;  // LicenseCategory is a type of LicenseType
        }

        if (drow.ClientLicenseTypeId != null) score++;
        if (drow.TestCategoryId != null) score += 100;
        if (drow.PotencyCategoryId != null) score++;
        if (drow.Inhaled != null) score++;
        if (drow.Solvent != null) score++;
        return score;
    }

    public async Task<List<SodokuDuplicates<T>>> DuplicateTest<T>(
        IQueryable<T> drows,
        IEnumerable<int> analyteIds,
        int stateId,
        NCLimsContext ncLimsContext) where T : IDynamicRowModel
    {
        var effectiveDates = drows.Select(dr => dr.EffectiveOn).Distinct();

        var itemCategories = await ncLimsContext.ItemCategories.AsNoTracking()
            .Include(ic => ic.ItemType)
            .Where(ic => ic.ItemType.StateId == stateId)
            .ToListAsync();

        var licenseTypes = await ncLimsContext.ClientLicenseTypes.AsNoTracking()
            .Include(lt => lt.ClientLicenseCategory)
            .Where(cl => cl.StateId == stateId)
            .ToListAsync();

        var potencyCategoryIds = await ncLimsContext.PotencyCategories.AsNoTracking()
            .Where(po => po.StateId == stateId)
            .Select(po => (int?)po.Id)
            .ToListAsync();

        //        potencyCategoryIds.Add(null);

        var testCategoryIds = await ncLimsContext.TestCategory.AsNoTracking()
            .Where(tc => tc.StateId == stateId)
            .Select(tc => (int?)tc.Id)
            .ToListAsync();

        var inhales = new[] { true, false };
        var solvents = new[] { true, false };
        var retests = new[] { true, false };

        var duplicateRows = new List<SodokuDuplicates<T>>();

        foreach (var effectiveDate in effectiveDates)
            foreach (var ic in itemCategories)
                foreach (var lt in licenseTypes)
                    foreach (var pc in potencyCategoryIds)
                        foreach (var tc in testCategoryIds)
                            foreach (var inhale in inhales)
                                foreach (var solvent in solvents)
                                    foreach (var retest in retests)
                                    {
                                        var rows = DynamicRowsQuery(
                                            drows,
                                            ic.ItemTypeId,
                                            ic.Id,
                                            tc,
                                            lt.Id,
                                            lt.ClientLicenseCategoryId,
                                            pc,
                                            inhale,
                                            solvent,
                                            retest,
                                            analyteIds,
                                            effectiveDate
                                        ).ToList();

                                        rows = ChooseHighestRankingDynamicRows(rows, true);

                                        var groupedByAnalyte =
                                            rows.GroupBy(r => r.AnalyteId)
                                                .ToList();

                                        var dupes = groupedByAnalyte
                                            .Where(gr => gr.Count() > 1)
                                            .SelectMany(gr => gr)
                                            .ToList();

                                        if (!dupes.Any()) continue;

                                        var sodokuDupe = new SodokuDuplicates<T>(

                                            ic.ItemTypeId,
                                            ic.Id,
                                            tc,
                                            pc,
                                            lt.Id,
                                            lt.ClientLicenseCategoryId,
                                            inhale,
                                            solvent,
                                            retest,
                                            dupes);

                                        duplicateRows.Add(sodokuDupe);
                                    }

        return duplicateRows;
    }

    public async Task DisplayDuplicates<T>(List<SodokuDuplicates<T>> dupes, SelectorService selectorService, int stateid) where T : IDynamicRowModel
    {
        var itemTypeSelector = await selectorService.ItemTypes(stateid, false, true);
        var itemCategorySelector = await selectorService.ItemCategories(stateid, false, true);
        var potencyCategorySelector = await selectorService.PotencyCategories(stateid, false, true);
        var clientLicenseTypeSelector = await selectorService.ClientLicenseTypes(stateid, false, true);
        var clientLicenseCategorySelector = await selectorService.ClientLicenseCategories(false, true);
        var testCategorySelector = await selectorService.TestCategories(stateid, false, true);
        var analyteSelector = await selectorService.Analytes(false, true);

        foreach (var dup in dupes)
        {
            var dupInhaled = dup.Inhaled ? "INHALED" : "NOT-INHALED";
            var dupSolvent = dup.Solvent ? "SOLVENT" : "NON-SOLVENT";
            var dupRetest = dup.Retest ? "RETEST" : "NOT-RETEST";
            var criteriaList =
                "ItemType, ItemCategory, TestCategory, PotencyCategory, Inhaled, Solvent, ClientLicenseCategory, ClientLicenseType, Retest";
            var criteria =
                $"Criteria: {itemTypeSelector.Key(dup.ItemTypeId)}, {itemCategorySelector.Key(dup.ItemCategoryId)}, " +
                $"{testCategorySelector.Key(dup.TestCategoryId)}, {potencyCategorySelector.Key(dup.PotencyCategoryId)}, {dupInhaled}, {dupSolvent}, " +
                $"{clientLicenseCategorySelector.Key(dup.ClientLicenseCategoryId)}, {clientLicenseTypeSelector.Key(dup.ClientLicenseTypeId)}, {dupRetest}";
            Debug.WriteLine("");
            Debug.WriteLine(criteriaList);
            Debug.WriteLine(criteria);

            foreach (var row in dup.Duplicates)
            {
                var rowInhaled = row.Inhaled.HasValue
                    ? row.Inhaled.Value ? "INHALED" : "NOT-INHALED"
                    : null;
                var rowSolvent = row.Solvent.HasValue
                    ? row.Solvent.Value ? "SOLVENT" : "NON-SOLVENT"
                    : null;
                var rowRetest = row.Retest ? "RETEST" : "NOT-RETEST";
                var rowCriteria =
                    $"       {analyteSelector.Key(row.AnalyteId)}, {itemTypeSelector.Key(row.ItemTypeId)}, {itemCategorySelector.Key(row.ItemCategoryId)}, " +
                    $"{testCategorySelector.Key(row.TestCategoryId)}, {potencyCategorySelector.Key(row.PotencyCategoryId)}, {rowInhaled}, {rowSolvent}, " +
                    $"{clientLicenseCategorySelector.Key(row.ClientLicenseCategoryId)}, {clientLicenseTypeSelector.Key(row.ClientLicenseTypeId)}, {rowRetest}";
                Debug.WriteLine(rowCriteria);
            }
        }

    }

    public class SodokuDuplicates<T>
    {
        public SodokuDuplicates(
            int itemTypeId,
            int itemCategoryId,
            int? testCategoryId,
            int? potencyCategoryId,
            int clientLicenseTypeId,
            int clientLicenseCategoryId,
            bool inhaled,
            bool solvent,
            bool retest,
            List<T> duplicates)
        {
            if (testCategoryId is null)
            {
                var x = 4;
            }
            ItemTypeId = itemTypeId;
            ItemCategoryId = itemCategoryId;
            TestCategoryId = testCategoryId;
            ClientLicenseTypeId = clientLicenseTypeId;
            ClientLicenseCategoryId = clientLicenseCategoryId;
            PotencyCategoryId = potencyCategoryId;
            Inhaled = inhaled;
            Solvent = solvent;
            Retest = retest;
            Duplicates = duplicates ?? new List<T>();
        }
        public int ItemTypeId { get; set; }
        public int ItemCategoryId { get; set; }
        public int? TestCategoryId { get; set; }
        public int? PotencyCategoryId { get; set; }
        public int ClientLicenseTypeId { get; set; }
        public int ClientLicenseCategoryId { get; set; }
        public bool Inhaled { get; set; }
        public bool Solvent { get; set; }
        public bool Retest { get; set; }
        public List<T> Duplicates { get; set; }
    }
}