using System.ComponentModel;

namespace NCLims.Models.Enums
{
    public enum DeadlineType
    {
        [Description("Goal Due Date")]
        GoalDue = 1,

        [Description("Reporting Due Date")]
        ReportingDue = 2
    }
}
