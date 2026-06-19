using System.ComponentModel;

namespace NCLims.Models.Enums;

public enum PassFailComplete
{
    [Description("Complete")] Complete = 3, // Cc Status value

    [Description("Fail")] Fail = 2, // Cc Status value

    [Description("Pass")] Pass = 1, // Cc Status value

    [Description("No Results")] NoResult = 4,

    [Description("Missing Results")] MissingResults = 5, // Used for panels if they have some missing results.

    [Description("Partial Results")] PartialResults = 6, // Used for samples if they some panels with no results.
}