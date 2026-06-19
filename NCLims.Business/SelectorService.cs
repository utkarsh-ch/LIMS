using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using NCLims.Models;
using NCLims.Models.DTOs;
using NCLims.Models.Enums;
using NCLims.Models.Lims6000;
using NCLims.Models.Lims6000.Analytical;
using NCLims.Models.Lims6000.LabAssets;
using Telerik.DataSource.Extensions;
using NCLims.Data;
using NCLims.Data.Utilities;

namespace NCLims.Business;

public interface ISelectorService
{
    Task<SelectorVm> Analytes(bool orderByKey, bool isFirstElementBlank);
    Task<SelectorVm> AnalyteCas(bool orderByKey, bool isFirstElementBlank);
    Task<SelectorVm> Assays(int labId, bool orderByKey, bool isFirstElementBlank);
    Task<SelectorVm> CompositeAssays(int labId, bool orderByKey, bool isFirstElementBlank);
    Task<SelectorVm> Compounds(bool orderByKey, bool isFirstElementBlank);
    Task<SelectorVm> InstrumentTypes(int labId, bool orderByKey, bool isFirstElementBlank);
    Task<SelectorVm> ClientLicenseTypes(int stateId, bool orderByKey, bool isFirstElementBlank);
    Task<SelectorVm> ClientLicenseCategories(bool orderByKey, bool isFirstElementBlank);
    SelectorVm DayFilterSelector(bool orderByValue);
    Task<SelectorVm> ItemCategories(int stateId, bool orderByKey, bool isFirstElementBlank);
    Task<SelectorVm> ItemTypes(int stateId, bool orderByKey, bool isFirstElementBlank);
    SelectorVm LabBatchSamplePanelStatusSelector(bool orderByValue);
    SelectorVm LabBatchTypeSelector(bool orderByValue);
    SelectorVm AssetTypes(bool orderByValue);
    SelectorVm ReagentDispositions(bool orderByValue);
    SelectorVm DecimalFormatTypes(bool orderByValue);
    SelectorVm SopBatchPositionTypes(bool orderByValue);
    SelectorVm ControlSampleTypes(bool orderByValue);
    SelectorVm ControlSampleCategories(bool orderByValue);
    SelectorVm ControlSampleAnalyses(bool orderByValue);
    SelectorVm ControlSampleQCSources(bool orderByValue);
    SelectorVm ControlSamplePassCriteria(bool orderByValue);
    SelectorVm QCConditions(bool orderByValue);
    SelectorVm AnalysisMethodTypes(bool orderByValue);
    SelectorVm EnumTypes<T>(bool orderByValue) where T: System.Enum;
    SelectorVm InstrumentFileParserTypes(bool orderByValue); 
    SelectorVm SampleLocationsSelector(bool orderByKey);
    SelectorVm SampleServingUnitSelector(bool orderByKey);
    Task<SelectorVm> States(bool orderByKey, bool isFirstElementBlank);
    Task<SelectorVm> StateAbbreviations(bool orderByKey, bool isFirstElementBlank);
    Task<SelectorVm> ManifestSampleTypeNames(int labId, bool orderByKey, bool isFirstElementBlank);
    Task<SelectorVm> ManifestSampleTypeSlugs(int labId, bool orderByKey, bool isFirstElementBlank);
    Task<SelectorVm> LabSlugs(bool orderByKey, bool isFirstElementBlank);
    Task<SelectorVm> TestCategories(int stateId, bool orderByKey, bool isFirstElementBlank);
    Task<SelectorVm> PotencyCategories(int stateId, bool orderByKey, bool isFirstElementBlank);
    Task<SelectorVm> PrepBatchSops(int labId, bool orderByKey, bool isFirstElementBlank);
    Task<SelectorVm> AnalyticalBatchSops(int labId, bool orderByKey, bool isFirstElementBlank);
    Task<SelectorVm> DBEnums(int labId, string enumName, bool orderByKey, bool isFirstElementBlank);
    Task<SelectorVm> LabAssetsSelector(int labAssetTypeId, DateTime effectiveBy, bool orderByKey, bool isFirstElementBlank);
    Task<SelectorVm> DurableLabAssetSelector(int labId, bool orderByKey, bool isFirstElementBlank);
    Task<SelectorVm> LabAssetTypeSelector(int labId, bool orderByKey, bool isFirstElementBlank);
    Task<SelectorVm> InstrumentsSelector(int instrumentTypeId, DateTime effectiveBy, bool orderByKey, bool isFirstElementBlank);
    Task<SelectorVm> UsersByRoleSelector(int roleId, int labId, bool orderByKey, bool isFirstElementBlank);
    Task<SelectorVm> UsersByRoleSelector(string roleName, int labId, bool orderByKey, bool isFirstElementBlank);
    Task<SelectorVm> UsersByRoleAndPermissionSelector(string roleName, string permission, int labId, bool orderByKey, bool isFirstElementBlank);
    Task<SelectorVm> SopEnumSelector(int sopId, string name, bool orderByKey, bool isFirstElementBlank);
    Task<SelectorVm> SopEnumTypeSelector(int labId, bool orderByKey, bool isFirstElementBlank);
    Task<SelectorVm> UsersSelector(int labId, bool orderByKey, bool isFirstElementBlank);
    Task<SelectorVm> Roles(bool orderByKey, bool isFirstElementBlank);
    Task<SelectorVm> LabAssetVendors(int labId, bool orderByKey, bool isFirstElementBlank);
    Task<SelectorVm> UserRoles(int labId, bool orderByKey, bool isFirstElementBlank);
    Task<SelectorVm> DBEnumTypes(int labId, bool orderByKey, bool isFirstElementBlank);
    Task<SelectorVm> CCSampleTypes(bool orderByKey, bool isFirstElementBlank);
    public SelectorVm EnumSelector<T>(bool orderByKey) where T : Enum;
    Task<SelectorVm> UserLabs(int userId, bool orderByKey, bool isFirstElementBlank);
    Task<SelectorVm> ControlSampleSpecifications(int labId, bool orderByKey, bool isFirstElementBlank);
    Task<SelectorVm> AllUsers(bool orderByKey, bool isFirstElementBlank);
    Task<SelectorVm> Labs(bool orderByKey, bool isFirstElementBlank);
}

