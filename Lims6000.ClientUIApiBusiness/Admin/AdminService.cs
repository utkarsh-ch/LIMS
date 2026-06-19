using FluentValidation;
using Lims6000.ClientUIApiBusiness.Admin.Responses;
using Lims6000.ClientUIApiBusiness.Admin.Responses.AnalyticalBatchSops;
using Lims6000.ClientUIApiBusiness.Admin.Responses.Auth;
using Lims6000.ClientUIApiBusiness.Admin.Responses.Basic_Tables;
using Lims6000.ClientUIApiBusiness.Admin.Responses.BatchSops;
using Lims6000.ClientUIApiBusiness.Admin.Responses.Clients;
using Lims6000.ClientUIApiBusiness.Admin.Responses.Lab_Assets;
using Lims6000.ClientUIApiBusiness.Admin.Responses.PrepBatchSops;
using Lims6000.ClientUIApiBusiness.Admin.Responses.ReagentPrepLogBatchSops;
using Lims6000.ClientUIApiBusiness.Admin.Responses.Navigation;
using Microsoft.EntityFrameworkCore;
using NCLims.Business.Lims6000;
using NCLims.Data;
using NCLims.Models;
using NCLims.Models.Lims6000;
using NCLims.Models.Lims6000.Analytical;
using NCLims.Models.Lims6000.LabAssets;
using NCLims.Business.FileStorage;
using System.IO;
using NCLims.Business;
using Lims6000.ClientUIApiBusiness.Admin.Requests;

namespace Lims6000.ClientUIApiBusiness.Admin;

public interface IAdminService
{
    Task<AdminSelectors> FetchSelectors(int labId);
    Task<List<PrepBatchSopSelectionRs>> FetchPrepBatchSopSelectionResponse(int labId);
    Task<List<AnalyticalBatchSopSelectionRs>> FetchAnalyticalBatchSopSelectionResponse(int labId);
    Task<PrepBatchSopRs> FetchPrepBatchSopRs(int prepBatchSopId);
    Task<AnalyticalBatchSopRs> FetchAnalyticalBatchSopRs(int anBatchSopId);
    Task<List<CompoundRs>> FetchCompoundRs();
    Task<List<CompoundRs>> UpsertCompoundRss(List<CompoundRs> responses); 
    Task<List<InstrumentTypeRs>> FetchInstrumentTypeRss(int labId);
    Task<List<InstrumentTypeRs>> UpsertInstrumentTypeRss(List<InstrumentTypeRs> responses, int labId);
    Task<List<DBEnumRs>> FetchDBEnumRss(int labId);
    Task<List<DBEnumRs>> UpsertDBEnumRss(List<DBEnumRs> responses, int labId);
    Task<List<CcSampleCategoryRs>> UpsertCcSampleCategoryRss(List<CcSampleCategoryRs> responses);
    Task<List<CcSampleCategoryRs>> FetchCCSampleCategoryRss();
    Task<List<FileParserRs>> FetchFileParserRss();
    Task<List<FileParserRs>> UpsertFileParserRss(List<FileParserRs> responses);
    Task<List<ItemTypeRs>> FetchItemTypeRss(int stateId);
    Task<List<ItemTypeRs>> UpsertItemTypeRss(List<ItemTypeRs> responses, int stateId);
    Task<List<NavMenuItemRs>> FetchNavMenuItemRss(int labId);
    Task<List<NavMenuItemRs>> UpsertNavMenuItemRss(List<NavMenuItemRs> responses, int labId);
    Task<List<NeededByRs>> FetchNeededByRss(int labId);
    Task<List<NeededByRs>> UpsertNeededByRss(List<NeededByRs> responses, int labId);
    Task<List<PotencyCategoryRs>> FetchPotencyCategoryRss(int stateId);
    Task<List<PotencyCategoryRs>> UpsertPotencyCategoryRss(List<PotencyCategoryRs> responses);
    Task<List<TestCategoryRs>> FetchTestCategoryRss(int stateId);
    Task<List<TestCategoryRs>> UpsertTestCategoryRss(List<TestCategoryRs> responses, int stateId);
    Task<List<ClientLicenseTypeRs>> FetchClientLicenseTypeRss(int stateId);
    Task<List<ClientLicenseTypeRs>> UpsertClientLicenseTypeRss(List<ClientLicenseTypeRs> responses, int stateId);
    Task<List<ClientLicenseCategoryRs>> FetchClientLicenseCategoryRss();
    Task<List<ClientLicenseCategoryRs>> UpsertClientLicenseCategoryRss(List<ClientLicenseCategoryRs> responses);
    Task<List<ClientRs>> FetchClientRss(int labId);
    Task<List<ClientRs>> UpsertClientRss(List<ClientRs> responses, int labId);
    Task<List<UserLabRs>> FetchUserLabRss(int userId);
    Task<List<ControlSampleSpecificationRs>> FetchControlSampleSpecificationRss(int labId);
    Task<List<ControlSampleSpecificationRs>> UpsertControlSampleSpecificationRss(List<ControlSampleSpecificationRs> responses, int labId);
    Task<List<LabAssetVendorRs>> FetchLabAssetVendorRss(int labId);
    Task<List<LabAssetVendorRs>> UpsertLabAssetVendorRss(List<LabAssetVendorRs> responses, int labId);
    Task<List<LabAssetTypeRs>> FetchLabAssetTypeRss(int labId);
    Task<List<LabAssetTypeRs>> UpsertLabAssetTypeRss(List<LabAssetTypeRs> responses, int labId);
    Task<List<PurchasedReagentLabAssetRs>> FetchPurchasedReagentLabAssetRss(int labId);
    Task<List<PurchasedReagentLabAssetRs>> UpsertPurchasedReagentLabAssetRss(List<PurchasedReagentLabAssetRs> responses, int labId);

    // Navigation SOP methods for React navigation controller
    Task<List<NavBatchSopDto>> GetPrepSops(string sopGroup, string appUrl, int labId);
    Task<List<NavBatchSopDto>> GetAnalyticalSops(string sopGroup, string appUrl, int labId);
    Task<List<NavMenuItemVm>> FetchMainNavMenuProcessed(int labId);
    Task<List<AnalyticalBatchSopRs>> FetchAnalyticalBatchSopRss(int labId);
    Task<List<AnalyticalBatchSopRs>> UpsertAnalyticalBatchSopRss(List<AnalyticalBatchSopRs> responses, int labId);
    Task<List<PreparedReagentLabAssetRs>> FetchPreparedReagentLabAssetRss(int labId);
    Task<List<PreparedReagentLabAssetRs>> UpsertPreparedReagentLabAssetRss(List<PreparedReagentLabAssetRs> responses, int labId);
    Task<List<LabDocumentRs>> FetchLabDocuments(string entityType, int entityId, int labId);
    Task<LabDocumentRs> CreateDocumentFolder(CreateFolderRequest request, int labId);
    Task<LabDocumentRs> UploadDocument(Responses.Lab_Assets.DocumentUploadRequest request, int labId);
    Task<FileDownloadResponse> DownloadDocument(int fileStorageId, int labId);
    Task DeleteDocument(int labDocumentId, int labId);
    Task<LabDocumentVersionRs> UpdateDocumentEffectiveDate(UpdateEffectiveDateRequest request, int labId);
    Task<List<DurableLabAssetRs>> FetchDurableLabAssetRss(int labId);
    Task<List<DurableLabAssetRs>> UpsertDurableLabAssetRss(List<DurableLabAssetRs> responses, int labId);
    Task<List<ReagentPrepLogBatchSopRs>> FetchReagentPrepLogBatchSopRss(int labId);
    Task<List<ReagentPrepLogBatchSopRs>> UpsertReagentPrepLogBatchSopRss(List<ReagentPrepLogBatchSopRs> responses, int labId);
    Task<List<InstrumentCalibrationRs>> FetchInstrumentCalibrationRss(int instrumentId);
    Task<InstrumentCalibrationRs> AddInstrumentCalibration(AddInstrumentCalibrationRequest request, int currentUserId);
    Task<List<InstrumentConfigurationFileRs>> FetchInstrumentConfigurationFiles(int instrumentId, int labId);
    Task<InstrumentConfigurationFileRs> UploadInstrumentConfigurationFile(UploadInstrumentFileRequest request, int currentUserId, int labId);
    Task<FileDownloadResponse> DownloadInstrumentConfigurationFile(int fileStorageId, int labId);
}

public class AdminService : IAdminService
{
    private readonly INCLimsContextFactory _ctxFactory;
    private readonly SelectorService _selectorService;
    private readonly INavMenuService _navMenuService;
    private readonly IFileStorageService _fileStorageService;

    public AdminService(
        INCLimsContextFactory ctxFactory,
        SelectorService selectorService,
        IFileStorageService fileStorageService)
    {
        _ctxFactory = ctxFactory;
        _selectorService = selectorService;
        _fileStorageService = fileStorageService;
    }

