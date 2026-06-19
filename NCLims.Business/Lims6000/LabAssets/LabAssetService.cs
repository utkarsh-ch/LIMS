using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using NCLims.Data;
using NCLims.Data.Utilities;
using NCLims.Models;
using NCLims.Models.Lims6000;
using NCLims.Models.Lims6000.LabAssets;

namespace NCLims.Business.Lims6000.LabAssets;

public interface ILabAssetsService
{
    Task<List<LabAssetTypeVm>> GetLabAssetTypeVms(AssetType? assetType = null);
    Task UpsertAndSaveLabAssetTypes(List<LabAssetTypeVm> vms);
    Task<List<string>> LabAssetTypeCategories(AssetType? assetType = null);
    Task UpsertPurchasedReagentLabAssets(List<PurchasedReagentLabAssetVm> vms);
    Task<List<PreparedReagentLabAssetVm>> GetPreparedReagentLabAssets();
    Task UpsertPreparedReagentLabAssetVm(List<PreparedReagentLabAssetVm> vms);
    Task<List<DurableLabAssetVm>> GetDurableLabAssets();
    Task UpsertDurableLabAssets(List<DurableLabAssetVm> vms);
    Task<List<DurableLabAssetVm>> GetDurableLabAssetsByTypeId(int labAssetTypeId);
    Task<List<PurchasedReagentLabAssetVm>> GetPurchasedReagentLabAssetsByTypeId(int labAssetTypeId);
    Task UpsertPurchasedReagentLabAsset(PurchasedReagentLabAssetVm vm);
    Task UpsertDurableLabAsset(DurableLabAssetVm vm);
    Task DeleteDurableLabAsset(int id);
    Task DeletePurchasedReagentLabAsset(int id);
    Task<PurchasedReagentLabAssetVm> NewPurchasedReagentLabAsset(int labAssetTypeId);
    Task<List<PreparedReagentLabAssetVm>> GetPreparedReagentLabAssetsByTypeId(int labAssetTypeId);
    Task<DurableLabAssetVm> NewDurableLabAsset(int labAssetTypeId);
    Task<List<LabAssetSopFieldVm>> GetBatchObjects();
    Task UpdateBatchObjects(List<LabAssetSopFieldVm> vms);
    Task<List<InstrumentTypeVm>> GetInstrumentTypes();
    Task<List<InstrumentVm>> GetInstruments(int instrumentTypeId);
    Task<List<InstrumentPeripheralVm>> GetInstrumentPeripherals(int instrumentId);
    Task UpsertInstrumentPeripheral(InstrumentPeripheralVm vm);
    Task UpsertInstruments(List<InstrumentVm> vms);
    Task<InstrumentPeripheralVm> GetInstrumentPeripheralById(int InstrumentPeripheralId);
    Task DeleteInstrumentPeripheral(int Id);
    Task<bool> ValidatePeripheralUniqueness(InstrumentPeripheralVm peripheralVm);
    Task<List<ReferenceStandardCompoundVm>> GetAvailableCompounds();
    Task<List<ReferenceStandardCompoundVm>> GetLabAssetTypeCompoundVms(int labAssetTypeId);
    Task UpsertReferenceCompounds(List<ReferenceStandardCompoundVm> vms, int labAssetTypeId);
    Task<bool> ValidateReferenceCompoundRemoval(int analyteId);
    Task<PreparedReagentLabAsset> UpsertPreparedReagentLabAsset(PreparedReagentLabAssetVm vm);
    Task<bool> ValidateDuplicateNCTLIds(PreparedReagentLabAssetVm labAsset);
}