public class SelectorService : ISelectorService
{
    private readonly INCLimsContextFactory _ctxFactory;

    public SelectorService(INCLimsContextFactory ctxFactory)
    {
        _ctxFactory = ctxFactory;
    }

    public async Task<SelectorVm> Analytes(bool orderByKey, bool isFirstElementBlank)
    {
        await using var ctx = _ctxFactory.Create;
        return await ctx.Analytes.AsNoTracking()
            .ToSelectorVmAsync(orderByKey, isFirstElementBlank);
    }

    public async Task<SelectorVm> AnalyteCas(bool orderByKey, bool isFirstElementBlank)
    {
        await using var ctx = _ctxFactory.Create;

        return await ctx.Analytes.AsNoTracking()
            .Select(q => new KeyValuePair<string, int?>(q.Cas, q.Id))
            .ToSelectorVmAsync(orderByKey, isFirstElementBlank);
    }

    public async Task<SelectorVm> Compounds(bool orderByKey, bool isFirstElementBlank)
    {
        await using var ctx = _ctxFactory.Create;

        return await ctx.Analytes.AsNoTracking()
            .Select(q => new KeyValuePair<string, int?>($"{q.Cas}: {q.Name}", q.Id))
            .ToSelectorVmAsync(orderByKey, isFirstElementBlank);
    }

    public async Task<SelectorVm> Assays(int labId, bool orderByKey, bool isFirstElementBlank)
    {
        await using var ctx = _ctxFactory.Create;
        return await ctx.Assays.AsNoTracking()
            .Where(a =>
                a.LabId == labId
                && a.Active
                && !a.Deleted)
            .Select(a => new KeyValuePair<string, int?>(a.Name, a.Id))
            .ToSelectorVmAsync(orderByKey, isFirstElementBlank);
    }

    /// <summary>
    /// Returns AssayBundles (composite assay groups) for the given lab.
    /// In LIMS6000, AssayBundle replaces the concept of composite assays from LIMS5000.
    /// </summary>
    public async Task<SelectorVm> CompositeAssays(int labId, bool orderByKey, bool isFirstElementBlank)
    {
        await using var ctx = _ctxFactory.Create;
        return await ctx.AssayBundles.AsNoTracking()
            .Where(ab =>
                ab.LabId == labId
                && ab.Active
                && !ab.Deleted)
            .Select(ab => new KeyValuePair<string, int?>(ab.Name, ab.Id))
            .ToSelectorVmAsync(orderByKey, isFirstElementBlank);
    }