    public async Task<AdminSelectors> FetchSelectors(int labId)
    {
        await using var ctx = _ctxFactory.Create;

        // Get lab to retrieve state ID - needed for state-specific selectors
        var lab = await ctx.Labs.Where(l => l.Id == labId).SingleOrDefaultAsync();
        if (lab == null)
        {
            throw new InvalidOperationException($"Lab with ID {labId} not found");
        }
        var stateId = lab.StateId;

        var manifestSampleTypes = await _selectorService.ManifestSampleTypeNames(labId, true, false);
        var labAssetTypes = await _selectorService.LabAssetTypeSelector(labId, true, false);
        var sopEnumTypes = await _selectorService.SopEnumTypeSelector(labId, true, false);
        var instrumentTypes = await _selectorService.InstrumentTypes(labId, true, false);
        var userRoles = await _selectorService.UserRoles(labId, true, false);

        // Try NBPurchaser role first, fallback to all lab users if empty
        var nbPurchasers = await _selectorService.UsersByRoleSelector("NBPurchaser", labId, true, false);
        if (!nbPurchasers.Selectors.Any())
        {
            nbPurchasers = await _selectorService.UsersSelector(labId, true, false);
        }

        // Add role-based user selectors for durable assets
        var calibrationCoordinators = await _selectorService.UsersByRoleSelector("NBCalibrationCoordinator", labId, true, false);
        var assetOwners = await _selectorService.UsersByRoleSelector("NBAssetOwner", labId, true, false);
        var roles = await _selectorService.Roles(true, false);
        var decimalFormatTypes = _selectorService.DecimalFormatTypes(true);
        var sopBatchPositionTypes = _selectorService.SopBatchPositionTypes(true);
        var controlSampleTypes = _selectorService.ControlSampleTypes(true);
        var controlSampleCategories = _selectorService.ControlSampleCategories(true);
        var controlSampleAnalyses = _selectorService.ControlSampleAnalyses(true);
        var controlSampleQCSources = _selectorService.ControlSampleQCSources(true);
        var controlSamplePasCriteria = _selectorService.ControlSamplePassCriteria(true);
        var qcConditions = _selectorService.QCConditions(true);
        var compounds = await _selectorService.Compounds(true, false);

        var testCategoryTypes = await _selectorService.TestCategories(stateId, true, false);
        var instrumentFileParserTypes = _selectorService.InstrumentFileParserTypes(true);
        var durableLabAssets = await _selectorService.DurableLabAssetSelector(labId, true, false);
        var prepBatchSops = await _selectorService.PrepBatchSops(labId, true, false);
        var analyticalBatchSops = await _selectorService.AnalyticalBatchSops(labId, true, false);
        var peripheralTypes = await _selectorService.DBEnums(labId, "NBInstrumentPeripheralTypeSlug", true, false);
        var dbEnumTypes = await _selectorService.DBEnumTypes(labId, true, false);
        var ccSampleTypes = await _selectorService.CCSampleTypes(true, false);

        var dataFileLevels = _selectorService.EnumSelector<DataFileLevel>(true);
        var dataFileTypes = _selectorService.EnumSelector<DataFileType>(true);
        var fieldDelimeterTypes = _selectorService.EnumSelector<FieldDelimiterType>(true);
        var navMenuKeys = _selectorService.EnumSelector<NavMenuKey>(true);
        var dayOfWeeks = _selectorService.EnumSelector<DayOfWeek>(true);
        var dataFileSampleMultiplicities = _selectorService.EnumSelector<DataFileSampleMultiplicity>(true);
        var clientLicenseCategories = await _selectorService.ClientLicenseCategories(true, false);
        var clientLicenseTypes = await _selectorService.ClientLicenseTypes(stateId, true, false);
        var userLabs = await _selectorService.UsersSelector(labId, true, false);
        var clients = await _selectorService.Clients(labId, true, false);
        var labAssetVendorStatus = _selectorService.EnumSelector<LabAssetVendorStatus>(true);
        var assetTypes = _selectorService.EnumSelector<AssetType>(true);
        var reagentDispositions = _selectorService.EnumSelector<ReagentDisposition>(true);
        var labAssetVendors = await _selectorService.LabAssetVendors(labId, true, false);
        var concUoMs = await _selectorService.DBEnums(labId, "ConcUomPurchaseReagentEnum", true, false);
        var quantityUoMs = await _selectorService.DBEnums(labId, "QuantityUoMPurchasedReagent", true, false);
        var unitSizeUoMs = await _selectorService.DBEnums(labId, "UnitSizeUoMPurchasedReagent", true, false);
        var storageLocations = await _selectorService.DBEnums(labId, "LocationPurchasedReagent", true, false);
        var storageConditions = await _selectorService.DBEnums(labId, "StoreConditionsPurchasedReagent", true, false);
        var documentTypes = await _selectorService.DBEnums(labId, "LabDocumentTypeSlug", true, false);

        var labs = await _selectorService.Labs(true, false);
        var controlSampleSpecifications = await _selectorService.ControlSampleSpecifications(labId, true, false);
        var allUsers = await _selectorService.AllUsers(true, false);

        // Fetch client roles from database (if table exists - new CustomerPortal feature)
        List<NCLims.Models.DTOs.DropDownItem> clientRoles;
        try
        {
            clientRoles = await ctx.ClientRoles
                .Where(r => r.Active)
                .Select(r => new NCLims.Models.DTOs.DropDownItem
                {
                    Id = r.Id,
                    Label = r.Name
                })
                .ToListAsync();
        }
        catch (Microsoft.Data.SqlClient.SqlException)
        {
            // ClientRole table doesn't exist yet - initialize to empty list
            clientRoles = new List<NCLims.Models.DTOs.DropDownItem>();
        }



        var ret = new AdminSelectors
        {
            ManifestSampleTypeItems = manifestSampleTypes.DropDownItems(),
            LabAssetTypes = labAssetTypes.DropDownItems(),
            SopEnumTypes = sopEnumTypes.DropDownItems(),
            InstrumentTypes = instrumentTypes.DropDownItems(),
            Roles = roles.DropDownItems(),
            DecimalFormatTypes = decimalFormatTypes.DropDownItems(),
            SopBatchPositionTypes = sopBatchPositionTypes.DropDownItems(),
            ControlSampleTypes = controlSampleTypes.DropDownItems(),
            ControlSampleAnalyses = controlSampleAnalyses.DropDownItems(),
            ControlSampleQCSources = controlSampleQCSources.DropDownItems(),
            ControlSampleCategories = controlSampleCategories.DropDownItems(),
            ControlSamplePassCriteria = controlSamplePasCriteria.DropDownItems(),
            QCConditions = qcConditions.DropDownItems(),
            Compounds = compounds.DropDownItems(),
            // Panel-related selectors deprecated - initialized to empty lists
            PanelGroupItems = new List<NCLims.Models.DTOs.DropDownItem>(),
            PanelGroups = new List<NCLims.Models.DTOs.DropDownItem>(),
            PanelTypes = new List<NCLims.Models.DTOs.DropDownItem>(), 
            TestCategoryTypes = testCategoryTypes.DropDownItems(),
            InstrumentFileParserTypes = instrumentFileParserTypes.DropDownItems(),
            DurableLabAssets = durableLabAssets.DropDownItems(),
            AggregateRollupMethodTypes = _selectorService.EnumTypes<AggregateRollupMethodType>(true).DropDownItems(),
            AnalysisMethodTypes = _selectorService.EnumTypes<ManifestSampleAnalysisMethodType>(true).DropDownItems(),
            ReportPercentTypes = _selectorService.EnumTypes<ReportPercentType>(true).DropDownItems(),
            ComparisonTypes = _selectorService.EnumTypes<NcComparisonType>(true).DropDownItems(),
            PrepBatchSops = prepBatchSops.DropDownItems(),
            AnalyticalBatchSops = analyticalBatchSops.DropDownItems(),
            PeripheralTypes = peripheralTypes.DropDownItems(),
            DBEnumTypes = dbEnumTypes.DropDownItems(),
            CCSampleTypes = ccSampleTypes.DropDownItems(),

            DataFileLevels = dataFileLevels.DropDownItems(),
            DataFileSampleMultiplicities = dataFileSampleMultiplicities.DropDownItems(),
            DataFileTypes = dataFileTypes.DropDownItems(),
            FieldDelimeterTypes = fieldDelimeterTypes.DropDownItems(),
            NavMenuKeys = navMenuKeys.DropDownItems(),
            DayOfWeeks = dayOfWeeks.DropDownItems(),
            ClientLicenseCategories = clientLicenseCategories.DropDownItems(),
            ClientLicenseTypes = clientLicenseTypes.DropDownItems(),
            UserLabs = userLabs.DropDownItems(),
            NbPurchasers = nbPurchasers.DropDownItems(),
            CalibrationCoordinators = calibrationCoordinators.DropDownItems(),
            AssetOwners = assetOwners.DropDownItems(),
            Clients = clients.DropDownItems(),
            LabAssetVendorStatus = labAssetVendorStatus.DropDownItems(),
            AssetTypes = assetTypes.DropDownItems(),
            Labs = labs.DropDownItems(),
            ControlSampleSpecifications = controlSampleSpecifications.DropDownItems(),
            ReagentDispositions = reagentDispositions.DropDownItems(),
            AllUsers = allUsers.DropDownItems(),
            LabAssetVendors = labAssetVendors.DropDownItems(),
            ConcUoMs = concUoMs.DropDownItems(),
            QuantityUoMs = quantityUoMs.DropDownItems(),
            UnitSizeUoMs = unitSizeUoMs.DropDownItems(),
            StorageLocations = storageLocations.DropDownItems(),
            StorageConditions = storageConditions.DropDownItems(),
            DocumentTypes = documentTypes.DropDownItems(),
            ClientRoles = clientRoles
        };

        return ret;
    }

    public async Task<List<PrepBatchSopSelectionRs>> FetchPrepBatchSopSelectionResponse(int labId)
    {
        await using var ctx = _ctxFactory.Create;
        var query = ctx.PrepBatchSops
            .Where(pbsop => pbsop.LabId == labId);
        var ret = await PrepBatchSopSelectionRs.FetchPrepBatchSopSelectionRs(query);
        return ret;
    }

