using System;
using System.Collections.Generic;
using System.Linq;
using NCLims.Models.Lims6000.LabAssets;

namespace NCLims.Business.Lims6000.LabAssets;

public abstract class LabDocumentVm
{
    public int LabDocumentId { get; set; }
    public int LabId { get; set; }
    public string Name { get; set; }
    public string Folder { get; set; }
    public DocFormatType DocFormatType { get; set; }
    public string DocFormatTypeFmt { get; set; }
    public int? BoundItemId { get; set; }
    public string BoundItemName { get; set; }
    public List<LabDocumentVersionVm> DocumentVersions { get; set; } = [];
    public abstract string BoundItemType { get; }
    public bool Active { get; set; }
    public bool Deleted { get; set; }
    public string DocumentType { get; set; }

    public void UpdateModelBase(LabDocument model)
    {
        model.LabId = LabId;
        model.Name = Name;
        model.Folder = Folder;
        model.DocFormatType = DocFormatType;
        model.Active = Active;
        model.Deleted = Deleted;
        model.DocumentType = DocumentType;

        if (model.Id > 0 && DocumentVersions.Count > 0)
            UpdateVersionModels(model);
    }

    public void UpdateVersionModels(LabDocument model)
    {
        foreach (var versionVm in DocumentVersions)
        {
            var version = model.Versions
                .SingleOrDefault(v => v.Id == versionVm.LabDocumentVersionId);
            if (version is null)
            {
                version = new LabDocumentVersion { LabDocument = model, Version = versionVm.Version, Active = versionVm.Active };
                model.Versions.Add(version);
            }

            versionVm.UpdateModel(version);
        }
    }
}


public class MiscLabDocumentVm : LabDocumentVm
{
    public override string BoundItemType => "None";

    public static IQueryable<MiscLabDocumentVm> ProjectToMiscLabDocumentVm(IQueryable<MiscLabDocument> query,
        string folderName = null)
    {
        var ret = query
            .Where(q => (folderName == null || q.Folder == folderName))
            .Select(q => new MiscLabDocumentVm
            {
                LabDocumentId = q.Id,
                Name = q.Name,
                Folder = q.Folder,
                DocFormatType = q.DocFormatType,
                Active = q.Active,
                Deleted = q.Deleted,
                DocumentType = q.DocumentType,
                DocumentVersions = q.Versions.Select(v => new LabDocumentVersionVm
                {
                    LabDocumentId = q.Id,
                    LabDocumentVersionId = v.Id,
                    Version = v.Version,
                    EffectiveOn = v.EffectiveOn,
                    FileStorageId = v.FileStorage.Id,
                    Active = v.Active,
                    Deleted = v.Deleted,
                }).OrderByDescending(v => v.EffectiveOn).ToList()
            });
        return ret;
    }

    public void UpdateModel(MiscLabDocument model)
    {
        UpdateModelBase(model);
    }
}

public class InstrumentLabDocumentVm : LabDocumentVm
{
    public override string BoundItemType => "Instrument";
    public static IQueryable<InstrumentLabDocumentVm> ProjectToMiscLabDocumentVm(IQueryable<InstrumentLabDocument> query)
    {
        var ret = query
            .Select(q => new InstrumentLabDocumentVm
            {
                LabDocumentId = q.Id,
                Name = q.Name,
                Folder = q.Folder,
                DocFormatType = q.DocFormatType,
                BoundItemName = q.Instrument.Name,
                BoundItemId = q.Instrument.Id,
                Active = q.Active,
                Deleted = q.Deleted,
                DocumentType = q.DocumentType,
                DocumentVersions = q.Versions.Select(v => new LabDocumentVersionVm
                {
                    LabDocumentId = q.Id,
                    LabDocumentVersionId = v.Id,
                    Version = v.Version,
                    EffectiveOn = v.EffectiveOn,
                    FileStorageId = v.FileStorage.Id,
                    Active = v.Active,
                    Deleted = v.Deleted,
                }).OrderByDescending(v => v.EffectiveOn).ToList()
            });
        return ret;
    }

    public void UpdateModel(InstrumentLabDocument model)
    {
        model.InstrumentId = BoundItemId ?? throw new ArgumentNullException(nameof(BoundItemId));
        UpdateModelBase(model);
    }
}

public class InstrumentTypeLabDocumentVm : LabDocumentVm
{
    public override string BoundItemType => "InstrumentType";
    public static IQueryable<InstrumentTypeLabDocumentVm> ProjectToMiscLabDocumentVm(IQueryable<InstrumentTypeLabDocument> query)
    {
        var ret = query
            .Select(q => new InstrumentTypeLabDocumentVm
            {
                LabDocumentId = q.Id,
                Name = q.Name,
                Folder = q.Folder,
                DocFormatType = q.DocFormatType,
                BoundItemName = q.InstrumentType.Name,
                BoundItemId = q.InstrumentType.Id,
                Active = q.Active,
                Deleted = q.Deleted,
                DocumentType = q.DocumentType,
                DocumentVersions = q.Versions.Select(v => new LabDocumentVersionVm
                {
                    LabDocumentId = q.Id,
                    LabDocumentVersionId = v.Id,
                    Version = v.Version,
                    EffectiveOn = v.EffectiveOn,
                    FileStorageId = v.FileStorage.Id,
                    Active = v.Active,
                    Deleted = v.Deleted,
                }).OrderByDescending(v => v.EffectiveOn).ToList()
            });
        return ret;
    }

    public void UpdateModel(InstrumentTypeLabDocument model)
    {
        model.InstrumentTypeId = BoundItemId ?? throw new ArgumentNullException(nameof(BoundItemId));
        UpdateModelBase(model);
    }
}


