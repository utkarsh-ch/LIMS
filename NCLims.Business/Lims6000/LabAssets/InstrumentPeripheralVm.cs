using System;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using NCLims.Models;

namespace NCLims.Business.Lims6000.LabAssets
{
    public class InstrumentPeripheralVm : InstrumentBaseVm
    {
        public Guid UniqueId { get; set; }
        [Required(ErrorMessage = "Peripheral Type is required.")]
        public string PeripheralType { get; set; }
        [Required]
        public int InstrumentId { get; set; }
        public string NCTLId { get; set; }
        [Required(ErrorMessage = "Lab Asset is required.")]
        public int DurableLabAssetId { get; set; }
        public string LabAssetSelectionError { get; set; }
        public void UpdateInstrumentPeripheral(InstrumentPeripheral model)
        {
            model.PeripheralType = PeripheralType;
            model.InstrumentId = InstrumentId;
            model.DurableLabAssetId = DurableLabAssetId;
        }
        public static IQueryable<InstrumentPeripheralVm> ProjectToInstrumentPeripherlVm(IQueryable<InstrumentPeripheral> query)
        {
            var ret = query
                .Select(q => new InstrumentPeripheralVm
                {
                    Id = q.Id,
                    Active = q.Active,
                    PeripheralType = q.PeripheralType,
                    InstrumentId = q.InstrumentId,
                    NCTLId = q.DurableLabAsset.NCTLId,
                });
            return ret;
        }
    }
}