    public async Task<List<AnalyticalBatchSopSelectionRs>> FetchAnalyticalBatchSopSelectionResponse(int labId)
    {
        await using var ctx = _ctxFactory.Create;
        var query = ctx.AnalyticalBatchSops
            .Where(absop => absop.LabId == labId);
        var ret = await AnalyticalBatchSopSelectionRs.FetchPrepBatchSopSelectionRs(query);
        return ret;
    }


    public async Task<PrepBatchSopRs> FetchPrepBatchSopRs(int prepBatchSopId)
    {
        await using var ctx = _ctxFactory.Create;
        var query = ctx.PrepBatchSops
            .Where(pbsop => pbsop.Id == prepBatchSopId);

        var pbsops = await PrepBatchSopRs.PrepBatchSopRss(query);

        var pbsop = pbsops.FirstOrDefault();

        var sopFields = await ctx.SopFields.AsNoTracking()
            .Where(f => f.BatchSopId == prepBatchSopId)
            .ToListAsync();

        pbsop.SopFields = sopFields.Select(SopFieldRs.Create).ToList();

        return pbsop;
    }

    public async Task<AnalyticalBatchSopRs> FetchAnalyticalBatchSopRs(int anBatchSopId)
    {
        await using var ctx = _ctxFactory.Create;
        var query = ctx.AnalyticalBatchSops.AsNoTracking()
            .Where(pbsop => pbsop.Id == anBatchSopId);

        var analyteSelectors = await _selectorService.AnalyteCas(true, false);

        var ansops = await AnalyticalBatchSopRs.FetchAnalyticalBatchSopRss(query, analyteSelectors);

        var ansop = ansops.FirstOrDefault();

        var sopFields = await ctx.SopFields.AsNoTracking()
            .Where(f => f.BatchSopId == anBatchSopId)
            .ToListAsync();

        ansop.SopFields = sopFields.Select(SopFieldRs.Create).ToList();

        return ansop;
    }

    public async Task<List<CompoundRs>> FetchCompoundRs()
    {
        await using var ctx = _ctxFactory.Create;
        var query = ctx.Analytes;
        var ret = await CompoundRs.FetchAnalyteRs(query);
        return ret;
    }

    public async Task<List<CompoundRs>> UpsertCompoundRss(List<CompoundRs> responses)
    {
        if (responses == null) throw new ArgumentNullException(nameof(responses));
        await using var ctx = _ctxFactory.Create;

        var models = await ctx.Analytes.ToListAsync();
        foreach (var response in responses)
            await CompoundRs.UpsertFromResponses(responses, models, ctx);

        await ctx.SaveChangesAsync();

        var query = ctx.Analytes;
        var updatedResponses = await CompoundRs.FetchAnalyteRs(query);
        return updatedResponses;
    }

    
    public async Task<List<InstrumentTypeRs>> FetchInstrumentTypeRss(int labId)
    {
        await using var ctx = _ctxFactory.Create;
        var query = ctx.InstrumentTypes
            .Where(p => p.LabId == labId);
        var ret = await InstrumentTypeRs.FetchInstrumentTypes(query);
        return ret;
    }

    public async Task<List<InstrumentTypeRs>> UpsertInstrumentTypeRss(List<InstrumentTypeRs> responses, int labId)
    {
        await using var ctx = _ctxFactory.Create;
        var models = await ctx.InstrumentTypes
            .Include(it => it.InstrumentTypeAnalytes)
            .Include(it => it.Instruments)
            .ThenInclude(ins => ins.InstrumentPeripherals)
            .Where(ins => ins.LabId == labId)
            .ToListAsync();

        foreach (var response in responses)
            await InstrumentTypeRs.UpsertFromResponse(response, models, ctx);

        await ctx.SaveChangesAsync();

        var query = ctx.InstrumentTypes
            .Where(p => p.LabId == labId);
        var updatedResponses = await InstrumentTypeRs.FetchInstrumentTypes(query);
        return updatedResponses;
    }

    public async Task<List<DBEnumRs>> FetchDBEnumRss(int labId)
    {
        await using var ctx = _ctxFactory.Create;
        var query = ctx.DBEnums
            .Where(p => p.LabId == labId);
        var ret = await DBEnumRs.FetchDbEnumRss(query);
        return ret;
    }

    public async Task<List<DBEnumRs>> UpsertDBEnumRss(List<DBEnumRs> responses, int labId)
    {
        await using var ctx = _ctxFactory.Create;

        var models = await ctx.DBEnums
            .Where(ins => ins.LabId == labId)
            .ToListAsync();

        DBEnumRs.Delete(responses, models, ctx);

        foreach (var response in responses)
            await DBEnumRs.UpsertFromResponse(response, models, ctx);

        await ctx.SaveChangesAsync();

        var query = ctx.DBEnums
            .Where(p => p.LabId == labId);
        var updatedResponses = await DBEnumRs.FetchDbEnumRss(query);
        return updatedResponses;
    }

    public async Task<List<CcSampleCategoryRs>> UpsertCcSampleCategoryRss(List<CcSampleCategoryRs> responses)
    {
        await using var ctx = _ctxFactory.Create;

        var models = await ctx.CcSampleCategories
            .ToListAsync();

        CcSampleCategoryRs.Delete(responses, models, ctx);

        foreach (var response in responses)
            await CcSampleCategoryRs.UpsertFromResponse(response, models, ctx);

        await ctx.SaveChangesAsync();

        var query = ctx.CcSampleCategories;
        var updatedResponses = await CcSampleCategoryRs.FetchCcSampleCategoryRss(query);
        return updatedResponses;
    }


    public async Task<List<CcSampleCategoryRs>> FetchCCSampleCategoryRss()
    {
        await using var ctx = _ctxFactory.Create;
        var query = ctx.CcSampleCategories;
        var ret = await CcSampleCategoryRs.FetchCcSampleCategoryRss(query);
        return ret;
    }

    public async Task<List<FileParserRs>> FetchFileParserRss()
    {
        await using var ctx = _ctxFactory.Create;
        var query = ctx.FileParsers;
        var ret = await FileParserRs.FetchFileParserRss(query);
        return ret;
    }

    public async Task<List<FileParserRs>> UpsertFileParserRss(List<FileParserRs> responses)
    {
        await using var ctx = _ctxFactory.Create;
        var models = await ctx.FileParsers
            .Include(fp => fp.Fields)
            .ToListAsync();

        foreach (var response in responses)
            await FileParserRs.UpsertFromResponse(response, models, ctx);

        await ctx.SaveChangesAsync();

        var query = ctx.FileParsers;
        var updatedResponses = await FileParserRs.FetchFileParserRss(query);
        return updatedResponses;
    }

    public async Task<List<ItemTypeRs>> FetchItemTypeRss(int stateId)
    {
        await using var ctx = _ctxFactory.Create;
        var query = ctx.ItemTypes.Where(it => it.StateId == stateId);
        var ret = await ItemTypeRs.FetchItemTypeRss(query);
        return ret;
    }

    public async Task<List<ItemTypeRs>> UpsertItemTypeRss(List<ItemTypeRs> responses, int stateId)
    {
        await using var ctx = _ctxFactory.Create;
        var models = await ctx.ItemTypes
            .Include(it => it.ItemCategories)
            .Where(it => it.StateId == stateId)
            .ToListAsync();

        foreach (var response in responses)
            await ItemTypeRs.UpsertFromResponse(response, models, ctx);

        await ctx.SaveChangesAsync();

        var query = ctx.ItemTypes
            .Where(it => it.StateId == stateId);
        var updatedResponses = await ItemTypeRs.FetchItemTypeRss(query);
        return updatedResponses;
    }

    public async Task<List<NavMenuItemRs>> FetchNavMenuItemRss(int labId)
    {
        await using var ctx = _ctxFactory.Create;
        var query = ctx.NavMenuItem.Where(it => it.LabId == labId);
        var ret = await NavMenuItemRs.FetchNavItems(query);
        return ret;
    }

    public async Task<List<NavMenuItemRs>> UpsertNavMenuItemRss(List<NavMenuItemRs> responses, int labId)
    {
        if (responses == null)
            throw new ArgumentNullException(nameof(responses), "UpsertNavMenuItemRss: responses parameter cannot be null");

        Console.WriteLine($"UpsertNavMenuItemRss: Starting upsert for {responses.Count} responses");

        await using var ctx = _ctxFactory.Create;
        var models = await ctx.NavMenuItem
            .Include(nmi => nmi.ChildItems)
            .Include(nmi => nmi.ParentItem)
            .Where(nmi => nmi.LabId == labId)
            .ToListAsync();

        Console.WriteLine($"UpsertNavMenuItemRss: Loaded {models.Count} existing models from database");

        // Process each root item (which will recursively process all children)
        foreach (var response in responses)
        {
            Console.WriteLine($"UpsertNavMenuItemRss: Processing response '{response.Name}'");
            await NavMenuItemRs.UpsertFromResponse(response, models, ctx);
        }

        Console.WriteLine($"UpsertNavMenuItemRss: Saving changes to database");
        await ctx.SaveChangesAsync();
        Console.WriteLine($"UpsertNavMenuItemRss: Changes saved successfully");

        Console.WriteLine($"UpsertNavMenuItemRss: Fetching updated responses");
        var query = ctx.NavMenuItem
            .Where(nmi => nmi.LabId == labId);
        var updatedResponses = await NavMenuItemRs.FetchNavItems(query);

        if (updatedResponses == null)
            throw new InvalidOperationException("UpsertNavMenuItemRss: FetchNavItems returned null - this should never happen");

        Console.WriteLine($"UpsertNavMenuItemRss: FetchNavItems returned {updatedResponses.Count} items");

        return updatedResponses;
    }