    public async Task<SelectorVm> InstrumentTypes(int labId, bool orderByKey, bool isFirstElementBlank)
    {
        await using var ctx = _ctxFactory.Create;
        return await ctx.InstrumentTypes.AsNoTracking()
            .Where(clt =>
                clt.LabId == labId
                && clt.Active
                && !clt.Deleted)
            .Select(br => new KeyValuePair<string, int?>(
                br.Name, br.Id))
            .ToSelectorVmAsync(orderByKey, isFirstElementBlank);
    }

    public async Task<SelectorVm> ClientLicenseTypes(int stateId, bool orderByKey, bool isFirstElementBlank)
    {
        await using var ctx = _ctxFactory.Create;
        return await ctx.ClientLicenseTypes.AsNoTracking()
            .Where(clt =>
                clt.StateId == stateId
                && clt.Active
                && !clt.Deleted)
            .Select(br => new KeyValuePair<string, int?>(
                br.Name, br.Id))
            .ToSelectorVmAsync(orderByKey, isFirstElementBlank);
    }

    public async Task<SelectorVm> ClientLicenseCategories(bool orderByKey, bool isFirstElementBlank)
    {
        await using var ctx = _ctxFactory.Create;
        return await ctx.ClientLicenseCategories.AsNoTracking()
            .Where(clt =>
                clt.Active
                && !clt.Deleted)
            .Select(br => new KeyValuePair<string, int?>(
                br.Name, br.Id))
            .ToSelectorVmAsync(orderByKey, isFirstElementBlank);
    }

    public async Task<SelectorVm> Clients(int labId, bool orderByKey, bool isFirstElementBlank)
    {
        await using var ctx = _ctxFactory.Create;
        return await ctx.Clients.AsNoTracking()
            .Where(clt =>
                clt.Active
                && !clt.Deleted
                && clt.LabId == labId)
            .Select(br => new KeyValuePair<string, int?>(
                $"{br.Id}: {br.Name}", br.Id))
            .ToSelectorVmAsync(orderByKey, isFirstElementBlank);
    }


    public SelectorVm DayFilterSelector(bool orderByValue)
    {
        var selector = new SelectorVm();
        selector.FromEnum<Manifest.DayFilterType>(orderByValue);
        return selector;
    }

    public async Task<SelectorVm> ItemCategories(int stateId, bool orderByKey, bool isFirstElementBlank)
    {
        await using var ctx = _ctxFactory.Create;
        return await ctx.ItemCategories.AsNoTracking()
            .Where(ic =>
                ic.ItemType.StateId == stateId
                && ic.Active)
            .Select(br => new KeyValuePair<string, int?>(
                br.Name, br.Id))
            .ToSelectorVmAsync(orderByKey, isFirstElementBlank);
    }

    public async Task<SelectorVm> ItemTypes(int stateId, bool orderByKey, bool isFirstElementBlank)
    {
        await using var ctx = _ctxFactory.Create;
        return await ctx.ItemTypes.AsNoTracking()
            .Where(ic =>
                ic.StateId == stateId
                && ic.Active)
            .Select(br => new KeyValuePair<string, int?>(
                br.Name, br.Id))
            .ToSelectorVmAsync(orderByKey, isFirstElementBlank);
    }

    public SelectorVm LabBatchSamplePanelStatusSelector(bool orderByValue)
    {
        var selector = new SelectorVm();
        selector.FromEnum<LabBatchSamplePanel.LabBatchSamplePanelStatus>(orderByValue);
        return selector;
    }

    public SelectorVm LabBatchTypeSelector(bool orderByValue)
    {
        var selector = new SelectorVm();
        selector.FromEnum<LabBatch.LabBatchType>(orderByValue);
        return selector;
    }

    public SelectorVm AssetTypes(bool orderByValue)
    {
        var selector = new SelectorVm();
        selector.FromEnum<AssetType>(orderByValue);
        return selector;
    }

    public SelectorVm ReagentDispositions(bool orderByValue)
    {
        var selector = new SelectorVm();
        selector.FromEnum<ReagentDisposition>(orderByValue);
        return selector;
    }

    public SelectorVm DecimalFormatTypes(bool orderByValue)
    {
        var selector = new SelectorVm();
        selector.FromEnum<DecimalFormatType>(orderByValue);
        return selector;
    }

    public SelectorVm SopBatchPositionTypes(bool orderByValue)
    {
        var selector = new SelectorVm();
        selector.FromEnum<SopBatchPositionType>(orderByValue);
        return selector;
    }

    public SelectorVm ControlSampleTypes(bool orderByValue)
    {
        var selector = new SelectorVm();
        selector.FromEnum<ControlSampleType>(orderByValue);
        return selector;
    }