public class SopLabDocumentVm : LabDocumentVm
{
    public override string BoundItemType => "Sops";
    public static IQueryable<SopLabDocumentVm> ProjectToSopLabDocumentVm(IQueryable<SopLabDocument> query)
    {
        var ret = query
            .Select(q => new SopLabDocumentVm
            {
                LabDocumentId = q.Id,
                Name = q.Name,
                Folder = q.Folder,
                DocFormatType = q.DocFormatType,
                BoundItemName = q.BatchSop.FullName,
                BoundItemId = q.BatchSopId,
                Active = q.Active,
                Deleted = q.Deleted,
                DocumentType = q.DocumentType,
                DocumentVersions = q.Versions.Select(v => new LabDocumentVersionVm
                {
                    LabDocumentId = q.Id,
                    LabDocumentVersionId = v.Id,
                    Version = v.Version,
                    EffectiveOn = v.EffectiveOn,
                    FileStorageId = v.FileStorage.Id,
                    Active = v.Active,
                    Deleted = v.Deleted,
                }).OrderByDescending(v => v.EffectiveOn).ToList()
            });
        return ret;
    }
    public void UpdateModel(SopLabDocument model)
    {
        model.BatchSopId = BoundItemId ?? throw new ArgumentNullException(nameof(BoundItemId));
        UpdateModelBase(model);
    }

}

public class LabAssetLabDocumentVm : LabDocumentVm
{
    public override string BoundItemType => "LabAsset";
    public static IQueryable<LabAssetLabDocumentVm> ProjectToLabAssetLabDocumentVm(IQueryable<LabAssetLabDocument> query)
    {
        var ret = query
            .Select(q => new LabAssetLabDocumentVm
            {
                LabDocumentId = q.Id,
                Name = q.Name,
                Folder = q.Folder,
                DocFormatType = q.DocFormatType,
                BoundItemName = q.LabAsset.NCTLId,
                BoundItemId = q.LabAssetId,
                Active = q.Active,
                Deleted = q.Deleted,
                LabId = q.LabId,
                DocumentType = q.DocumentType,
                //DocumentVersions = q.Versions.Select(v => new LabDocumentVersionVm
                //{
                //    LabDocumentId = q.Id,
                //    LabDocumentVersionId = v.Id,
                //    Version = v.Version,
                //    EffectiveOn = v.EffectiveOn,
                //    FileStorageId = v.FileStorage.Id,
                //    Active = v.Active,
                //    Deleted = v.Deleted,
                //}).OrderByDescending(v => v.EffectiveOn).ToList()
            });
        return ret;
    }
    public void UpdateModel(LabAssetLabDocument model)
    {
        model.LabAssetId = BoundItemId ?? throw new ArgumentNullException(nameof(BoundItemId));
        UpdateModelBase(model);
    }

}

public class LabAssetTypeLabDocumentVm : LabDocumentVm
{
    public override string BoundItemType => "LabAssetType";
    public static IQueryable<LabAssetTypeLabDocumentVm> ProjectToLabAssetTypeLabDocumentVm(IQueryable<LabAssetTypeLabDocument> query)
    {
        var ret = query
            .Select(q => new LabAssetTypeLabDocumentVm
            {
                LabDocumentId = q.Id,
                Name = q.Name,
                Folder = q.Folder,
                DocFormatType = q.DocFormatType,
            //    BoundItemName = q.LabAssetType.Name,
                BoundItemId = q.LabAssetTypeId,
                Active = q.Active,
                Deleted = q.Deleted,
                LabId= q.LabId,
                DocumentType = q.DocumentType,
                //DocumentVersions = q.Versions.Select(v => new LabDocumentVersionVm
                //{
                //    LabDocumentId = q.Id,
                //    LabDocumentVersionId = v.Id,
                //    Version = v.Version,
                //    EffectiveOn = v.EffectiveOn,
                //    FileStorageId = v.FileStorage.Id,
                //    Active = v.Active,
                //    Deleted = v.Deleted,
                //}).OrderByDescending(v => v.EffectiveOn).ToList()
            });
        return ret;
    }
    public void UpdateModel(LabAssetTypeLabDocument model)
    {
        model.LabAssetTypeId = BoundItemId ?? throw new ArgumentNullException(nameof(BoundItemId));
        UpdateModelBase(model);
    }
}

public class LabDocumentVersionVm
{
    public int LabDocumentId { get; set; }
    public int LabDocumentVersionId { get; set; }
    public string Version { get; set; }
    public DateTime EffectiveOn { get; set; }
    public string EffectiveOnFmt => EffectiveOn.ToShortTimeString();
    public int FileStorageId { get; set; }
    public Models.FileStorage? FileStorage { get; set; }
    public bool Active { get; set; }
    public bool Deleted { get; set; }

    public void UpdateModel(LabDocumentVersion model)
    {
        model.EffectiveOn = EffectiveOn;
        model.Active = Active;
        model.Deleted = Deleted;
        model.FileStorage = FileStorage;
    }

    public static IQueryable<LabDocumentVersionVm> ProjectToLabDocumentVersionVm(IQueryable<LabDocumentVersion> query)
    {
        var ret = query
            .Select(q => new LabDocumentVersionVm
            {

                LabDocumentId = q.Id,
                LabDocumentVersionId = q.Id,
                Version = q.Version,
                EffectiveOn = q.EffectiveOn,
                FileStorage =q.FileStorage,
                FileStorageId = q.FileStorage.Id,
                Active = q.Active,
                Deleted = q.Deleted,
            }).OrderByDescending(v => v.EffectiveOn);

        return ret;
    }
}