public class LabAssetsService(
    INCLimsContextFactory ctxFactory,
    SelectorService selectorService,
    IUserDetailService userService)
    : ILabAssetsService
{
    public async Task<List<LabAssetTypeVm>> GetLabAssetTypeVms(AssetType? assetType = null)
    {
        await using var ctx = ctxFactory.Create;
        var query = ctx.LabAssetTypes
            .Where(lat =>
                lat.LabId == userService.Lab.Id
                && (assetType == null || lat.AssetType == assetType));
        var vms = await LabAssetTypeVm
            .ProjectToLabAssetTypeVm(query)
            .ToListAsync();
        var selector = selectorService.AssetTypes(true);
        foreach (var vm in vms) vm.AssetTypeSelector = selector;
        return vms;
    }

    public async Task UpsertAndSaveLabAssetTypes(List<LabAssetTypeVm> vms)
    {
        await using var ctx = ctxFactory.Create;
        var models = await ctx.LabAssetTypes
            .Where(lat => lat.LabId == userService.Lab.Id)
            .ToListAsync();

        foreach (var vm in vms)
        {
            var model = vm.Id == 0
                ? new LabAssetType()
                : models.Single(lat => lat.Id == vm.Id);
            vm.UpdateLabAssetType(model);
        }
        await ctx.SaveChangesAsync();
    }

    public async Task<List<string>> LabAssetTypeCategories(AssetType? assetType = null)
    {
        await using var ctx = ctxFactory.Create;
        var cats = await ctx.LabAssetTypes
            .Where(lat =>
                lat.LabId == userService.Lab.Id
                && (assetType == null || lat.AssetType == assetType)
                && lat.Category != null)
            .Select(lat => lat.Category)
            .Distinct()
            .ToListAsync();
        return cats;
    }
    public async Task<List<PurchasedReagentLabAssetVm>> GetPurchasedReagentLabAssets()
    {
        await using var ctx = ctxFactory.Create;
        var query = ctx.PurchasedReagentLabAssets
            .Where(pa => pa.LabAssetType.LabId == userService.Lab.Id);
        var vms = await PurchasedReagentLabAssetVm.ProjectToPurchasedReagentLabAssetVms(query).ToListAsync();

        var concUoMSelectorVm = await selectorService.DBEnums(userService.Lab.Id, DBEnum.ConcUomPurchaseReagentEnum, true, false);
        var quantityUoMSelectorVm = await selectorService.DBEnums(userService.Lab.Id, DBEnum.QuantityUoMPurchasedReagent, true, false);
        var unitSizeUoMSelectorVm = await selectorService.DBEnums(userService.Lab.Id, DBEnum.UnitSizeUoMPurchasedReagent, true, false);
        var storageLocationsVm = await selectorService.DBEnums(userService.Lab.Id, DBEnum.LocationPurchasedReagent, true, false);
        var vendorSelectorVm = await selectorService.LabAssetVendors(userService.Lab.Id, true, false);
        var storageConditionsVm = await selectorService.DBEnums(userService.Lab.Id, DBEnum.StoreConditionsPurchasedReagent, true, false);
        var receivedBySelectorVm = await selectorService.UsersByRoleSelector("NBPurchaser", userService.Lab.Id, true, false);
        var reagentStatusSelectorVm = selectorService.ReagentDispositions(true);
        var statusSelectorVm = selectorService.ReagentDispositions(true);
        foreach (var vm in vms)
        {
            vm.ConcUoMSelector = concUoMSelectorVm;
            vm.QuantityUoMSelector = quantityUoMSelectorVm;
            vm.UnitSizeUoMSelector = unitSizeUoMSelectorVm;
            vm.StorageLocationsSelector = storageLocationsVm;
            vm.StorageConditionsSelector = storageConditionsVm;
            vm.LabAssetVendorSelector = vendorSelectorVm;
            vm.ReceivedBySelector = receivedBySelectorVm;
            vm.ReagentDispositionSelector = reagentStatusSelectorVm;
            vm.StatusSelector = statusSelectorVm;
        }

        return vms;
    }
    public async Task UpsertPurchasedReagentLabAssets(List<PurchasedReagentLabAssetVm> vms)
    {
        await using var ctx = ctxFactory.Create;
        var models = await ctx.PurchasedReagentLabAssets
             .Include(p => p.ReferenceStandardConcentrations)
            .Where(lat => lat.LabAssetType.LabId == userService.Lab.Id)
            .ToListAsync();
        foreach (var vm in vms)
        {
            var model = models
                .SingleOrDefault(m => m.Id == vm.Id) ?? new PurchasedReagentLabAsset();
            vm.UpdateLabAsset(model);

            if (model.Id == 0)
                ctx.PurchasedReagentLabAssets.Add(model);

            if (vm.ReferenceStandardConcentrations != null)
            {
                model.ReferenceStandardConcentrations = model.ReferenceStandardConcentrations?.ToList() ?? new List<ReferenceStandardConcentration>();

                //foreach (var concentrationVm in vm.ReferenceStandardConcentrations)
                //{
                //    var concentrationModel = model.ReferenceStandardConcentrations.SingleOrDefault(c => c.AnalyteId == concentrationVm.AnalyteId)
                //        ?? new ReferenceStandardConcentration();

                //    concentrationVm.UpdateModel(concentrationModel);

                //    if (concentrationModel.Id == 0)
                //    {
                //        model.ReferenceStandardConcentrations.Add(concentrationModel);
                //    }
                //}
            }
        }
        await ctx.SaveChangesAsync();
    }
    public async Task UpsertPurchasedReagentLabAsset(PurchasedReagentLabAssetVm vm)
    {
        await using var ctx = ctxFactory.Create;

        var model = await ctx.PurchasedReagentLabAssets
            .Where(lat => lat.LabAssetType.LabId == userService.Lab.Id && lat.Id == vm.Id)
            .SingleOrDefaultAsync() ?? new PurchasedReagentLabAsset();

        vm.UpdateLabAsset(model);

        if (model.Id == 0)
            ctx.PurchasedReagentLabAssets.Add(model);

        await ctx.SaveChangesAsync();
    }
    public async Task<List<PurchasedReagentLabAssetVm>> GetPurchasedReagentLabAssetsByTypeId(int labAssetTypeId)
    {
        await using var ctx = ctxFactory.Create;
        var query = ctx.PurchasedReagentLabAssets
            .Include(pa => pa.LabAssetVendor)
            .Include(pa => pa.ReferenceStandardConcentrations)
            .Where(pa =>
                pa.LabAssetTypeId == labAssetTypeId
                && pa.LabAssetType.LabId == userService.Lab.Id
                && !pa.Deleted);
        var vms = await PurchasedReagentLabAssetVm.ProjectToPurchasedReagentLabAssetVms(query).ToListAsync();

        var concUoMSelectorVm = await selectorService.DBEnums(userService.Lab.Id, DBEnum.ConcUomPurchaseReagentEnum, true, false);
        var quantityUoMSelectorVm = await selectorService.DBEnums(userService.Lab.Id, DBEnum.QuantityUoMPurchasedReagent, true, false);
        var unitSizeUoMSelectorVm = await selectorService.DBEnums(userService.Lab.Id, DBEnum.UnitSizeUoMPurchasedReagent, true, false);
        var storageLocationsVm = await selectorService.DBEnums(userService.Lab.Id, DBEnum.LocationPurchasedReagent, true, false);
        var vendorSelectorVm = await selectorService.LabAssetVendors(userService.Lab.Id, true, false);
        var storageConditionsVm = await selectorService.DBEnums(userService.Lab.Id, DBEnum.StoreConditionsPurchasedReagent, true, false);
        var receivedBySelectorVm = await selectorService.UsersByRoleSelector("NBPurchaser", userService.Lab.Id, true, false);
        var reagentStatusSelectorVm = selectorService.ReagentDispositions(true);
        var statusSelectorVm = selectorService.ReagentDispositions(true);

        foreach (var vm in vms)
        {
            vm.ConcUoMSelector = concUoMSelectorVm;
            vm.QuantityUoMSelector = quantityUoMSelectorVm;
            vm.UnitSizeUoMSelector = unitSizeUoMSelectorVm;
            vm.StorageLocationsSelector = storageLocationsVm;
            vm.StorageConditionsSelector = storageConditionsVm;
            vm.LabAssetVendorSelector = vendorSelectorVm;
            vm.ReceivedBySelector = receivedBySelectorVm;
            vm.ReagentDispositionSelector = reagentStatusSelectorVm;
            vm.StatusSelector = statusSelectorVm;
        }
        return vms;
    }
    public async Task DeletePurchasedReagentLabAsset(int id)
    {
        await using var ctx = ctxFactory.Create;
        var existingAssetType = await ctx.PurchasedReagentLabAssets.SingleAsync(p => p.Id == id);
        existingAssetType.Deleted = true;
        ctx.PurchasedReagentLabAssets.Update(existingAssetType);
        await ctx.SaveChangesAsync();
    }
    public async Task<List<PreparedReagentLabAssetVm>> GetPreparedReagentLabAssets()
    {
        await using var ctx = ctxFactory.Create;
        var query = ctx.PreparedReagentLabAssets
            .Where(pa => pa.LabAssetType.LabId == userService.Lab.Id);
        var vms = await PreparedReagentLabAssetVm.ProjectPreparedReagentLabAssetVms(query)
            .ToListAsync();
        return vms;
    }

    public async Task UpsertPreparedReagentLabAssetVm(List<PreparedReagentLabAssetVm> vms)
    {
        await using var ctx = ctxFactory.Create;
        var models = await ctx.PreparedReagentLabAssets
            .ToListAsync();

        foreach (var vm in vms)
        {
            var model = models
                .SingleOrDefault(m => m.Id == vm.Id) ?? new PreparedReagentLabAsset();

            vm.UpdateLabAsset(model);

            if (model.Id == 0)
                ctx.PreparedReagentLabAssets.Add(model);
        }
        await ctx.SaveChangesAsync();
    }

    public async Task<PurchasedReagentLabAssetVm> NewPurchasedReagentLabAsset(int labAssetTypeId)
    {
        var concUoMSelectorVm = await selectorService.DBEnums(userService.Lab.Id, DBEnum.ConcUomPurchaseReagentEnum, true, false);
        var quantityUoMSelectorVm = await selectorService.DBEnums(userService.Lab.Id, DBEnum.QuantityUoMPurchasedReagent, true, false);
        var unitSizeUoMSelectorVm = await selectorService.DBEnums(userService.Lab.Id, DBEnum.UnitSizeUoMPurchasedReagent, true, false);
        var storageLocationsVm = await selectorService.DBEnums(userService.Lab.Id, DBEnum.LocationPurchasedReagent, true, false);
        var vendorSelectorVm = await selectorService.LabAssetVendors(userService.Lab.Id, true, false);
        var storageConditionsVm = await selectorService.DBEnums(userService.Lab.Id, DBEnum.StoreConditionsPurchasedReagent, true, false);
        var receivedBySelectorVm = await selectorService.UsersByRoleSelector("NBPurchaser", userService.Lab.Id, true, false);
        var reagentStatusSelectorVm = selectorService.ReagentDispositions(true);
        var statusSelectorVm = selectorService.ReagentDispositions(true);

        var vm = new PurchasedReagentLabAssetVm();
        vm.ConcUoMSelector = concUoMSelectorVm;
        vm.QuantityUoMSelector = quantityUoMSelectorVm;
        vm.UnitSizeUoMSelector = unitSizeUoMSelectorVm;
        vm.StorageLocationsSelector = storageLocationsVm;
        vm.StorageConditionsSelector = storageConditionsVm;
        vm.LabAssetVendorSelector = vendorSelectorVm;
        vm.ReceivedBySelector = receivedBySelectorVm;
        vm.ReagentDispositionSelector = reagentStatusSelectorVm;
        vm.StatusSelector = statusSelectorVm;
        vm.LabAssetTypeId = labAssetTypeId;
        vm.ReferenceStandardConcentrations = new List<ReferenceStandardConcentrationVm>();

        return vm;
    }

    public async Task<List<DurableLabAssetVm>> GetDurableLabAssets()
    {
        await using var ctx = ctxFactory.Create;
        var query = ctx.DurableLabAssets
            .Where(pa => pa.LabAssetType.LabId == userService.Lab.Id);
        var vms = await DurableLabAssetVm.ProjectToDurableLabAssetVms(query).ToListAsync();

        var assetOwnerSelector = await selectorService.UsersByRoleSelector("NBAssetOwner", userService.Lab.Id, true, false);
        var calibrationCoordinatorSelector = await selectorService.UsersByRoleSelector("NBCalibrationCoordinator", userService.Lab.Id, true, false);

        foreach (var vm in vms)
        {
            vm.CalibrationCoordinatorSelector = calibrationCoordinatorSelector;
            vm.AssetOwnerSelector = assetOwnerSelector;
        }
        return vms;
    }

    public async Task<List<DurableLabAssetVm>> GetDurableLabAssetsByTypeId(int labAssetTypeId)
    {
        await using var ctx = ctxFactory.Create;
        var query = ctx.DurableLabAssets
            .Where(pa => pa.LabAssetTypeId == labAssetTypeId && pa.LabAssetType.LabId == userService.Lab.Id && !pa.Deleted);
        var vms = await DurableLabAssetVm.ProjectToDurableLabAssetVms(query).ToListAsync();
        var assetOwnerSelector = await selectorService.UsersByRoleSelector("NBAssetOwner", userService.Lab.Id, true, false);
        var calibrationCoordinatorSelector = await selectorService.UsersByRoleSelector("NBCalibrationCoordinator", userService.Lab.Id, true, false);

        foreach (var vm in vms)
        {
            vm.CalibrationCoordinatorSelector = calibrationCoordinatorSelector;
            vm.AssetOwnerSelector = assetOwnerSelector;
        }

        return vms;
    }

    public async Task UpsertDurableLabAssets(List<DurableLabAssetVm> vms)
    {
        await using var ctx = ctxFactory.Create;
        var models = await ctx.DurableLabAssets
            .Where(lat => lat.LabAssetType.LabId == userService.Lab.Id)
            .ToListAsync();

        foreach (var vm in vms)
        {
            var model = models
                .SingleOrDefault(m => m.Id == vm.Id) ?? new DurableLabAsset();
            vm.UpdateLabAsset(model);

            if (model.Id == 0)
                ctx.DurableLabAssets.Add(model);
        }

        await ctx.SaveChangesAsync();
    }

    public async Task UpsertDurableLabAsset(DurableLabAssetVm vm)
    {
        await using var ctx = ctxFactory.Create;
        var model = await ctx.DurableLabAssets
            .Where(lat => lat.LabAssetType.LabId == userService.Lab.Id && lat.Id == vm.Id)
            .SingleOrDefaultAsync() ?? new DurableLabAsset();

        vm.UpdateLabAsset(model);

        if (model.Id == 0)
            ctx.DurableLabAssets.Add(model);

        await ctx.SaveChangesAsync();
    }

    public async Task DeleteDurableLabAsset(int id)
    {
        await using var ctx = ctxFactory.Create;
        var existingAssetType = await ctx.DurableLabAssets.SingleAsync(p => p.Id == id);
        existingAssetType.Deleted = true;
        ctx.DurableLabAssets.Update(existingAssetType);
        await ctx.SaveChangesAsync();
    }

    public async Task<List<PreparedReagentLabAssetVm>> GetPreparedReagentLabAssetsByTypeId(int labAssetTypeId)
    {
        await using var ctx = ctxFactory.Create;
        var query = ctx.PreparedReagentLabAssets
            .Where(pa =>
                pa.LabAssetTypeId == labAssetTypeId
                && pa.LabAssetType.LabId == userService.Lab.Id
                && !pa.Deleted);
        var vms = await PreparedReagentLabAssetVm.ProjectPreparedReagentLabAssetVms(query).ToListAsync();


        return vms;
    }

    public async Task<DurableLabAssetVm> NewDurableLabAsset(int labAssetTypeId)
    {
        var calibrationCoordinatorSelectorVm = await selectorService.UsersByRoleSelector("NBCalibrationCoordinator", userService.Lab.Id, true, false);
        var assetOwnerSelectorVm = await selectorService.UsersByRoleSelector("NBAssetOwner", userService.Lab.Id, true, false);

        var vm = new DurableLabAssetVm();

        vm.CalibrationCoordinatorSelector = calibrationCoordinatorSelectorVm;
        vm.AssetOwnerSelector = assetOwnerSelectorVm;
        vm.LabAssetTypeId = labAssetTypeId;

        return vm;
    }

    public async Task<List<LabAssetSopFieldVm>> GetBatchObjects()
    {
        await using var ctx = ctxFactory.Create;

        var ctx1 = ctx.LabAssetSopFields.AsNoTracking();
        var ctx2 = ctx.PrepBatchSops.AsNoTracking();
        var ctx3 = ctx.AnalyticalBatchSops.AsNoTracking();

        var vms = await LabAssetSopFieldVm.ProjectToLabAssetSopFieldVms(ctx1, ctx2, ctx3).ToListAsync();


        return vms;
    }

    public async Task UpdateBatchObjects(List<LabAssetSopFieldVm> vms)
    {
        await using var ctx = ctxFactory.Create;
        var models = await ctx.LabAssetSopFields.DefaultIfEmpty()
            .Where(sopf => sopf.BatchSop.Lab.Slug == "NCTL").ToListAsync();


        foreach (var vm in vms)
        {
            var model = models
                .SingleOrDefault(m => m.Id == vm.Id) ?? new LabAssetSopField();
            vm.UpdateLabAssetType(model);

            if (model.Id == 0)
                ctx.LabAssetSopFields.Add(model);
        }

        await ctx.SaveChangesAsync();
    }

    public async Task<List<InstrumentTypeVm>> GetInstrumentTypes()
    {
        await using var ctx = ctxFactory.Create;
        var query = ctx.InstrumentTypes
            .Where(inst =>
                inst.LabId == userService.Lab.Id && inst.Active && !inst.Deleted);
        var vms = await InstrumentTypeVm
            .ProjectToInstrumentTypeVm(query)
            .ToListAsync();

        return vms;
    }
    public async Task<List<InstrumentVm>> GetInstruments(int instrumentTypeId)
    {
        await using var ctx = ctxFactory.Create;
        var query = ctx.Instruments
            .Where(ins => ins.InstrumentTypeId == instrumentTypeId &&
            ins.Active && !ins.Deleted);
        var vms = await InstrumentVm.ProjectToInstrumentVm(query)
            .ToListAsync();
        return vms;
    }

    public async Task<List<InstrumentPeripheralVm>> GetInstrumentPeripherals(int instrumentId)
    {
        await using var ctx = ctxFactory.Create;
        var query = ctx.InstrumentPeripherals
            .Where(ins => ins.InstrumentId == instrumentId &&
            ins.Active && !ins.Deleted);
        var vms = await InstrumentPeripheralVm.ProjectToInstrumentPeripherlVm(query)
            .ToListAsync();
        return vms;
    }
    public async Task UpsertInstruments(List<InstrumentVm> vms)
    {
        await using var ctx = ctxFactory.Create;


        var models = await ctx.Instruments
           .ToListAsync();

        foreach (var vm in vms)
        {
            var model = models
                .SingleOrDefault(m => m.Id == vm.Id) ?? new Instrument();
            vm.UpdateInstrument(model);

            if (model.Id == 0)
                ctx.Instruments.Add(model);
        }

        await ctx.SaveChangesAsync();

    }

    public async Task UpsertInstrumentPeripheral(InstrumentPeripheralVm vm)
    {
        await using var ctx = ctxFactory.Create;

        var model = await ctx.InstrumentPeripherals
            .Where(per => per.Id == vm.Id)
            .SingleOrDefaultAsync() ?? new InstrumentPeripheral();

        vm.UpdateInstrumentPeripheral(model);

        if (model.Id == 0)
            ctx.InstrumentPeripherals.Add(model);

        await ctx.SaveChangesAsync();
    }

    public async Task<InstrumentPeripheralVm> GetInstrumentPeripheralById(int InstrumentPeripheralId)
    {
        await using var ctx = ctxFactory.Create;
        var query = ctx.InstrumentPeripherals
            .Where(per =>
                per.Id == InstrumentPeripheralId
                && !per.Deleted);
        var vm = InstrumentPeripheralVm.ProjectToInstrumentPeripherlVm(query).FirstOrDefault();
        return vm;
    }

    public async Task DeleteInstrumentPeripheral(int Id)
    {
        await using var ctx = ctxFactory.Create;
        var existingInstrumentPeripheral = await ctx.InstrumentPeripherals.SingleAsync(p => p.Id == Id);
        existingInstrumentPeripheral.Deleted = true;
        ctx.InstrumentPeripherals.Update(existingInstrumentPeripheral);
        await ctx.SaveChangesAsync();
    }

    public async Task<bool> ValidatePeripheralUniqueness(InstrumentPeripheralVm peripheralVm)
    {
        await using var ctx = ctxFactory.Create;
        var existing = ctx.InstrumentPeripherals
            .Where(p => p.PeripheralType == peripheralVm.PeripheralType && p.DurableLabAssetId == peripheralVm.DurableLabAssetId).FirstOrDefault();

        return existing == null;
    }

    public async Task<List<ReferenceStandardCompoundVm>> GetAvailableCompounds()
    {
        await using var ctx = ctxFactory.Create;

        var query = ctx.Analytes
           .Where(pa => pa.Active && !pa.Deleted);

        var vms = await ReferenceStandardCompoundVm.ProjectAnalyteToReferenceStandardCompoundVms(query).ToListAsync();
        return vms;
    }

    public async Task<List<ReferenceStandardCompoundVm>> GetLabAssetTypeCompoundVms(int labAssetTypeId)
    {
        await using var ctx = ctxFactory.Create;

        var query = ctx.ReferenceStandardCompounds
           .Where(pa => pa.LabAssetTypeId == labAssetTypeId && pa.Active && !pa.Deleted);

        var vms = await ReferenceStandardCompoundVm.ProjectToReferenceStandardCompoundVms(query).ToListAsync();
        return vms;
    }

    public async Task UpsertReferenceCompounds(List<ReferenceStandardCompoundVm> vms, int labAssetTypeId)
    {
        await using var ctx = ctxFactory.Create;


        var models = await ctx.ReferenceStandardCompounds.Where(x => x.LabAssetTypeId == labAssetTypeId)
           .ToListAsync();
        var existingIds = models.Select(m => m.Id).ToHashSet();

        var incomingIds = vms.Select(vm => vm.Id).ToHashSet();

        foreach (var vm in vms)
        {
            var model = models
                .SingleOrDefault(m => m.Id == vm.Id) ?? new ReferenceStandardCompound();
            vm.LabAssetTypeId = labAssetTypeId;
            vm.UpdateReferenceStandardCompound(model);

            if (model.Id == 0)
                ctx.ReferenceStandardCompounds.Add(model);
        }

        var idsToRemove = existingIds.Except(incomingIds);

        foreach (var idToRemove in idsToRemove)
        {
            var modelToRemove = models.Single(m => m.Id == idToRemove);
            ctx.ReferenceStandardCompounds.Remove(modelToRemove);
        }

        await ctx.SaveChangesAsync();
    }


    public async Task<bool> ValidateReferenceCompoundRemoval(int analyteId)
    {
        //await using var ctx = ctxFactory.Create;
        //var existing = ctx.ReferenceStandardConcentrations
        //    .Where(p => p.AnalyteId == analyteId).FirstOrDefault();

        return false;
    }

    public async Task<PreparedReagentLabAsset> UpsertPreparedReagentLabAsset(PreparedReagentLabAssetVm vm)
    {
        await using var ctx = ctxFactory.Create;
        var models = await ctx.PreparedReagentLabAssets
            .ToListAsync();
        
        var model = models
            .SingleOrDefault(m => m.Id == vm.Id) ?? new PreparedReagentLabAsset();

        vm.UpdateLabAsset(model);

        if (model.Id == 0)
            ctx.PreparedReagentLabAssets.Add(model);
        
        await ctx.SaveChangesAsync();
        return model;
    }

    public async Task<bool> ValidateDuplicateNCTLIds(PreparedReagentLabAssetVm labAsset)
    {
        if (labAsset == null || string.IsNullOrEmpty(labAsset.NCTLId))
            return false;

        await using var ctx = ctxFactory.Create;

        bool exists = await ctx.PreparedReagentLabAssets
            .AnyAsync(asset => asset.NCTLId == labAsset.NCTLId && asset.Id != labAsset.Id);

        return exists;
    }

}