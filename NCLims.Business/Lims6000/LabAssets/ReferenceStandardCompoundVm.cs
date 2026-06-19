using System.Linq;
using NCLims.Models;
using NCLims.Models.Lims6000.LabAssets;

namespace NCLims.Business.Lims6000.LabAssets
{
    public class ReferenceStandardCompoundVm
    {
        public int Id { get; set; }
        public int LabAssetTypeId { get; set; }
        public int AnalyteId { get; set; }
        public string Cas { get; set; }
        public string Name { get; set; }
        public double NominalConcentration { get; set; }
        public void UpdateReferenceStandardCompound(ReferenceStandardCompound model)
        {
            model.LabAssetTypeId = LabAssetTypeId;
            model.AnalyteId = AnalyteId;
            model.NominalConcentration = NominalConcentration;
        }
        public static IQueryable<ReferenceStandardCompoundVm> ProjectAnalyteToReferenceStandardCompoundVms(IQueryable<Analyte> query)
        {
            var ret = query.Select(q => new ReferenceStandardCompoundVm
            {
                AnalyteId = q.Id,
                Name = q.Name,
                Cas = q.Cas,
            });
            return ret;
        }

        public static IQueryable<ReferenceStandardCompoundVm> ProjectToReferenceStandardCompoundVms(IQueryable<ReferenceStandardCompound> query)
        {
            var ret = query.Select(q => new ReferenceStandardCompoundVm
            {
                Id = q.Id,
                AnalyteId = q.AnalyteId,
                LabAssetTypeId = q.LabAssetTypeId,
                Name = q.Analyte.Name,
                Cas = q.Analyte.Cas,
                NominalConcentration = q.NominalConcentration,
            });
            return ret;
        }
    }
}