    public async Task<List<NeededByRs>> FetchNeededByRss(int labId)
    {
        await using var ctx = _ctxFactory.Create;
        var query = ctx.NeededBy.Where(it => it.LabId == labId);
        var ret = await NeededByRs.FetchNeededByRss(query);
        return ret;
    }

    public async Task<List<NeededByRs>> UpsertNeededByRss(List<NeededByRs> responses, int labId)
    {
        await using var ctx = _ctxFactory.Create;
        var models = await ctx.NeededBy
            .Where(nmi => nmi.LabId == labId)
            .ToListAsync();

        foreach (var response in responses)
            await NeededByRs.UpsertFromResponse(response, models, ctx);

        await ctx.SaveChangesAsync();

        var query = ctx.NeededBy
            .Where(nmi => nmi.LabId == labId);
        var updatedResponses = await NeededByRs.FetchNeededByRss(query);
        return updatedResponses;
    }

    public async Task<List<PotencyCategoryRs>> FetchPotencyCategoryRss(int stateId)
    {
        await using var ctx = _ctxFactory.Create;
        var query = ctx.PotencyCategories.Where(it => it.StateId == stateId);
        var ret = await PotencyCategoryRs.FetchPotencyCategoryRss(query);
        return ret;
    }

    public async Task<List<PotencyCategoryRs>> UpsertPotencyCategoryRss(List<PotencyCategoryRs> responses)
    {
        await using var ctx = _ctxFactory.Create;
        var models = await ctx.PotencyCategories
            .ToListAsync();

        foreach (var response in responses)
            await PotencyCategoryRs.UpsertFromResponse(response, models, ctx);

        await ctx.SaveChangesAsync();

        var query = ctx.PotencyCategories;
        var updatedResponses = await PotencyCategoryRs.FetchPotencyCategoryRss(query);
        return updatedResponses;
    }

    public async Task<List<TestCategoryRs>> FetchTestCategoryRss(int stateId)
    {
        await using var ctx = _ctxFactory.Create;
        var query = ctx.TestCategory.Where(it => it.StateId == stateId);
        var ret = await TestCategoryRs.FetchTestCategoryRss(query);
        return ret;
    }

    public async Task<List<TestCategoryRs>> UpsertTestCategoryRss(List<TestCategoryRs> responses, int stateId)
    {
        await using var ctx = _ctxFactory.Create;
        var models = await ctx.TestCategory
            .Where(nmi => nmi.StateId == stateId)
            .ToListAsync();

        foreach (var response in responses)
            await TestCategoryRs.UpsertFromResponse(response, models, ctx);

        await ctx.SaveChangesAsync();

        var query = ctx.TestCategory
            .Where(nmi => nmi.StateId == stateId);
        var updatedResponses = await TestCategoryRs.FetchTestCategoryRss(query);
        return updatedResponses;
    }

    public async Task<List<ClientLicenseTypeRs>> FetchClientLicenseTypeRss(int stateId)
    {
        await using var ctx = _ctxFactory.Create;
        var query = ctx.ClientLicenseTypes.Where(it => it.StateId == stateId);
        var ret = await ClientLicenseTypeRs.FetchClientLicenseTypeRss(query);
        return ret;
    }

    public async Task<List<ClientLicenseTypeRs>> UpsertClientLicenseTypeRss(List<ClientLicenseTypeRs> responses, int stateId)
    {
        await using var ctx = _ctxFactory.Create;
        var models = await ctx.ClientLicenseTypes
            .Where(nmi => nmi.StateId == stateId)
            .ToListAsync();

        foreach (var response in responses)
            await ClientLicenseTypeRs.UpsertFromResponse(response, models, ctx);

        await ctx.SaveChangesAsync();

        var query = ctx.ClientLicenseTypes
            .Where(nmi => nmi.StateId == stateId);
        var updatedResponses = await ClientLicenseTypeRs.FetchClientLicenseTypeRss(query);
        return updatedResponses;
    }

    public async Task<List<ClientLicenseCategoryRs>> FetchClientLicenseCategoryRss()
    {
        await using var ctx = _ctxFactory.Create;
        var query = ctx.ClientLicenseCategories;
        var ret = await ClientLicenseCategoryRs.FetchClientLicenseCategoryRss(query);
        return ret;
    }

    public async Task<List<ClientLicenseCategoryRs>> UpsertClientLicenseCategoryRss(List<ClientLicenseCategoryRs> responses)
    {
        await using var ctx = _ctxFactory.Create;
        var models = await ctx.ClientLicenseCategories
            .ToListAsync();

        foreach (var response in responses)
            await ClientLicenseCategoryRs.UpsertFromResponse(response, models, ctx);

        await ctx.SaveChangesAsync();

        var query = ctx.ClientLicenseCategories;
        var updatedResponses = await ClientLicenseCategoryRs.FetchClientLicenseCategoryRss(query);
        return updatedResponses;
    }


    public async Task<List<ClientRs>> FetchClientRss(int labId)
    {
        await using var ctx = _ctxFactory.Create;
        var query = ctx.Clients.Where(it => it.LabId == labId);
        var ret = await ClientRs.FetchClientRss(query);
        return ret;
    }

    public async Task<List<ClientRs>> UpsertClientRss(List<ClientRs> responses, int labId)
    {
        await using var ctx = _ctxFactory.Create;
        var models = await ctx.Clients
            .Include(cl => cl.ClientLicenses)
            .Include(cl => cl.ClientPricings)
            .Where(nmi => nmi.LabId == labId)
            .ToListAsync();

        foreach (var response in responses)
            await ClientRs.UpsertFromResponse(response, models, ctx, labId);

        await ctx.SaveChangesAsync();

        var query = ctx.Clients
            .Where(nmi => nmi.LabId == labId);
        var updatedResponses = await ClientRs.FetchClientRss(query);
        return updatedResponses;
    }

    public async Task<List<UserLabRs>> FetchUserLabRss(int userId)
    {
        await using var ctx = _ctxFactory.Create;
        var query = ctx.UserLabs.Where(ul => ul.AspNetUserId == userId);
        var response = await UserLabRs.FetchUeUserLabRss(query);
        return response;
    }

    public async Task<List<ControlSampleSpecificationRs>> FetchControlSampleSpecificationRss(int labId)
    {
        await using var ctx = _ctxFactory.Create;
        var query = ctx.ControlSampleSampleSpecifications.Where(css => css.LabId == labId);
        var ret = await ControlSampleSpecificationRs.FetchControlSampleSpecificationRss(query);
        return ret;
    }

    public async Task<List<ControlSampleSpecificationRs>> UpsertControlSampleSpecificationRss(List<ControlSampleSpecificationRs> responses, int labId)
    {
        if (responses == null) throw new ArgumentNullException(nameof(responses));

        // Validate all responses first
        var allResponsesForValidation = await FetchControlSampleSpecificationRss(labId);
        foreach (var response in responses)
        {
            var validationResult = ControlSampleSpecificationRs.Validate(response, allResponsesForValidation, labId);
            if (!validationResult.IsValid)
            {
                var errors = string.Join(", ", validationResult.Errors.Select(e => e.ErrorMessage));
                throw new InvalidOperationException($"Validation failed for ControlSampleSpecification: {errors}");
            }
        }

        await using var ctx = _ctxFactory.Create;
        var models = await ctx.ControlSampleSampleSpecifications
            .Where(css => css.LabId == labId)
            .ToListAsync();

        foreach (var response in responses)
            await ControlSampleSpecificationRs.UpsertFromResponse(response, models, ctx);

        await ctx.SaveChangesAsync();

        var query = ctx.ControlSampleSampleSpecifications
            .Where(css => css.LabId == labId);
        var updatedResponses = await ControlSampleSpecificationRs.FetchControlSampleSpecificationRss(query);
        return updatedResponses;
    }

    public async Task<List<LabAssetVendorRs>> FetchLabAssetVendorRss(int labId)
    {
        await using var ctx = _ctxFactory.Create;
        var query = ctx.LabAssetVendors.Where(lav => lav.LabId == labId);
        var ret = await LabAssetVendorRs.FetchLabAssetVendors(query);
        return ret;
    }

    public async Task<List<LabAssetVendorRs>> UpsertLabAssetVendorRss(List<LabAssetVendorRs> responses, int labId)
    {
        if (responses == null) throw new ArgumentNullException(nameof(responses));

        // Validate all responses first
        var allResponsesForValidation = await FetchLabAssetVendorRss(labId);
        foreach (var response in responses)
        {
            var validationResult = LabAssetVendorRs.Validate(response, allResponsesForValidation, labId);
            if (!validationResult.IsValid)
            {
                var errors = string.Join(", ", validationResult.Errors.Select(e => e.ErrorMessage));
                throw new InvalidOperationException($"Validation failed for LabAssetVendor: {errors}");
            }
        }

        await using var ctx = _ctxFactory.Create;
        var models = await ctx.LabAssetVendors
            .Where(lav => lav.LabId == labId)
            .ToListAsync();

        await LabAssetVendorRs.UpsertFromResponses(responses, models, ctx);

        await ctx.SaveChangesAsync();

        var query = ctx.LabAssetVendors
            .Where(lav => lav.LabId == labId);
        var updatedResponses = await LabAssetVendorRs.FetchLabAssetVendors(query);
        return updatedResponses;
    }