    public SelectorVm ControlSampleCategories(bool orderByValue)
    {
        var selector = new SelectorVm();
        selector.FromEnum<ControlSampleCategory>(orderByValue);
        return selector;
    }

    public SelectorVm ControlSampleAnalyses(bool orderByValue)
    {
        var selector = new SelectorVm();
        selector.FromEnum<ControlSampleAnalysis>(orderByValue);
        return selector;
    }

    public SelectorVm ControlSampleQCSources(bool orderByValue)
    {
        var selector = new SelectorVm();
        selector.FromEnum<ControlSampleQCSource>(orderByValue);
        return selector;
    }

    public SelectorVm ControlSamplePassCriteria(bool orderByValue)
    {
        var selector = new SelectorVm();
        selector.FromEnum<ControlSamplePassCriteria>(orderByValue);
        return selector;
    }

    public async Task<SelectorVm> ControlSampleSpecifications(int labId, bool orderByKey, bool isFirstElementBlank)
    {
        await using var ctx = _ctxFactory.Create;
        return await ctx.ControlSampleSampleSpecifications
            .Where(s => 
                s.Active
                && s.LabId == labId)
            .Select(s => new KeyValuePair<string, int?>(s.ControlSampleType.ToString(), s.Id))
            .ToSelectorVmAsync(orderByKey, isFirstElementBlank);
    }

    public SelectorVm QCConditions(bool orderByValue)
    {
        var selector = new SelectorVm();
        selector.FromEnum<QCCondition>(orderByValue);
        return selector;
    }

    public SelectorVm AnalysisMethodTypes(bool orderByValue)
    {
        var selector = new SelectorVm();
        selector.FromEnum<ManifestSampleAnalysisMethodType>(orderByValue);
        return selector;
    }

    public SelectorVm EnumTypes<T>(bool orderByValue) where T: System.Enum
    {
        var selector = new SelectorVm();
        selector.FromEnum<T>(orderByValue);
        return selector;
    }


    public SelectorVm InstrumentFileParserTypes(bool orderByValue)
    {
        var selector = new SelectorVm();
        selector.FromEnum<InstrumentFileParserType>(orderByValue);
        return selector;
    }

    public SelectorVm SampleLocationsSelector(bool orderByKey)
    {
        var locations = new SelectorVm();
        locations.FromEnum<SampleLocation>(orderByKey);
        return locations;
    }

    public SelectorVm SampleServingUnitSelector(bool orderByKey)
    {
        var units = new SelectorVm();
        units.FromEnum<SampleServingUnit>(orderByKey);
        return units;
    }

    public SelectorVm EnumSelector<T>(bool orderByKey) where T: Enum
    {
        var ret = new SelectorVm();
        ret.FromEnum<T>(orderByKey);
        return ret;
    }

    public async Task<SelectorVm> States(bool orderByKey, bool isFirstElementBlank)
    {
        await using var ctx = _ctxFactory.Create;
        return await ctx.States.AsNoTracking()
            .ToSelectorVmAsync(orderByKey, isFirstElementBlank);
    }

    public async Task<SelectorVm> StateAbbreviations(bool orderByKey, bool isFirstElementBlank)
    {
        await using var ctx = _ctxFactory.Create;
        return await ctx.States.AsNoTracking()
            .Where(s => s.Active)
            .Select(s => new KeyValuePair<string, int?>(s.Abbreviation, s.Id))
            .ToSelectorVmAsync(orderByKey, isFirstElementBlank);
    }

    public async Task<SelectorVm> ManifestSampleTypeNames(int labId, bool orderByKey, bool isFirstElementBlank)
    {
        await using var ctx = _ctxFactory.Create;

        return await ctx.ManifestSampleTypes.AsNoTracking()
            .Where(s => s.Active
            && s.LabId == labId)
            .Select(s => new KeyValuePair<string, int?>(s.Name, s.Id))
            .ToSelectorVmAsync (orderByKey, isFirstElementBlank);
    }

    public async Task<SelectorVm> ManifestSampleTypeSlugs(int labId, bool orderByKey, bool isFirstElementBlank)
    {
        await using var ctx = _ctxFactory.Create;

        return await ctx.ManifestSampleTypes.AsNoTracking()
            .Where(s => 
                s.Active
  //              && s.LabId == labId
                )
            .Select(s => new KeyValuePair<string, int?>(s.Slug, s.Id))
            .ToSelectorVmAsync(orderByKey, isFirstElementBlank);
    }

