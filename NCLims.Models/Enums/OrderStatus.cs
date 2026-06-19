using System.ComponentModel;

namespace NCLims.Models.Enums;

public enum OrderStatus
{
    [Description("New")] New = 0,
    [Description("In Process")] InProcess = 1,
    [Description("Complete")] Complete = 2,
    [Description("Reported")] Reported = 3
}