    public async Task<List<LabAssetTypeRs>> FetchLabAssetTypeRss(int labId)
    {
        await using var ctx = _ctxFactory.Create;
        var query = ctx.LabAssetTypes.Where(lat => lat.LabId == labId);
        var ret = await LabAssetTypeRs.FetchLabAssetTypes(query);
        return ret;
    }

    public async Task<List<LabAssetTypeRs>> UpsertLabAssetTypeRss(List<LabAssetTypeRs> responses, int labId)
    {
        if (responses == null) throw new ArgumentNullException(nameof(responses));

        // Validate all responses first
        var allResponsesForValidation = await FetchLabAssetTypeRss(labId);
        foreach (var response in responses)
        {
            var validationResult = LabAssetTypeRs.Validate(response, allResponsesForValidation, labId);
            if (!validationResult.IsValid)
            {
                var errors = string.Join(", ", validationResult.Errors.Select(e => e.ErrorMessage));
                throw new InvalidOperationException($"Validation failed for LabAssetType: {errors}");
            }
        }

        await using var ctx = _ctxFactory.Create;
        var models = await ctx.LabAssetTypes
            .Include(lat => lat.ReferenceStandardCompounds)
            .Where(lat => lat.LabId == labId)
            .ToListAsync();

        await LabAssetTypeRs.UpsertFromResponses(responses, models, ctx);

        await ctx.SaveChangesAsync();

        var query = ctx.LabAssetTypes
            .Where(lat => lat.LabId == labId);
        var updatedResponses = await LabAssetTypeRs.FetchLabAssetTypes(query);
        return updatedResponses;
    }

    public async Task<List<PurchasedReagentLabAssetRs>> FetchPurchasedReagentLabAssetRss(int labId)
    {
        await using var ctx = _ctxFactory.Create;
        var query = ctx.PurchasedReagentLabAssets
            .Where(prl => prl.LabAssetType.LabId == labId);
        var ret = await PurchasedReagentLabAssetRs.FetchPurchasedReagentLabAssets(query);

        return ret;
    }

    public async Task<List<PurchasedReagentLabAssetRs>> UpsertPurchasedReagentLabAssetRss(List<PurchasedReagentLabAssetRs> responses, int labId)
    {
        if (responses == null) throw new ArgumentNullException(nameof(responses));

        // Validate all responses first
        var allResponsesForValidation = await FetchPurchasedReagentLabAssetRss(labId);
        foreach (var response in responses)
        {
            var validationResult = PurchasedReagentLabAssetRs.Validate(response, allResponsesForValidation, labId);
            if (!validationResult.IsValid)
            {
                var errors = string.Join(", ", validationResult.Errors.Select(e => e.ErrorMessage));
                throw new InvalidOperationException($"Validation failed for PurchasedReagentLabAsset: {errors}");
            }
        }

        await using var ctx = _ctxFactory.Create;
        var models = await ctx.PurchasedReagentLabAssets
            .Include(prl => prl.LabAssetType)
            .Include(prl => prl.LabAssetVendor)
            .Include(prl => prl.ReceivedBy)
            .Include(prl => prl.ReferenceStandardConcentrations)
            .Where(prl => prl.LabAssetType.LabId == labId)
            .ToListAsync();

        await PurchasedReagentLabAssetRs.UpsertFromResponses(responses, models, ctx);

        await ctx.SaveChangesAsync();

        var query = ctx.PurchasedReagentLabAssets
            .Include(prl => prl.LabAssetType)
            .Include(prl => prl.LabAssetVendor)
            .Include(prl => prl.ReceivedBy)
            .Include(prl => prl.ReferenceStandardConcentrations)
            .Where(prl => prl.LabAssetType.LabId == labId);
        var updatedResponses = await PurchasedReagentLabAssetRs.FetchPurchasedReagentLabAssets(query);
        return updatedResponses;
    }

    public async Task<List<AnalyticalBatchSopRs>> UpsertAnalyticalBatchSopRss(List<AnalyticalBatchSopRs> responses, int labId)
    {
        if (responses == null) throw new ArgumentNullException(nameof(responses));

        // Validate all responses first
        var allResponsesForValidation = await FetchAnalyticalBatchSopRss(labId);
        foreach (var response in responses)
        {
            var validationResult = AnalyticalBatchSopRs.Validate(response, allResponsesForValidation, labId);
            if (!validationResult.IsValid)
            {
                throw new ValidationException($"Validation failed for AnalyticalBatchSop: {string.Join(", ", validationResult.Errors.Select(e => e.ErrorMessage))}");
            }
        }

        await using var ctx = _ctxFactory.Create;
        var models = await ctx.AnalyticalBatchSops
            .Include(abs => abs.AnalyticalBatchSopAnalytes)
            .ThenInclude(absa => absa.ComputedAnalyteConstituents)
            .Include(abs => abs.AnalyticalBatchSopControlSamples)
            .ThenInclude(abscs => abscs.ControlSampleAnalyteSopSpecifications)
            .Include(abs => abs.SopAnalysisReviewComponents)
            .Include(abs => abs.PrepBatchSopAnalyticalBatchSops)
            .Include(abs => abs.SopProcedures)
            .ThenInclude(sp => sp.SopProcedureItems)
            .Where(abs => abs.LabId == labId)
            .ToListAsync();

        await AnalyticalBatchSopRs.UpsertFromResponses(responses, models, ctx);

        await ctx.SaveChangesAsync();

        var query = ctx.AnalyticalBatchSops
            .Where(abs => abs.LabId == labId);
        var analyteSelectors = await _selectorService.AnalyteCas(true, false);
        var updatedResponses = await AnalyticalBatchSopRs.FetchAnalyticalBatchSopRss(query, analyteSelectors);
        return updatedResponses;
    }

    public async Task<List<NavBatchSopDto>> GetPrepSops(string sopGroup, string appUrl, int labId)
    {
        await using var ctx = _ctxFactory.Create;

        // Get effective prep batch SOPs for the group
        var sopIds = await GetEffectivePrepBatchSopIds(sopGroup, labId);

        var sops = await ctx.PrepBatchSops
            .Where(sop => sop.SopGroup == sopGroup && sopIds.Contains(sop.Id))
            .Select(sop => NavBatchSopDto.Create(sop.Id, sop.Name, sop.Sop, appUrl))
            .ToListAsync();

        return sops;
    }

    public async Task<List<NavBatchSopDto>> GetAnalyticalSops(string sopGroup, string appUrl, int labId)
    {
        await using var ctx = _ctxFactory.Create;

        var sops = await ctx.AnalyticalBatchSops
            .Where(sop => sop.SopGroup == sopGroup)
            .Select(sop => NavBatchSopDto.Create(sop.Id, sop.Name, sop.Sop, appUrl))
            .ToListAsync();

        return sops;
    }

    private async Task<List<int>> GetEffectivePrepBatchSopIds(string sopGroup, int labId)
    {
        await using var ctx = _ctxFactory.Create;

        // This logic should match the PrepBatchService.EffectivePrepBatchSopIds method
        // For now, return all SOPs in the group - this can be refined later
        var sopIds = await ctx.PrepBatchSops
            .Where(sop => sop.SopGroup == sopGroup && sop.LabId == labId)
            .Select(sop => sop.Id)
            .ToListAsync();

        return sopIds;
    }

    public async Task<List<NavMenuItemVm>> FetchMainNavMenuProcessed(int labId)
    {
        await using var ctx = _ctxFactory.Create;

        var menuItems = await ctx.NavMenuItem
            .Where(mi =>
                mi.LabId == labId)
            .Select(mi => new NavMenuItemVm
            {
                MenuKey = mi.MenuKey,
                Icon = mi.Icon,
                Id = mi.Id,
                AppUrl = mi.Url,
                UrlArgs = mi.UrlArgs,
                Name = mi.Name,
                PageTitle = mi.PageTitle,
                Order = mi.Order,
                ParentItemId = mi.ParentItemId,
                Slug = mi.Slug,
                Breadcrumb = mi.Name,
                SpecialProcessingArgs = mi.SpecialProcessingArgs,
                SpecialProcessingMethod = mi.SpecialProcessingMethod,
                ChildItems = new List<NavMenuItemVm>(),
                Sops = new List<NavBatchSopVm>(),
                ArbitratorVisible = false,
                NavigationUrl = mi.Url ?? "#"
            }).ToListAsync();

        // Build parent-child relationships and process SOPs
        foreach (var menuItem in menuItems)
        {
            menuItem.Breadcrumb = menuItem.Name;
            if (menuItem.ChildItems == null)
                menuItem.ChildItems = new List<NavMenuItemVm>();
            if (menuItem.Sops == null)
                menuItem.Sops = new List<NavBatchSopVm>();

            // Process SOPs for batch-related pages
            if (!string.IsNullOrEmpty(menuItem.AppUrl) && !string.IsNullOrEmpty(menuItem.UrlArgs))
            {
                var link = menuItem.AppUrl.ToLower();
                List<NavBatchSopVm> sops = new List<NavBatchSopVm>();

                if (link.Contains("prep-batch"))
                {
                    sops = await GetPrepSopsForMenu(menuItem.UrlArgs, menuItem.AppUrl, labId);
                }
                else if (link.Contains("analytical-batch") || link.Contains("analytical-review"))
                {
                    sops = await GetAnalyticalSopsForMenu(menuItem.UrlArgs, menuItem.AppUrl, labId);
                }

                // Build navigation URL based on SOP count
                var url = menuItem.AppUrl;
                switch (sops.Count)
                {
                    case 0:
                        break;
                    case 1:
                        url = url + $"/{sops.Single().Id}";
                        break;
                    case > 1:
                        menuItem.ArbitratorVisible = true;
                        menuItem.Sops = sops;
                        break;
                }

                menuItem.NavigationUrl = url;
            }
            else
            {
                menuItem.NavigationUrl = menuItem.AppUrl ?? "#";
            }
        }

        // Build parent-child relationships
        foreach (var menuItem in menuItems.Where(mi => mi.ParentItemId != null))
        {
            var parentItem = menuItems.SingleOrDefault(mi => mi.Id == menuItem.ParentItemId);
            if (parentItem != null)
            {
                parentItem.ChildItems.Add(menuItem);
                menuItem.Breadcrumb = parentItem.Breadcrumb + ">" + menuItem.Name;
            }
        }

        return menuItems;
    }

