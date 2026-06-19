using System;
using System.Linq;
using NCLims.Models.Lims6000.LabAssets;

namespace NCLims.Business.Lims6000.LabAssets
{
    public class ReferenceStandardConcentrationVm
    {
        public int Id { get; set; }
        public Guid UniqueId { get; set; }
        public int PurchasedReagentLabAssetId { get; set; }
        public int AnalyteId { get; set; }
        public string Compound { get; set; }
        public double ChromatographicPurity { get; set; }
        public double MeasuredConcentration { get; set; }

        public void UpdateModel(ReferenceStandardConcentration model)
        {
        //    model.AnalyteId = this.AnalyteId;
            model.ChromatographicPurity = this.ChromatographicPurity;
            model.MeasuredConcentration = this.MeasuredConcentration;
        }

        public static IQueryable<ReferenceStandardConcentrationVm> ProjectToReferenceStandardConcentrationVms(IQueryable<ReferenceStandardConcentration> query)
        {
            var ret = query.Select(q => new ReferenceStandardConcentrationVm
            {
                Id = q.Id,
                PurchasedReagentLabAssetId = q.PurchasedReagentLabAssetId,
             //   Compound = q.Analyte.Name,
                ChromatographicPurity = q.ChromatographicPurity ?? 0,
                MeasuredConcentration = q.MeasuredConcentration ?? 0,
            });
            return ret;
        }
    }
}
