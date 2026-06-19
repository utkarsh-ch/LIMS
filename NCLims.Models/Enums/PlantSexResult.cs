using System.ComponentModel;

namespace NCLims.Models.Enums
{
    public enum PlantSexResult
    {
        [Description("Male")]
        Male = 0,

        [Description("Female")]
        Female = 1,

        [Description("Not Reportable")]
        NotReportable = 9
    }
}
