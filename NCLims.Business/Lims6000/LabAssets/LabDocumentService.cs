using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using NCLims.Business.FileStorage;
using NCLims.Data;
using NCLims.Models.DTOs;
using NCLims.Models.Lims6000;
using NCLims.Models.Lims6000.LabAssets;

namespace NCLims.Business.Lims6000.LabAssets;

public interface ILabDocumentService
{
    Task<List<MiscLabDocumentVm>> GetMiscLabDocumentVms(int? labDocumentId = null);
    Task UpsertMiscLabDocuments(List<MiscLabDocumentVm> vms);
    Task<List<InstrumentLabDocumentVm>> GetInstrumentLabDocumentVms(int? instrumentId = null);
    Task<List<InstrumentTypeLabDocumentVm>> GetInstrumentTypeLabDocumentVms(int? instrumentTypeId = null);
    Task UpsertInstrumentAssetLabDocuments(List<InstrumentLabDocumentVm> vms);
    Task UpsertInstrumentTypeAssetLabDocuments(List<InstrumentTypeLabDocumentVm> vms);
    Task<List<SopLabDocumentVm>> GetSopLabDocumentVms(int? sopId = null);
    Task UpsertSopLabDocuments(List<SopLabDocumentVm> vms);
    Task<List<LabAssetTypeLabDocumentVm>> GetLabAssetTypeLabDocumentVms(int? labAssetTypeId = null);
    Task UpsertLabAssetTypeLabDocuments(List<LabAssetTypeLabDocumentVm> vms);
    Task<List<LabAssetLabDocumentVm>> GetLabAssetLabDocumentVms(int? labAssetId = null);
    Task UpsertLabAssetLabDocuments(List<LabAssetLabDocumentVm> vms);
    LabDocumentVersionVm AddDocument(int labId, string fileName, byte[] document, string version, DateTime effectiveDate);
    Task<byte[]> FetchDocBytes(int fileStorageId);

    Task UpsertLabAssetLabDocument(LabAssetLabDocumentVm vm);
    Task UpsertLabAssetTypeLabDocument(LabAssetTypeLabDocumentVm vm);
    Task UpdateLabDocumentVersionEffectiveDate(LabDocumentVersionVm vm);
    Task<LabAssetTypeLabDocumentVm> GetLabAssetTypeDocument(int labDocumentId);
    Task<LabAssetLabDocumentVm> GetLabAssetDocument(int labDocumentId);
    Task<List<LabAssetTypeLabDocumentVm>> GetLabAssetTypeLabDocuments(int labAssetTypeId);
    Task<List<LabAssetLabDocumentVm>> GetLabAssetLabDocuments(int labAssetId);
    Task<List<LabDocumentVersionVm>> GetLabDocumentVersions(int labDocumentId);
    Task<SelectorVm> GetLabDocumentsDocumentTypes();
    Task<List<InstrumentTypeLabDocumentVm>> GetInstrumentTypeLabDocuments(int instrumentTypeId);
    Task<List<InstrumentLabDocumentVm>> GetInstrumentLabDocuments(int instrumentId);
    Task UpsertInstrumentTypeLabDocuments(List<InstrumentTypeLabDocumentVm> vms);
    Task UpsertInstrumentLabDocuments(List<InstrumentLabDocumentVm> vms);
}

