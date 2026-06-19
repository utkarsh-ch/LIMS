using System.ComponentModel;

namespace NCLims.Models.Enums
{
    public enum SampleWeightUnit
    {
        [Description("Each")]
        each = 1,

        [Description("Grams")]
        g = 2,

        [Description("Milligrams")]
        mg = 3,

        [Description("Kilograms")]
        kg = 4,

        [Description("Ounces")]
        oz = 5,

        [Description("Pounds")]
        lb = 6,
    }
}
