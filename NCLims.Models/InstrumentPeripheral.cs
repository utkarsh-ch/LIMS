using System.ComponentModel.DataAnnotations;
using NCLims.Models.Lims6000.LabAssets;

namespace NCLims.Models
{
    public class InstrumentPeripheral : BaseModel
    {
        [Required]
        [StringLength(250)]
        public string PeripheralType { get; set; }
        [Required]
        public int InstrumentId { get; set; }
        public Instrument Instrument { get; set; }
        public int DurableLabAssetId { get; set; }
        public DurableLabAsset DurableLabAsset { get; set; }
    }
}