    public async Task<SelectorVm> LabSlugs(bool orderByKey, bool isFirstElementBlank)
    {
        await using var ctx = _ctxFactory.Create;
        return await ctx.Labs.AsNoTracking()
            .Where(s => s.Active)
            .Select(s => new KeyValuePair<string, int?>(s.Slug, s.Id))
            .ToSelectorVmAsync(orderByKey, isFirstElementBlank);
    }

    public async Task<SelectorVm> TestCategories(int stateId, bool orderByKey, bool isFirstElementBlank)
    {
        await using var ctx = _ctxFactory.Create;
        return await ctx.TestCategory.AsNoTracking()
            .Where(ic =>
                ic.StateId == stateId
                && ic.Active)
            .Select(br => new KeyValuePair<string, int?>(
                br.Name, br.Id))
            .ToSelectorVmAsync(orderByKey, isFirstElementBlank);
    }

    public async Task<SelectorVm> AllTestCategories(bool orderByKey, bool isFirstElementBlank)
    {
        await using var ctx = _ctxFactory.Create;

        var distinctQuery = ctx.TestCategory
            .AsNoTracking()
            .Where(tc => tc.Active)
            .GroupBy(tc => tc.Name)
            .Select(g => new
            {
                Name = g.Key,
                Id = g.Min(x => x.Id)
            })
            .Select(x => new KeyValuePair<string, int?>(x.Name, x.Id));

        return await distinctQuery.ToSelectorVmAsync(orderByKey, isFirstElementBlank);
    }

    public async Task<SelectorVm> PotencyCategories(int stateId, bool orderByKey, bool isFirstElementBlank)
    {
        await using var ctx = _ctxFactory.Create;
        return await ctx.PotencyCategories.AsNoTracking()
            .Where(ic =>
                ic.StateId == stateId
                && ic.Active)
            .Select(br => new KeyValuePair<string, int?>(
                br.Name, br.Id))
            .ToSelectorVmAsync(orderByKey, isFirstElementBlank);
    }

    public async Task<SelectorVm> PrepBatchSops(int labId, bool orderByKey, bool isFirstElementBlank)
    {
        await using var ctx = _ctxFactory.Create;
        return await ctx.PrepBatchSops
            .Where(sop =>
                sop.LabId == labId
                && sop.Active)
            .Select(br => new KeyValuePair<string, int?>(
                $"{br.Name}, #{br.Sop} v{br.Version}", br.Id))
            .ToSelectorVmAsync(orderByKey, isFirstElementBlank);
    }

    public async Task<SelectorVm> AnalyticalBatchSops(int labId, bool orderByKey, bool isFirstElementBlank)
    {
        await using var ctx = _ctxFactory.Create;
        return await ctx.AnalyticalBatchSops
            .Where(sop =>
                sop.LabId == labId
                && sop.Active)
            .Select(br => new KeyValuePair<string, int?>(
                $"{br.Name} - #{br.Sop} v{br.Version}", br.Id))
            .ToSelectorVmAsync(orderByKey, isFirstElementBlank);
    }

    public async Task<SelectorVm> DBEnums(int labId, string enumName, bool orderByKey, bool isFirstElementBlank)
    {
        await using var ctx = _ctxFactory.Create;

        var query = ctx.DBEnums.AsNoTracking()
            .Where(ic =>
                ic.LabId == labId
                && ic.Active
                && ic.Enum == enumName)
            .Select(br => new KeyValuePair<string, int?>(
                br.Name, br.Id));

        var ret = await query.ToSelectorVmAsync(orderByKey, isFirstElementBlank);
        return ret;
    }

    public async Task<SelectorVm> DBEnumTypes(int labId, bool orderByKey, bool isFirstElementBlank)
    {
        await using var ctx = _ctxFactory.Create;

        var enums = await ctx.DBEnums.AsNoTracking()
            .Where(ic =>
                ic.LabId == labId
                && ic.Active)
            .Select(db => db.Enum)
            .Distinct()
            .ToListAsync();

        var i = 1;
        var kvPairs = enums
            .Select(e => new KeyValuePair<string, int?>(e, i++))
            .ToList();

        if (orderByKey)
            kvPairs = kvPairs.OrderBy(kv => kv.Key).ToList();

        var svm = new SelectorVm();
        svm.Selectors.AddRange(kvPairs);
        
        return svm;
    }

