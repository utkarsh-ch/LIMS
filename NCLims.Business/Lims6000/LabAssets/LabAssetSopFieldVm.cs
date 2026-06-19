using System.Linq;
using NCLims.Models.Lims6000;

namespace NCLims.Business.Lims6000.LabAssets
{
    public class LabAssetSopFieldVm
    {
        public int Id { get; set; }
        public string BatchType { get; set; }
        public string SopName { get; set; }
        public string DisplayName { get; set; }
        public string Sop { get; set; }
        public string Version { get; set; }
        public string ObjectName { get; set; }
        public string? Category { get; set; }
        public string? SubCategory { get; set; }
        public string? SubSubCategory { get; set; }
        public int? LabAssetTypeId { get; set; }

        public void UpdateLabAssetType(LabAssetSopField model)
        {
            model.LabAssetTypeId = LabAssetTypeId;
        }

        public static IQueryable<LabAssetSopFieldVm> ProjectToLabAssetSopFieldVms(IQueryable<LabAssetSopField> labAssetSopFields, IQueryable<PrepBatchSop> prepBatchSops, IQueryable<AnalyticalBatchSop> analyticalBatchSops)
        {
            var result = (from q in labAssetSopFields.DefaultIfEmpty()
                             join prepBatch in prepBatchSops
                                 on q.BatchSop.Id equals prepBatch.Id into prepGroup
                             from prep in prepGroup.DefaultIfEmpty()

                             join analyticalBatch in analyticalBatchSops
                                 on q.BatchSop.Id equals analyticalBatch.Id into analyticalGroup
                             from analytical in analyticalGroup.DefaultIfEmpty()

                         select new LabAssetSopFieldVm
                         {
                             Id = q.Id,
                             BatchType = prep != null ? "Prep" :
                                             analytical != null ? "Analytical" : "",
                             SopName = q.BatchSop.Name,
                             DisplayName = q.DisplayName,
                             Sop = q.BatchSop.Sop,
                             Version = q.BatchSop.Version,
                             ObjectName = q.Name,
                             Category = q.LabAssetType == null ? "Unassigned" : q.LabAssetType.Category,
                             SubCategory = q.LabAssetType == null ? "Unassigned" : q.LabAssetType.SubCategory,
                             SubSubCategory = q.LabAssetType == null ? "Unassigned" : q.LabAssetType.SubSubCategory,
                             LabAssetTypeId = q.LabAssetTypeId

                         }).OrderBy(r => r.BatchType)
                         .ThenBy(r => r.SopName)
                         .ThenBy(r => r.Sop)
                         .ThenBy(r => r.Version)
                         .ThenBy(r => r.ObjectName);

            return result;
        }
    }
}