public class LabDocumentService(
    IUserDetailService userDetailService,
    INCLimsContextFactory ctxFactory,
    IFileStorageService fileStorageService,
    AzureFileStorageFolder azureFileStorageFolder,
    ISelectorService selectorService,
    IUserDetailService userService) : ILabDocumentService
{
    public async Task<List<MiscLabDocumentVm>> GetMiscLabDocumentVms(int? labDocumentId = null)
    {
        await using var ctx = ctxFactory.Create;
        var query = ctx.MiscLabDocuments
            .Where(d =>
                (labDocumentId == null || d.Id == labDocumentId)
                && d.LabId == userDetailService.Lab.Id);
        var ret = await MiscLabDocumentVm.ProjectToMiscLabDocumentVm(query)
            .ToListAsync();
        return ret;
    }

    public async Task UpsertMiscLabDocuments(List<MiscLabDocumentVm> vms)
    {
        await using var ctx = ctxFactory.Create;
        var labDocumentIds = vms
            .Select(v => v.LabDocumentId)
            .Where(id => id is not 0)
            .ToList();

        var models = await ctx.MiscLabDocuments
            .Include(d => d.Versions)
            .Where(md => labDocumentIds.Contains(md.Id))
            .ToListAsync();

        foreach (var vm in vms)
        {
            var model = models.SingleOrDefault(m => m.Id == vm.LabDocumentId);
            if (model == null)
            {
                model = new MiscLabDocument();
                ctx.MiscLabDocuments.Add(model);
            }

            vm.UpdateModel(model);
        }

        await ctx.SaveChangesAsync();
    }

    public async Task<List<InstrumentLabDocumentVm>> GetInstrumentLabDocumentVms(int? instrumentId = null)
    {
        await using var ctx = ctxFactory.Create;
        var query = ctx.InstrumentLabDocuments
            .Include(d => d.Versions)
            .Where(d =>
                (instrumentId == null || d.InstrumentId == instrumentId)
                && d.LabId == userDetailService.Lab.Id);

        var ret = await InstrumentLabDocumentVm.ProjectToMiscLabDocumentVm(query)
            .ToListAsync();
        return ret;
    }

    public async Task<List<InstrumentTypeLabDocumentVm>> GetInstrumentTypeLabDocumentVms(int? instrumentTypeId = null)
    {
        await using var ctx = ctxFactory.Create;
        var query = ctx.InstrumentTypeLabDocuments
            .Include(d => d.Versions)
            .Where(d =>
                (instrumentTypeId == null || d.InstrumentTypeId == instrumentTypeId)
                && d.LabId == userDetailService.Lab.Id);

        var ret = await InstrumentTypeLabDocumentVm.ProjectToMiscLabDocumentVm(query)
            .ToListAsync();
        return ret;
    }

    public async Task UpsertInstrumentAssetLabDocuments(List<InstrumentLabDocumentVm> vms)
    {
        await using var ctx = ctxFactory.Create;
        var labDocumentIds = vms
            .Select(v => v.LabDocumentId)
            .Where(id => id is not 0)
            .ToList();

        var models = await ctx.InstrumentLabDocuments
            .Include(d => d.Versions)
            .Where(md => labDocumentIds.Contains(md.Id))
            .ToListAsync();

        foreach (var vm in vms)
        {
            var model = models.SingleOrDefault(m => m.Id == vm.LabDocumentId);
            if (model == null)
            {
                model = new InstrumentLabDocument();
                ctx.InstrumentLabDocuments.Add(model);
            }
            vm.UpdateModel(model);
        }
        await ctx.SaveChangesAsync();
    }

    public async Task UpsertInstrumentTypeAssetLabDocuments(List<InstrumentTypeLabDocumentVm> vms)
    {
        await using var ctx = ctxFactory.Create;
        var labDocumentIds = vms
            .Select(v => v.LabDocumentId)
            .Where(id => id is not 0)
            .ToList();

        var models = await ctx.InstrumentTypeLabDocuments
            .Include(d => d.Versions)
            .Where(md => labDocumentIds.Contains(md.Id))
            .ToListAsync();

        foreach (var vm in vms)
        {
            var model = models.SingleOrDefault(m => m.Id == vm.LabDocumentId);
            if (model == null)
            {
                model = new InstrumentTypeLabDocument();
                ctx.InstrumentTypeLabDocuments.Add(model);
            }
            vm.UpdateModel(model);
        }
        await ctx.SaveChangesAsync();
    }

    public async Task<List<SopLabDocumentVm>> GetSopLabDocumentVms(int? sopId = null)
    {
        await using var ctx = ctxFactory.Create;
        var query = ctx.SopLabDocuments
            .Where(d =>
                (sopId == null || d.BatchSopId == sopId)
                && d.LabId == userDetailService.Lab.Id);

        var ret = await SopLabDocumentVm.ProjectToSopLabDocumentVm(query)
            .ToListAsync();
        return ret;
    }

    public async Task UpsertSopLabDocuments(List<SopLabDocumentVm> vms)
    {
        await using var ctx = ctxFactory.Create;
        var labDocumentIds = vms
            .Select(v => v.LabDocumentId)
            .Where(id => id is not 0)
            .ToList();

        var models = await ctx.SopLabDocuments
            .Where(md => labDocumentIds.Contains(md.Id))
            .Include(d => d.Versions)
            .ToListAsync();

        foreach (var vm in vms)
        {
            var model = models.SingleOrDefault(m => m.Id == vm.LabDocumentId);
            if (model == null)
            {
                model = new SopLabDocument();
                ctx.SopLabDocuments.Add(model);
            }

            vm.UpdateModel(model);
        }
        await ctx.SaveChangesAsync();
    }

    public async Task<List<LabAssetTypeLabDocumentVm>> GetLabAssetTypeLabDocumentVms(int? labAssetTypeId = null)
    {
        await using var ctx = ctxFactory.Create;
        var query = ctx.LabAssetTypeLabDocuments
            .Where(d =>
                (labAssetTypeId == null || d.LabAssetTypeId == labAssetTypeId)
                && d.LabId == userDetailService.Lab.Id);

        var ret = await LabAssetTypeLabDocumentVm.ProjectToLabAssetTypeLabDocumentVm(query)
            .ToListAsync();
        return ret;
    }

    public async Task UpsertLabAssetTypeLabDocuments(List<LabAssetTypeLabDocumentVm> vms)
    {
        await using var ctx = ctxFactory.Create;
        var labDocumentIds = vms
            .Select(v => v.LabDocumentId)
            .Where(id => id is not 0)
            .ToList();

        var models = await ctx.LabAssetTypeLabDocuments
            .Include(d => d.Versions)
            .Where(md => labDocumentIds.Contains(md.Id))
            .ToListAsync();

        foreach (var vm in vms)
        {
            var model = models.SingleOrDefault(m => m.Id == vm.LabDocumentId);
            if (model == null)
            {
                model = new LabAssetTypeLabDocument();
                ctx.LabAssetTypeLabDocuments.Add(model);
            }
            vm.UpdateModel(model);
        }
        await ctx.SaveChangesAsync();
    }


    public async Task<List<LabAssetLabDocumentVm>> GetLabAssetLabDocumentVms(int? labAssetId = null)
    {
        await using var ctx = ctxFactory.Create;
        var query = ctx.LabAssetLabDocuments
            .Include(d => d.Versions)
            .Where(d =>
                (labAssetId == null || d.LabAssetId == labAssetId)
                && d.LabId == userDetailService.Lab.Id);

        var ret = await LabAssetLabDocumentVm.ProjectToLabAssetLabDocumentVm(query)
            .ToListAsync();
        return ret;
    }

    public async Task UpsertLabAssetLabDocuments(List<LabAssetLabDocumentVm> vms)
    {
        try
        {
            await using var ctx = ctxFactory.Create;
            var labDocumentIds = vms
                .Select(v => v.LabDocumentId)
                .Where(id => id is not 0)
                .ToList();

            var models = await ctx.LabAssetLabDocuments
                .Where(md => labDocumentIds.Contains(md.Id))
                .Include(d => d.Versions)
                .ToListAsync();

            foreach (var vm in vms)
            {
                var model = models.SingleOrDefault(m => m.Id == vm.LabDocumentId);
                if (model == null)
                {
                    model = new LabAssetLabDocument();
                    ctx.LabAssetLabDocuments.Add(model);
                }

                vm.UpdateModel(model);
            }
            await ctx.SaveChangesAsync();
        }
        catch (Exception e)
        {

        }
    }

    public LabDocumentVersionVm AddDocument(int labId, string fileName, byte[] document, string version, DateTime effectiveDate)
    {
        using var ctx = ctxFactory.Create;
        var labSlug = ctx.Labs.Single(l => l.Id == labId).Slug;
        var folder = Path.Combine(labSlug, azureFileStorageFolder.LabDocumentsFolder);
        var fileStorage = fileStorageService.SaveFile(folder, fileName, document);
        var labDocumentVersion = new LabDocumentVersionVm
        {
            Active = true,
            Deleted = false,
            EffectiveOn = effectiveDate,
            Version = version,
            FileStorage = fileStorage
        };
        return labDocumentVersion;
    }

    public async Task<byte[]> FetchDocBytes(int fileStorageId)
    {
        await using var ctx = ctxFactory.Create;
        var fileStorage = await ctx.FileStorage
            .SingleOrDefaultAsync(fs => fs.Id == fileStorageId);
        if (fileStorage == null)
            return null;

        var docBytes = fileStorageService.GetFile(fileStorage);
        return docBytes;
    }

    public async Task UpsertLabAssetLabDocument(LabAssetLabDocumentVm vm)
    {
        await using var ctx = ctxFactory.Create;

        var model = await ctx.LabAssetLabDocuments
            .Include(d => d.Versions)
            .Where(md => md.Id == vm.LabDocumentId)
            .SingleOrDefaultAsync();

        if (model == null)
        {
            model = new LabAssetLabDocument();
            ctx.LabAssetLabDocuments.Add(model);
        }

        vm.UpdateModel(model);
        await ctx.SaveChangesAsync();
    }


    public async Task UpsertLabAssetTypeLabDocument(LabAssetTypeLabDocumentVm vm)
    {
        await using var ctx = ctxFactory.Create;

        var model = await ctx.LabAssetTypeLabDocuments
            .Include(d => d.Versions)
            .Where(md => md.Id == vm.LabDocumentId)
            .SingleOrDefaultAsync();

        if (model == null)
        {
            model = new LabAssetTypeLabDocument();
            ctx.LabAssetTypeLabDocuments.Add(model);
        }

        vm.UpdateModel(model);

        await ctx.SaveChangesAsync();
    }

    public async Task UpdateLabDocumentVersionEffectiveDate(LabDocumentVersionVm vm)
    {
        await using var ctx = ctxFactory.Create;

        var model = await ctx.LabDocumentVersions
            .Where(md => md.Id == vm.LabDocumentId)
            .SingleOrDefaultAsync();

        if (model != null)
        {
            model.EffectiveOn = vm.EffectiveOn;
            await ctx.SaveChangesAsync();
        }
    }
    public async Task<LabAssetTypeLabDocumentVm> GetLabAssetTypeDocument(int labDocumentId)
    {
        await using var ctx = ctxFactory.Create;
        var query = ctx.LabAssetTypeLabDocuments
            .Where(d =>
                d.Id == labDocumentId);

        var ret = await LabAssetTypeLabDocumentVm.ProjectToLabAssetTypeLabDocumentVm(query)
            .SingleOrDefaultAsync();
        return ret;
    }

    public async Task<LabAssetLabDocumentVm> GetLabAssetDocument(int labDocumentId)
    {
        await using var ctx = ctxFactory.Create;
        var query = ctx.LabAssetLabDocuments
            .Where(d =>
                d.Id == labDocumentId);

        var ret = await LabAssetLabDocumentVm.ProjectToLabAssetLabDocumentVm(query)
            .SingleOrDefaultAsync();
        return ret;
    }

    public async Task<List<LabAssetTypeLabDocumentVm>> GetLabAssetTypeLabDocuments(int labAssetTypeId)
    {
        await using var ctx = ctxFactory.Create;
        var query = ctx.LabAssetTypeLabDocuments
            .Where(d =>
                (d.LabAssetTypeId == labAssetTypeId)
                && d.LabId == userDetailService.Lab.Id);

        var ret = await LabAssetTypeLabDocumentVm.ProjectToLabAssetTypeLabDocumentVm(query)
        .ToListAsync();

        return ret;
    }

    public async Task<SelectorVm> GetLabDocumentsDocumentTypes()
    {
        var LabDocumentType = await selectorService.DBEnums(userService.Lab.Id, DBEnum.LabDocumentTypeSlug, true, false);
        return LabDocumentType;
    }

    public async Task<List<LabAssetLabDocumentVm>> GetLabAssetLabDocuments(int labAssetId)
    {
        await using var ctx = ctxFactory.Create;
        var query = ctx.LabAssetLabDocuments
            .Where(d =>
                (d.LabAssetId == labAssetId)
                && d.LabId == userDetailService.Lab.Id);

        var ret = await LabAssetLabDocumentVm.ProjectToLabAssetLabDocumentVm(query)
            .ToListAsync();
        return ret;
    }

    public async Task<List<InstrumentTypeLabDocumentVm>> GetInstrumentTypeLabDocuments(int instrumentTypeId)
    {
        await using var ctx = ctxFactory.Create;
        var query = ctx.InstrumentTypeLabDocuments
        .Where(d =>
                (d.InstrumentTypeId == instrumentTypeId)
                && d.LabId == userDetailService.Lab.Id);

        var ret = await InstrumentTypeLabDocumentVm.ProjectToMiscLabDocumentVm(query)
        .ToListAsync();

        return ret;
    }

    public async Task<List<InstrumentLabDocumentVm>> GetInstrumentLabDocuments(int instrumentId)
    {
        await using var ctx = ctxFactory.Create;
        var query = ctx.InstrumentLabDocuments
            .Where(d =>
                (d.InstrumentId == instrumentId)
                && d.LabId == userDetailService.Lab.Id);

        var ret = await InstrumentLabDocumentVm.ProjectToMiscLabDocumentVm(query)
            .ToListAsync();
        return ret;
    }


    public async Task<List<LabDocumentVersionVm>> GetLabDocumentVersions(int labDocumentId)
    {
        await using var ctx = ctxFactory.Create;
        var query = ctx.LabDocumentVersions
            .Where(d =>
                d.LabDocumentId == labDocumentId).Include(d => d.FileStorage);

        var ret = await LabDocumentVersionVm.ProjectToLabDocumentVersionVm(query)
            .ToListAsync();
        return ret;
    }

    public async Task UpsertInstrumentTypeLabDocuments(List<InstrumentTypeLabDocumentVm> vms)
    {
        await using var ctx = ctxFactory.Create;
        var labDocumentIds = vms
            .Select(v => v.LabDocumentId)
            .Where(id => id is not 0)
            .ToList();

        var models = await ctx.InstrumentTypeLabDocuments
            .Include(d => d.Versions)
            .Where(md => labDocumentIds.Contains(md.Id))
            .ToListAsync();

        foreach (var vm in vms)
        {
            var model = models.SingleOrDefault(m => m.Id == vm.LabDocumentId);
            if (model == null)
            {
                model = new InstrumentTypeLabDocument();
                ctx.InstrumentTypeLabDocuments.Add(model);
            }
            vm.UpdateModel(model);
        }
        await ctx.SaveChangesAsync();
    }

    public async Task UpsertInstrumentLabDocuments(List<InstrumentLabDocumentVm> vms)
    {
        await using var ctx = ctxFactory.Create;
        var labDocumentIds = vms
            .Select(v => v.LabDocumentId)
            .Where(id => id is not 0)
            .ToList();

        var models = await ctx.InstrumentLabDocuments
            .Include(d => d.Versions)
            .Where(md => labDocumentIds.Contains(md.Id))
            .ToListAsync();

        foreach (var vm in vms)
        {
            var model = models.SingleOrDefault(m => m.Id == vm.LabDocumentId);
            if (model == null)
            {
                model = new InstrumentLabDocument();
                ctx.InstrumentLabDocuments.Add(model);
            }
            vm.UpdateModel(model);
        }
        await ctx.SaveChangesAsync();
    }
   
}