    public async Task<SelectorVm> LabAssetsSelector(int labAssetTypeId, DateTime effectiveBy, bool orderByKey, bool isFirstElementBlank)
    {
        await using var ctx = _ctxFactory.Create;

        var assets = ctx.LabAssets.AsNoTracking()
            .Where(la =>
                la.LabAssetTypeId == labAssetTypeId
                && la.Active
                && la.EffectiveOn <= effectiveBy
            );

        var durableAssets = await assets.OfType<DurableLabAsset>()
            .Where(da => !da.OutOfService)
            .Select(la => new KeyValuePair<string, int?>(
                la.NCTLId, la.Id))
            .ToSelectorVmAsync(orderByKey, isFirstElementBlank);

        var reagents = await assets.OfType<ReagentLabAsset>()
            .Where(dal =>
                dal.Status == ReagentDisposition.InUse
                && dal.ExpiresOn > effectiveBy)
            .Select(la => new KeyValuePair<string, int?>(
                la.NCTLId, la.Id))
            .ToSelectorVmAsync(orderByKey, isFirstElementBlank);

        return (durableAssets.Selectors.Any()) ? durableAssets : reagents;
    }

    public async Task<SelectorVm> DurableLabAssetSelector(int labId, bool orderByKey, bool isFirstElementBlank)
    {
        await using var ctx = _ctxFactory.Create;
        var dlats = await ctx.LabAssets
            .Where(la =>
                la.LabAssetType.AssetType == AssetType.DurableAsset
                && la.LabAssetType.LabId == labId)
            .Select(la => new KeyValuePair<string, int?>(
                string.Join(", ", la.LabAssetType.Category, la.LabAssetType.SubCategory, la.LabAssetType.SubSubCategory) + $": {la.NCTLId}", la.Id)
                )
            .ToSelectorVmAsync(orderByKey, isFirstElementBlank );

        return dlats;
    }

    public async Task<SelectorVm> LabAssetTypeSelector(int labId, bool orderByKey, bool isFirstElementBlank)
    {
        await using var ctx = _ctxFactory.Create;
        var lats = await ctx.LabAssetTypes
            .Where(lat => lat.LabId == labId)
            .Select(lat => new
            {
                LabAssetType = lat.AssetType,
                Id = lat.Id,
                Name = string.Join(", ", lat.Category, lat.SubCategory, lat.SubSubCategory)
            })
            .ToListAsync();
            

        var durs = lats
            .Where(l => l.LabAssetType == AssetType.DurableAsset)
            .OrderBy(l => l.Name)
            .Select(l => new KeyValuePair<string, int?>(
                $"Durable: {l.Name}", l.Id))
            .ToList();

        var purchased = lats
            .Where(l => l.LabAssetType == AssetType.PurchasedReagent)
            .OrderBy(l => l.Name)
            .Select(l => new KeyValuePair<string, int?>(
                $"Purchased: {l.Name}", l.Id))
            .ToList();

        var prepared = lats
            .Where(l => l.LabAssetType == AssetType.PreparedReagent)
            .OrderBy(l => l.Name)
            .Select(l => new KeyValuePair<string, int?>(
                $"Prepared: {l.Name}", l.Id))
            .ToList();

        var ret = durs.Concat(prepared).Concat(purchased)
            .ToList();

        ret = ret.Select(r => new KeyValuePair<string, int?>(r.Key.TrimEnd(' ', ','), r.Value)).ToList();

        var selectorVm = new SelectorVm();
        selectorVm.Selectors.AddRange(ret);
        return selectorVm;
    }

    public async Task<SelectorVm> InstrumentsSelector(int instrumentTypeId, DateTime effectiveBy, bool orderByKey, bool isFirstElementBlank)
    {
        await using var ctx = _ctxFactory.Create;
        var ret = ctx.Instruments.AsNoTracking()
            .Where(ins =>
                ins.InstrumentTypeId == instrumentTypeId
                && ins.Active
            )
            .Select(la => new KeyValuePair<string, int?>(
                la.Name, la.Id));

        return await ret.ToSelectorVmAsync(orderByKey, isFirstElementBlank);
    }

    public async Task<SelectorVm> UsersByRoleSelector(int roleId, int labId, bool orderByKey, bool isFirstElementBlank)
    {
        await using var ctx = _ctxFactory.Create;
        var usersQuery =
            from user in ctx.Users.AsNoTracking()
            join userRole in ctx.UserRoles.AsNoTracking() on user.Id equals userRole.UserId
            join userLab in ctx.UserLabs.AsNoTracking() on user.Id equals userLab.AspNetUserId
            join role in ctx.Roles.AsNoTracking() on userRole.RoleId equals role.Id
            where role.Id == roleId
                  && userLab.LabId == labId
            select new KeyValuePair<string, int?>(
                user.FirstName + " " + user.LastName, user.Id);
        var ret = await usersQuery.ToSelectorVmAsync(orderByKey, isFirstElementBlank);
        return ret;
    }

