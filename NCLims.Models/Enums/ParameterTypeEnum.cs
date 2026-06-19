using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NCLims.Models.Enums
{
    public enum ParameterTypeEnum
    {
        [Description("LabAssetType")] LabAssetType,
        [Description("LabAsset")] LabAsset,
        [Description("InstrumentType")] InstrumentType,
        [Description("Instrument")] Instrument,
    }
}