    private async Task<List<NavBatchSopVm>> GetPrepSopsForMenu(string sopGroup, string appUrl, int labId)
    {
        await using var ctx = _ctxFactory.Create;

        var navBatchSopVms = await ctx.PrepBatchSops
            .Where(sop => sop.SopGroup == sopGroup && sop.LabId == labId)
            .Select(sop => NavBatchSopVm.Create(sop.Id, sop.Name, sop.Sop, appUrl))
            .ToListAsync();

        return navBatchSopVms;
    }

    private async Task<List<NavBatchSopVm>> GetAnalyticalSopsForMenu(string sopGroup, string appUrl, int labId)
    {
        await using var ctx = _ctxFactory.Create;

        var navBatchSopVms = await ctx.AnalyticalBatchSops
            .Where(sop => sop.SopGroup == sopGroup && sop.LabId == labId)
            .Select(sop => NavBatchSopVm.Create(sop.Id, sop.Name, sop.Sop, appUrl))
            .ToListAsync();

        return navBatchSopVms;
    }

    public async Task<List<AnalyticalBatchSopRs>> FetchAnalyticalBatchSopRss(int labId)
    {
        await using var ctx = _ctxFactory.Create;
        var query = ctx.AnalyticalBatchSops
            .Where(abs => abs.LabId == labId);
        var analyteSelectors = await _selectorService.AnalyteCas(true, false);
        var ret = await AnalyticalBatchSopRs.FetchAnalyticalBatchSopRss(query, analyteSelectors);
        return ret;
    }

    public async Task<List<PreparedReagentLabAssetRs>> FetchPreparedReagentLabAssetRss(int labId)
    {
        await using var ctx = _ctxFactory.Create;
        var query = ctx.PreparedReagentLabAssets
            .Include(prl => prl.LabAssetType)
            .Include(prl => prl.ReagentPrepLogBatch)
            .Where(prl => prl.LabAssetType.LabId == labId);
        var ret = await PreparedReagentLabAssetRs.FetchPreparedReagentLabAssets(query);
        return ret;
    }

    public async Task<List<PreparedReagentLabAssetRs>> UpsertPreparedReagentLabAssetRss(List<PreparedReagentLabAssetRs> responses, int labId)
    {
        if (responses == null) throw new ArgumentNullException(nameof(responses));

        // Validate all responses first
        var allResponsesForValidation = await FetchPreparedReagentLabAssetRss(labId);
        foreach (var response in responses)
        {
            var validationResult = PreparedReagentLabAssetRs.Validate(response, allResponsesForValidation, labId);
            if (!validationResult.IsValid)
            {
                var errors = string.Join(", ", validationResult.Errors.Select(e => e.ErrorMessage));
                throw new InvalidOperationException($"Validation failed for PreparedReagentLabAsset: {errors}");
            }
        }

        await using var ctx = _ctxFactory.Create;
        var models = await ctx.PreparedReagentLabAssets
            .Include(prl => prl.LabAssetType)
            .Include(prl => prl.ReagentPrepLogBatch)
            .Where(prl => prl.LabAssetType.LabId == labId)
            .ToListAsync();

        await PreparedReagentLabAssetRs.UpsertFromResponses(responses, models, ctx);

        await ctx.SaveChangesAsync();

        var query = ctx.PreparedReagentLabAssets
            .Include(prl => prl.LabAssetType)
            .Include(prl => prl.ReagentPrepLogBatch)
            .Where(prl => prl.LabAssetType.LabId == labId);
        var updatedResponses = await PreparedReagentLabAssetRs.FetchPreparedReagentLabAssets(query);
        return updatedResponses;
    }

    public async Task<List<LabDocumentRs>> FetchLabDocuments(string entityType, int entityId, int labId)
    {
        await using var ctx = _ctxFactory.Create;

        return entityType.ToLower() switch
        {
            "labasset" => await FetchLabAssetDocuments(ctx, entityId, labId),
            "labassettype" => await FetchLabAssetTypeDocuments(ctx, entityId, labId),
            "instrument" => await FetchInstrumentDocuments(ctx, entityId, labId),
            "instrumenttype" => await FetchInstrumentTypeDocuments(ctx, entityId, labId),
            _ => throw new ArgumentException($"Unsupported entity type: {entityType}")
        };
    }

    private async Task<List<LabDocumentRs>> FetchLabAssetDocuments(NCLimsContext ctx, int labAssetId, int labId)
    {
        var documents = await ctx.LabAssetLabDocuments
            .Include(d => d.Versions).ThenInclude(v => v.FileStorage)
            .Include(d => d.LabAsset)
            .Where(d => d.LabAssetId == labAssetId && d.LabId == labId)
            .ToListAsync();

        return documents.Select(LabDocumentRs.FromLabAssetDocument).ToList();
    }

    private async Task<List<LabDocumentRs>> FetchLabAssetTypeDocuments(NCLimsContext ctx, int labAssetTypeId, int labId)
    {
        var documents = await ctx.LabAssetTypeLabDocuments
            .Include(d => d.Versions).ThenInclude(v => v.FileStorage)
            .Include(d => d.LabAssetType)
            .Where(d => d.LabAssetTypeId == labAssetTypeId && d.LabId == labId)
            .ToListAsync();

        return documents.Select(LabDocumentRs.FromLabAssetTypeDocument).ToList();
    }

    private async Task<List<LabDocumentRs>> FetchInstrumentDocuments(NCLimsContext ctx, int instrumentId, int labId)
    {
        var documents = await ctx.InstrumentLabDocuments
            .Include(d => d.Versions).ThenInclude(v => v.FileStorage)
            .Include(d => d.Instrument)
            .Where(d => d.InstrumentId == instrumentId && d.LabId == labId)
            .ToListAsync();

        return documents.Select(d => new LabDocumentRs
        {
            LabDocumentId = d.Id,
            Name = d.Name,
            Folder = d.Folder,
            DocumentType = d.DocumentType,
            DocFormatType = d.DocFormatType.ToString(),
            EntityType = "Instrument",
            EntityId = d.InstrumentId,
            EntityName = d.Instrument?.Name,
            Active = d.Active,
            LabId = d.LabId,
            Versions = d.Versions?.Select(LabDocumentVersionRs.FromLabDocumentVersion).ToList() ?? new()
        }).ToList();
    }

    private async Task<List<LabDocumentRs>> FetchInstrumentTypeDocuments(NCLimsContext ctx, int instrumentTypeId, int labId)
    {
        var documents = await ctx.InstrumentTypeLabDocuments
            .Include(d => d.Versions).ThenInclude(v => v.FileStorage)
            .Include(d => d.InstrumentType)
            .Where(d => d.InstrumentTypeId == instrumentTypeId && d.LabId == labId)
            .ToListAsync();

        return documents.Select(d => new LabDocumentRs
        {
            LabDocumentId = d.Id,
            Name = d.Name,
            Folder = d.Folder,
            DocumentType = d.DocumentType,
            DocFormatType = d.DocFormatType.ToString(),
            EntityType = "InstrumentType",
            EntityId = d.InstrumentTypeId,
            EntityName = d.InstrumentType?.Name,
            Active = d.Active,
            LabId = d.LabId,
            Versions = d.Versions?.Select(LabDocumentVersionRs.FromLabDocumentVersion).ToList() ?? new()
        }).ToList();
    }

    public async Task<LabDocumentRs> CreateDocumentFolder(CreateFolderRequest request, int labId)
    {
        await using var ctx = _ctxFactory.Create;

        LabDocument document = request.EntityType.ToLower() switch
        {
            "labasset" => new LabAssetLabDocument
            {
                LabAssetId = request.EntityId,
                Name = request.FolderName,
                Folder = request.FolderName,
                DocumentType = request.DocumentType,
                DocFormatType = DocFormatType.Pdf,
                LabId = labId,
                Active = true,
                Deleted = false
            },
            "labassettype" => new LabAssetTypeLabDocument
            {
                LabAssetTypeId = request.EntityId,
                Name = request.FolderName,
                Folder = request.FolderName,
                DocumentType = request.DocumentType,
                DocFormatType = DocFormatType.Pdf,
                LabId = labId,
                Active = true,
                Deleted = false
            },
            "instrumenttype" => new InstrumentTypeLabDocument
            {
                InstrumentTypeId = request.EntityId,
                Name = request.FolderName,
                Folder = request.FolderName,
                DocumentType = request.DocumentType,
                DocFormatType = DocFormatType.Pdf,
                LabId = labId,
                Active = true,
                Deleted = false
            },
            "instrument" => new InstrumentLabDocument
            {
                InstrumentId = request.EntityId,
                Name = request.FolderName,
                Folder = request.FolderName,
                DocumentType = request.DocumentType,
                DocFormatType = DocFormatType.Pdf,
                LabId = labId,
                Active = true,
                Deleted = false
            },
            _ => throw new ArgumentException($"Unsupported entity type: {request.EntityType}")
        };

        ctx.Add(document);
        await ctx.SaveChangesAsync();

        // Return the created document
        return request.EntityType.ToLower() switch
        {
            "labasset" => LabDocumentRs.FromLabAssetDocument((LabAssetLabDocument)document),
            "labassettype" => LabDocumentRs.FromLabAssetTypeDocument((LabAssetTypeLabDocument)document),
            "instrumenttype" => LabDocumentRs.FromInstrumentTypeDocument((InstrumentTypeLabDocument)document),
            "instrument" => LabDocumentRs.FromInstrumentDocument((InstrumentLabDocument)document),
            _ => throw new ArgumentException($"Unsupported entity type: {request.EntityType}")
        };
    }