    public async Task<SelectorVm> UsersByRoleSelector(string roleName, int labId, bool orderByKey, bool isFirstElementBlank)
    {
        await using var ctx = _ctxFactory.Create;
        var usersQuery =
            from user in ctx.Users.AsNoTracking()
            join userRole in ctx.UserRoles.AsNoTracking() on user.Id equals userRole.UserId
            join userLab in ctx.UserLabs.AsNoTracking() on user.Id equals userLab.AspNetUserId
            join role in ctx.Roles.AsNoTracking() on userRole.RoleId equals role.Id
            where role.Name == roleName
                  && userLab.LabId == labId
            select new KeyValuePair<string, int?>(
                user.FirstName + " " + user.LastName, user.Id);
        var ret = await usersQuery.ToSelectorVmAsync(orderByKey, isFirstElementBlank);
        return ret;
    }

    public async Task<SelectorVm> UsersByRoleAndPermissionSelector(string roleName, string permission, int labId, bool orderByKey, bool isFirstElementBlank)
    {
        await using var ctx = _ctxFactory.Create;

        // Start with users who have access to the specified lab
        var usersWithLabAccess = ctx.Users.AsNoTracking()
            .Where(u => u.UserLabs.Any(ul => ul.LabId == labId))
            .AsQueryable();

        // Find users with the specified role (either global or lab-specific)
        var usersWithRole = usersWithLabAccess
            .Where(u =>
                // Global role (from ASP.NET Identity - join through UserRoles table)
                ctx.UserRoles.Any(ur =>
                    ur.UserId == u.Id &&
                    ctx.Roles.Any(r => r.Id == ur.RoleId && r.Name == roleName)) ||
                // Lab-specific role
                u.UserLabRoles.Any(ulr =>
                    ulr.LabId == labId &&
                    ulr.Role.Name == roleName &&
                    (ulr.ExpiresDate == null || ulr.ExpiresDate > DateTime.Now))
            );

        // If permission is specified, filter by permission as well
        if (!string.IsNullOrEmpty(permission))
        {
            usersWithRole = usersWithRole.Where(u =>
                // Permission through global role claims
                ctx.UserRoles.Any(ur =>
                    ur.UserId == u.Id &&
                    ctx.Roles.Any(r =>
                        r.Id == ur.RoleId &&
                        r.Name == roleName &&
                        ctx.RoleClaims.Any(rc =>
                            rc.RoleId == r.Id &&
                            rc.ClaimType == "Permission" &&
                            rc.ClaimValue == permission))) ||
                // Permission through lab-specific role claims
                u.UserLabRoles.Any(ulr =>
                    ulr.LabId == labId &&
                    ulr.Role.Name == roleName &&
                    ctx.RoleClaims.Any(rc =>
                        rc.RoleId == ulr.RoleId &&
                        rc.ClaimType == "Permission" &&
                        rc.ClaimValue == permission)) ||
                // Direct lab permission assignment
                u.UserLabPermissions.Any(ulp =>
                    ulp.LabId == labId &&
                    ulp.PermissionName == permission &&
                    (ulp.ExpiresDate == null || ulp.ExpiresDate > DateTime.Now))
            );
        }

        var usersQuery = usersWithRole
            .Select(user => new KeyValuePair<string, int?>(
                user.FirstName + " " + user.LastName + " (" + user.UserInitials + ")", user.Id));

        return await usersQuery.ToSelectorVmAsync(orderByKey, isFirstElementBlank);
    }


    public async Task<SelectorVm> SopEnumSelector(int sopId, string name, bool orderByKey, bool isFirstElementBlank)
    {
        await using var ctx = _ctxFactory.Create;
        return await ctx.SopEnumTypeSopEnumItems.AsNoTracking()
            .Where(en =>
                en.BatchSopId == sopId
                && en.Active
                && en.SopEnumType.Name == name)
            .Select(br => new KeyValuePair<string, int?>(
                br.SopEnumItem.Name, br.SopEnumItemId))
            .ToSelectorVmAsync(orderByKey, isFirstElementBlank);
    }

