using System;
using System.ComponentModel;

namespace NCLims.Data.Utilities;

public static class EnumExtenstion
{
    public static string GetDescription(this Enum value)
    {
        var field = value.GetType().GetField(value.ToString());
        var attribs = field.GetCustomAttributes(typeof(DescriptionAttribute), true);
        return attribs.Length > 0 ? ((DescriptionAttribute)attribs[0]).Description : string.Empty;
    }
}