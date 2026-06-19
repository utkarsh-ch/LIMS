
using System.ComponentModel;

namespace NCLims.Models.Enums
{
    public enum TargetGroupEnum
    {
        [Description("Shake/Trim")] ShakeTrim = 1,
        [Description("Flower")] Flower = 2,
        [Description("Oral Admin")] OralAdmin = 3,
        [Description("Edible")] Edible = 4,
        [Description("Topical")] Topical = 5,
        [Description("Transdermal Patches")] TransdermalPatches = 6,
        [Description("Sublingual/Tincture")] SublingualTincture = 7,
        [Description("Concentrate")] Concentrate = 8,
        [Description("Bulk Kief")] BulkKief = 9
    }
}