    public async Task<LabDocumentRs> UploadDocument(Responses.Lab_Assets.DocumentUploadRequest request, int labId)
    {
        await using var ctx = _ctxFactory.Create;

        // Find or create the document folder
        LabDocument document = request.EntityType.ToLower() switch
        {
            "labasset" => await ctx.LabAssetLabDocuments
                .Include(d => d.Versions)
                .Include(d => d.LabAsset)
                .FirstOrDefaultAsync(d => d.LabAssetId == request.EntityId &&
                                         d.Folder == request.Folder &&
                                         d.DocumentType == request.DocumentType &&
                                         d.Name == request.Name &&
                                         d.LabId == labId),
            "labassettype" => await ctx.LabAssetTypeLabDocuments
                .Include(d => d.Versions)
                .Include(d => d.LabAssetType)
                .FirstOrDefaultAsync(d => d.LabAssetTypeId == request.EntityId &&
                                         d.Folder == request.Folder &&
                                         d.DocumentType == request.DocumentType &&
                                         d.Name == request.Name &&
                                         d.LabId == labId),
            "instrumenttype" => await ctx.InstrumentTypeLabDocuments
                .Include(d => d.Versions)
                .Include(d => d.InstrumentType)
                .FirstOrDefaultAsync(d => d.InstrumentTypeId == request.EntityId &&
                                         d.Folder == request.Folder &&
                                         d.DocumentType == request.DocumentType &&
                                         d.Name == request.Name &&
                                         d.LabId == labId),
            "instrument" => await ctx.InstrumentLabDocuments
                .Include(d => d.Versions)
                .Include(d => d.Instrument)
                .FirstOrDefaultAsync(d => d.InstrumentId == request.EntityId &&
                                         d.Folder == request.Folder &&
                                         d.DocumentType == request.DocumentType &&
                                         d.Name == request.Name &&
                                         d.LabId == labId),
            _ => throw new ArgumentException($"Unsupported entity type: {request.EntityType}")
        };

        if (document == null)
        {
            // Create new document folder
            document = request.EntityType.ToLower() switch
            {
                "labasset" => new LabAssetLabDocument
                {
                    LabAssetId = request.EntityId,
                    Name = request.Name,
                    Folder = request.Folder,
                    DocumentType = request.DocumentType,
                    DocFormatType = DocFormatType.Pdf,
                    LabId = labId,
                    Active = true,
                    Deleted = false
                },
                "labassettype" => new LabAssetTypeLabDocument
                {
                    LabAssetTypeId = request.EntityId,
                    Name = request.Name,
                    Folder = request.Folder,
                    DocumentType = request.DocumentType,
                    DocFormatType = DocFormatType.Pdf,
                    LabId = labId,
                    Active = true,
                    Deleted = false
                },
                "instrumenttype" => new InstrumentTypeLabDocument
                {
                    InstrumentTypeId = request.EntityId,
                    Name = request.Name,
                    Folder = request.Folder,
                    DocumentType = request.DocumentType,
                    DocFormatType = DocFormatType.Pdf,
                    LabId = labId,
                    Active = true,
                    Deleted = false
                },
                "instrument" => new InstrumentLabDocument
                {
                    InstrumentId = request.EntityId,
                    Name = request.Name,
                    Folder = request.Folder,
                    DocumentType = request.DocumentType,
                    DocFormatType = DocFormatType.Pdf,
                    LabId = labId,
                    Active = true,
                    Deleted = false
                },
                _ => throw new ArgumentException($"Unsupported entity type: {request.EntityType}")
            };
            ctx.Add(document);
        }

        // Save file using file storage service
        var fileBytes = Convert.FromBase64String(request.FileContent);
        var folderName = $"lab_{labId}/documents";
        var fileStorage = _fileStorageService.SaveFile(folderName, request.FileName, fileBytes);

        // Add to EF context for tracking
        ctx.FileStorage.Add(fileStorage);

        // Create document version
        var version = new LabDocumentVersion
        {
            LabDocument = document,
            Version = request.Version,
            EffectiveOn = DateTime.Parse(request.EffectiveOn),
            FileStorage = fileStorage,
            Active = true,
            Deleted = false
        };
        ctx.LabDocumentVersions.Add(version);

        await ctx.SaveChangesAsync();

        // Return the updated document
        return request.EntityType.ToLower() switch
        {
            "labasset" => LabDocumentRs.FromLabAssetDocument((LabAssetLabDocument)document),
            "labassettype" => LabDocumentRs.FromLabAssetTypeDocument((LabAssetTypeLabDocument)document),
            "instrumenttype" => LabDocumentRs.FromInstrumentTypeDocument((InstrumentTypeLabDocument)document),
            "instrument" => LabDocumentRs.FromInstrumentDocument((InstrumentLabDocument)document),
            _ => throw new ArgumentException($"Unsupported entity type: {request.EntityType}")
        };
    }

    public async Task<FileDownloadResponse> DownloadDocument(int fileStorageId, int labId)
    {
        await using var ctx = _ctxFactory.Create;

        var fileStorage = await ctx.FileStorage
            .FirstOrDefaultAsync(fs => fs.Id == fileStorageId);

        if (fileStorage == null)
            return null;

        try
        {
            // Get file content from file storage service
            var fileContent = _fileStorageService.GetFile(fileStorage);
            var contentType = GetContentType(fileStorage.FileName);

            // Log for debugging
            Console.WriteLine($"Retrieved file: {fileStorage.FileName}, Path: {fileStorage.FolderPath}, ContentType: {contentType}, Size: {fileContent?.Length ?? 0}");

            return new FileDownloadResponse
            {
                Content = fileContent,
                ContentType = contentType,
                FileName = fileStorage.FileName ?? "document"
            };
        }
        catch (Exception ex)
        {
            // Log error and return null if file cannot be retrieved
            Console.WriteLine($"Error retrieving file {fileStorage.FileName}: {ex.Message}");
            Console.WriteLine($"File path: {fileStorage.FolderPath}/{fileStorage.NewFileName}");
            return null;
        }
    }

    public async Task DeleteDocument(int labDocumentId, int labId)
    {
        await using var ctx = _ctxFactory.Create;

        var document = await ctx.LabDocuments
            .FirstOrDefaultAsync(d => d.Id == labDocumentId && d.LabId == labId);

        if (document != null)
        {
            document.Active = false;
            document.Deleted = true;
            await ctx.SaveChangesAsync();
        }
    }

    public async Task<LabDocumentVersionRs> UpdateDocumentEffectiveDate(UpdateEffectiveDateRequest request, int labId)
    {
        await using var ctx = _ctxFactory.Create;

        var version = await ctx.LabDocumentVersions
            .Include(v => v.FileStorage)
            .Include(v => v.LabDocument)
            .FirstOrDefaultAsync(v => v.Id == request.LabDocumentVersionId &&
                                     v.LabDocument.LabId == labId);

        if (version != null)
        {
            version.EffectiveOn = DateTime.Parse(request.EffectiveOn);
            await ctx.SaveChangesAsync();
            return LabDocumentVersionRs.FromLabDocumentVersion(version);
        }

        throw new KeyNotFoundException($"Document version {request.LabDocumentVersionId} not found");
    }


    private static string GetContentType(string fileName)
    {
        var extension = Path.GetExtension(fileName)?.ToLowerInvariant();
        return extension switch
        {
            ".pdf" => "application/pdf",
            ".doc" => "application/msword",
            ".docx" => "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
            ".xls" => "application/vnd.ms-excel",
            ".xlsx" => "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            ".png" => "image/png",
            ".jpg" or ".jpeg" => "image/jpeg",
            ".gif" => "image/gif",
            ".txt" => "text/plain",
            _ => "application/octet-stream"
        };
    }

    public async Task<List<DurableLabAssetRs>> FetchDurableLabAssetRss(int labId)
    {
        await using var ctx = _ctxFactory.Create;
        var query = ctx.DurableLabAssets
            .Include(dla => dla.LabAssetType)
            .Include(dla => dla.CalibrationCoordinator)
            .Include(dla => dla.AssetOwner)
            .Where(dla => dla.LabAssetType.LabId == labId);
        var ret = await DurableLabAssetRs.FetchDurableLabAssets(query);
        return ret;
    }

    public async Task<List<DurableLabAssetRs>> UpsertDurableLabAssetRss(List<DurableLabAssetRs> responses, int labId)
    {
        await using var ctx = _ctxFactory.Create;

        // Load existing assets for the lab
        var existingAssets = await ctx.DurableLabAssets
            .Include(dla => dla.LabAssetType)
            .Where(dla => dla.LabAssetType.LabId == labId)
            .ToListAsync();

        // Perform upsert
        await DurableLabAssetRs.UpsertFromResponses(responses, existingAssets, ctx);

        // Return updated data
        return await FetchDurableLabAssetRss(labId);
    }

