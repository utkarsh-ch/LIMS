using System;
using System.Linq;
using NCLims.Models.Lims6000.LabAssets;

namespace NCLims.Business.Lims6000.LabAssets;

public class PreparedReagentLabAssetVm : ReagentLabAssetVm
{
    public Guid UniqueId { get; set; }
    public int LabAssetTypeId { get; set; }
    public int? StandardsPrepBatchId { get; set; }
    public void UpdateLabAsset(PreparedReagentLabAsset model)
    {
        model.LabAssetTypeId = LabAssetTypeId;
        base.UpdateLabAsset(model);
    }

    public static IQueryable<PreparedReagentLabAssetVm> ProjectPreparedReagentLabAssetVms(IQueryable<PreparedReagentLabAsset> query)
    {
        var retq = query.Select(q => new PreparedReagentLabAssetVm
        {
            Id = q.Id,
            NCTLId = q.NCTLId,
            Active = q.Active,
            LabAssetTypeId = q.LabAssetTypeId,
            StandardsPrepBatchId = q.ReagentPrepLogBatch == null ? null : q.ReagentPrepLogBatch.Id,
            UseInBatch = q.LabAssetBatchObjects.Count != 0,
            ExpiresOn = q.ExpiresOn,
        });
        return retq;
    }
}