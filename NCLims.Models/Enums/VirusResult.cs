using System.ComponentModel;

namespace NCLims.Models.Enums
{
    public enum VirusResult
    {
        [Description("Negative")]
        Negative = 0,

        [Description("Positive")]
        Positive = 1,

        [Description("Not Reportable")]
        NotReportable = 9
    }
}
