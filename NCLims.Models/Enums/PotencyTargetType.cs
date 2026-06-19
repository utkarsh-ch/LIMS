using System.ComponentModel;

namespace NCLims.Models.Enums;

public enum PotencyTargetType
{
    [Description("User")]
    UserSupplied = 1,
    [Description("Historical Range")]
    HistoricalAverage = 2,
    [Description("Manifest")]
    ManifestAverage = 3,
    [Description("Manifest (Pair)")]
    ManifestPair = 4
}