    public async Task<SelectorVm> SopEnumTypeSelector(int labId, bool orderByKey, bool isFirstElementBlank)
    {
        await using var ctx = _ctxFactory.Create;
        return await ctx.SopEnumTypes.AsNoTracking()
            .Where(en =>
                en.Active)
            .Select(br => new KeyValuePair<string, int?>(
                br.Name, br.Id))
            .ToSelectorVmAsync(orderByKey, isFirstElementBlank);
    }

    public async Task<SelectorVm> UsersSelector(int labId, bool orderByKey, bool isFirstElementBlank)
    {
        await using var ctx = _ctxFactory.Create;
        var usersQuery =
                        (from user in ctx.Users.AsNoTracking()
                         join userLab in ctx.UserLabs.AsNoTracking() on user.Id equals userLab.AspNetUserId
                         where userLab.LabId == labId
                         select new
                         {
                             FullName = user.FirstName + " " + user.LastName,
                             user.Id
                         })
                        .GroupBy(x => x.FullName)
                        .Select(g => new KeyValuePair<string, int?>(
                            g.Key,
                            g.Select(x => x.Id).FirstOrDefault()))
                        .AsQueryable();
        var ret = await usersQuery.ToSelectorVmAsync(orderByKey, isFirstElementBlank);
        return ret;
    }

    public async Task<SelectorVm> AllUsers(bool orderByKey, bool isFirstElementBlank)
    {
        await using var ctx = _ctxFactory.Create;
        var usersQuery =
            (from user in ctx.Users.AsNoTracking()
             where user.Active ?? false
                select new
                {
                    FullName = user.UserName+ ": " + user.FirstName + " " + user.LastName,
                    user.Id
                })
            .GroupBy(x => x.FullName)
            .Select(g => new KeyValuePair<string, int?>(
                g.Key,
                g.Select(x => x.Id).FirstOrDefault()))
            .AsQueryable();
        var ret = await usersQuery.ToSelectorVmAsync(orderByKey, isFirstElementBlank);
        return ret;
    }

    public async Task<SelectorVm> Roles(bool orderByKey, bool isFirstElementBlank)
    {
        await using var ctx = _ctxFactory.Create;
        return await ctx.Roles
            .Select(br => new KeyValuePair<string, int?>(
                br.Name, br.Id))
            .ToSelectorVmAsync(orderByKey, isFirstElementBlank);
    }

    public async Task<SelectorVm> UserRoles(int labId, bool orderByKey, bool isFirstElementBlank)
    {
        await using var ctx = _ctxFactory.Create;
        return await ctx.Roles
            .Select(br => new KeyValuePair<string, int?>(
                br.Name, br.Id))
            .ToSelectorVmAsync(orderByKey, isFirstElementBlank);
    }

    public async Task<SelectorVm> LabAssetVendors(int labId, bool orderByKey, bool isFirstElementBlank)
    {
        await using var ctx = _ctxFactory.Create;
        return await ctx.LabAssetVendors.AsNoTracking()
            .Where(ic =>
                ic.LabId == labId
                && ic.Active)
            .Select(br => new KeyValuePair<string, int?>(
                br.Name, br.Id))
            .ToSelectorVmAsync(orderByKey, isFirstElementBlank);
    }

    public async Task<SelectorVm> CCSampleTypes(bool orderByKey, bool isFirstElementBlank)
    {
        await using var ctx = _ctxFactory.Create;
        return await ctx.CCSampleTypes.AsNoTracking()
            
            .Select(cc => new KeyValuePair<string, int?>(
                cc.SampleCategory.Name + ": " + cc.Name, cc.CcId))
            .ToSelectorVmAsync(orderByKey, isFirstElementBlank);
    }

    public async Task<SelectorVm> UserLabs(int userId, bool orderByKey, bool isFirstElementBlank)
    {
        await using var ctx = _ctxFactory.Create;
        return await ctx.UserLabs
            .Where(ul => ul.User.Id == userId)
            .OrderByDescending(ul =>  ul.IsDefault)
            .ThenBy(ul => ul.Lab.Name)
            .Select(ul => new KeyValuePair<string, int?>(
                ul.Lab.Name + ": " + ul.Lab.State.Abbreviation, ul.LabId))
            .ToSelectorVmAsync(orderByKey, isFirstElementBlank);
    }

    public async Task<SelectorVm> Labs(bool orderByKey, bool isFirstElementBlank)
    {
        await using var ctx = _ctxFactory.Create;
        return await ctx.Labs
            .Select(ul => new KeyValuePair<string, int?>(
                ul.Name + ": " + ul.State.Abbreviation, ul.Id))
            .ToSelectorVmAsync(orderByKey, isFirstElementBlank);
    }
}