    public async Task<List<ReagentPrepLogBatchSopRs>> FetchReagentPrepLogBatchSopRss(int labId)
    {
        await using var ctx = _ctxFactory.Create;
        var query = ctx.ReagentPrepLogBatchSops
            .Include(r => r.SopProcedures)
            .ThenInclude(p => p.SopProcedureItems)
            .Where(r => r.LabId == labId);
        var ret = await ReagentPrepLogBatchSopRs.FetchPrepLogBatchSopRss(query, labId, ctx);
        return ret;
    }

    public async Task<List<ReagentPrepLogBatchSopRs>> UpsertReagentPrepLogBatchSopRss(List<ReagentPrepLogBatchSopRs> responses, int labId)
    {
        if (responses == null) throw new ArgumentNullException(nameof(responses));

        // Validate all responses first
        var allResponsesForValidation = await FetchReagentPrepLogBatchSopRss(labId);
        foreach (var response in responses)
        {
            var validationResult = ReagentPrepLogBatchSopRs.Validate(response, allResponsesForValidation, labId);
            if (!validationResult.IsValid)
            {
                var errors = string.Join(", ", validationResult.Errors.Select(e => e.ErrorMessage));
                throw new InvalidOperationException($"Validation failed for ReagentPrepLogBatchSop: {errors}");
            }
        }

        await using var ctx = _ctxFactory.Create;
        var models = await ctx.ReagentPrepLogBatchSops
            .Include(r => r.SopProcedures)
            .ThenInclude(p => p.SopProcedureItems)
            .Include(r => r.SopFields)
            .Where(r => r.LabId == labId)
            .ToListAsync();

        await ReagentPrepLogBatchSopRs.UpsertFromResponses(responses, models, ctx);

        await ctx.SaveChangesAsync();

        var query = ctx.ReagentPrepLogBatchSops
            .Where(r => r.LabId == labId);
        var updatedResponses = await ReagentPrepLogBatchSopRs.FetchPrepLogBatchSopRss(query, labId, ctx);
        return updatedResponses;
    }

    #region Instrument Calibration Methods

    public async Task<List<InstrumentCalibrationRs>> FetchInstrumentCalibrationRss(int instrumentId)
    {
        await using var ctx = _ctxFactory.Create;
        var query = ctx.InstrumentCalibrations
            .Where(ic => ic.InstrumentId == instrumentId);

        return await InstrumentCalibrationRs.FetchInstrumentCalibrations(query);
    }

    public async Task<InstrumentCalibrationRs> AddInstrumentCalibration(
        AddInstrumentCalibrationRequest request,
        int currentUserId)
    {
        // Validate request
        if (request.InstrumentId <= 0)
            throw new ArgumentException("Invalid instrument ID");

        if (request.CorrelationCoefficient < 0 || request.CorrelationCoefficient > 1)
            throw new ArgumentException("Correlation coefficient must be between 0 and 1");

        if (string.IsNullOrWhiteSpace(request.ElectronicSignatureName))
            throw new ArgumentException("Electronic signature name is required");

        if (string.IsNullOrWhiteSpace(request.AffirmationText))
            throw new ArgumentException("Affirmation text is required");

        if (request.Documents == null || request.Documents.Count == 0)
            throw new ArgumentException("At least one document is required");

        await using var ctx = _ctxFactory.Create;

        // Verify instrument exists and load instrument type for LabId
        var instrument = await ctx.Instruments
            .Include(i => i.InstrumentType)
            .FirstOrDefaultAsync(i => i.Id == request.InstrumentId);

        if (instrument == null)
            throw new KeyNotFoundException($"Instrument {request.InstrumentId} not found");

        // Create calibration record
        var calibration = new InstrumentCalibration
        {
            InstrumentId = request.InstrumentId,
            CalibrationDate = request.CalibrationDate,
            CorrelationCoefficient = request.CorrelationCoefficient,
            PerformedByUserId = request.PerformedByUserId,
            ElectronicSignatureName = request.ElectronicSignatureName,
            AffirmationText = request.AffirmationText,
            RecordedDateTime = DateTime.UtcNow,
            RecordedByUserId = currentUserId,
            Active = true
        };

        ctx.InstrumentCalibrations.Add(calibration);

        // Update instrument's LastPM date
        instrument.LastPM = request.CalibrationDate;

        await ctx.SaveChangesAsync();

        // Now that calibration is saved with an ID, upload documents
        foreach (var docRequest in request.Documents)
        {
            // Save file using file storage service
            var fileBytes = Convert.FromBase64String(docRequest.FileContent);
            var folderName = $"lab_{instrument.InstrumentType.LabId}/instrument_files";
            var fileStorage = _fileStorageService.SaveFile(folderName, docRequest.FileName, fileBytes);

            // Add to EF context for tracking
            ctx.FileStorage.Add(fileStorage);

            // Create instrument configuration file for calibration document
            var calibrationDoc = new InstrumentConfigurationFile
            {
                InstrumentId = instrument.Id,
                InstrumentCalibrationId = calibration.Id,
                FileStorage = fileStorage,
                Name = docRequest.Name,
                FileType = "Calibration",
                FileName = docRequest.FileName,
                Description = docRequest.DocumentType ?? docRequest.Name, // Use DocumentType as description
                UploadedAt = DateTime.UtcNow,
                UploadedByUserId = currentUserId,
                LabId = instrument.InstrumentType.LabId,
                Active = true,
                Deleted = false
            };
            ctx.InstrumentConfigurationFiles.Add(calibrationDoc);
        }

        await ctx.SaveChangesAsync();

        // Return the created calibration
        var query = ctx.InstrumentCalibrations
            .Where(ic => ic.Id == calibration.Id);
        var result = await InstrumentCalibrationRs.FetchInstrumentCalibrations(query);

        return result.FirstOrDefault()
            ?? throw new Exception("Failed to retrieve created calibration record");
    }

    private string GetMimeType(string fileName)
    {
        var extension = Path.GetExtension(fileName).ToLowerInvariant();
        return extension switch
        {
            ".pdf" => "application/pdf",
            ".xlsx" => "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            ".xls" => "application/vnd.ms-excel",
            ".jpg" or ".jpeg" => "image/jpeg",
            ".png" => "image/png",
            ".gif" => "image/gif",
            ".txt" => "text/plain",
            _ => "application/octet-stream"
        };
    }

    #endregion

    #region Instrument Files (Method, Tuning, etc.)

    /// <summary>
    /// Fetch all files for a specific instrument
    /// </summary>
    public async Task<List<InstrumentConfigurationFileRs>> FetchInstrumentConfigurationFiles(int instrumentId, int labId)
    {
        await using var ctx = _ctxFactory.Create;

        var query = ctx.InstrumentConfigurationFiles
            .Where(f => f.InstrumentId == instrumentId && f.LabId == labId);

        return await InstrumentConfigurationFileRs.FetchInstrumentConfigurationFiles(query);
    }

    /// <summary>
    /// Upload a new instrument file (Method, Tuning, etc.)
    /// </summary>
    public async Task<InstrumentConfigurationFileRs> UploadInstrumentConfigurationFile(
        UploadInstrumentFileRequest request,
        int currentUserId,
        int labId)
    {
        await using var ctx = _ctxFactory.Create;

        // Save file to Azure File Storage
        var fileBytes = Convert.FromBase64String(request.FileContent);
        var folderName = $"lab_{labId}/instrument_files";
        var fileStorage = _fileStorageService.SaveFile(folderName, request.FileName, fileBytes);

        // Add to EF context for tracking
        ctx.FileStorage.Add(fileStorage);

        // Create instrument file record
        var instrumentConfigurationFile = new InstrumentConfigurationFile
        {
            InstrumentId = request.InstrumentId,
            FileStorage = fileStorage,
            Name = request.Name,
            FileType = request.FileType,
            InstrumentCalibrationId = request.InstrumentCalibrationId,
            Version = request.Version,
            EffectiveOn = request.EffectiveOn,
            FileName = request.FileName,
            Description = request.Description,
            UploadedAt = DateTime.UtcNow,
            UploadedByUserId = currentUserId,
            LabId = labId,
            Active = true,
            Deleted = false
        };

        ctx.InstrumentConfigurationFiles.Add(instrumentConfigurationFile);
        await ctx.SaveChangesAsync();

        // Return the created file
        var query = ctx.InstrumentConfigurationFiles
            .Where(f => f.Id == instrumentConfigurationFile.Id);

        var result = await InstrumentConfigurationFileRs.FetchInstrumentConfigurationFiles(query);
        return result.First();
    }

    /// <summary>
    /// Download an instrument file by file storage ID
    /// </summary>
    public async Task<FileDownloadResponse> DownloadInstrumentConfigurationFile(int fileStorageId, int labId)
    {
        await using var ctx = _ctxFactory.Create;

        var fileStorage = await ctx.FileStorage
            .FirstOrDefaultAsync(fs => fs.Id == fileStorageId);

        if (fileStorage == null)
            return null;

        try
        {
            // Get file content from file storage service
            var fileContent = _fileStorageService.GetFile(fileStorage);
            var contentType = GetContentType(fileStorage.FileName);

            return new FileDownloadResponse
            {
                Content = fileContent,
                ContentType = contentType,
                FileName = fileStorage.FileName ?? "document"
            };
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error downloading instrument file {fileStorageId}: {ex.Message}");
            throw;
        }
    }

    #endregion

}