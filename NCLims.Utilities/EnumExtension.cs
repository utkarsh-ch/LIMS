using System;
using System.ComponentModel;
using System.Linq;

namespace NCLims.Utilities
{
    namespace EnumOps
    {
        public static class EnumExtension
        {
            public static string ToDescription(this Enum genericEnum)
            {
                var genericEnumType = genericEnum.GetType();
                var memberInfo = genericEnumType.GetMember(genericEnum.ToString());
                if ((memberInfo == null || memberInfo.Length <= 0)) return genericEnum.ToString();

                var attribs = memberInfo[0]
                    .GetCustomAttributes(typeof(DescriptionAttribute), false);
                return attribs?.Count() > 0
                    ? ((DescriptionAttribute) attribs.ElementAt(0)).Description
                    : genericEnum.ToString();
            }

            public static T FromDescription<T>(this string description) where T : Enum
            {
                foreach (var field in typeof(T).GetFields())
                {
                    if (Attribute.GetCustomAttribute(field,
                        typeof(DescriptionAttribute)) is DescriptionAttribute attribute)
                    {
                        if (attribute.Description == description)
                            return (T) field.GetValue(null);
                    }
                    else
                    {
                        if (field.Name == description)
                            return (T) field.GetValue(null);
                    }
                }

                throw new ArgumentException("Not found.", nameof(description));
                // Or return default(T);
            }

            public static string ToDataCode(this Enum genericEnum)
            {
                var genericEnumType = genericEnum.GetType();
                var memberInfo = genericEnumType.GetMember(genericEnum.ToString());
                if ((memberInfo == null || memberInfo.Length <= 0)) return genericEnum.ToString();

                var attribs = memberInfo[0]
                    .GetCustomAttributes(typeof(DataCodeAttribute), false);
                return attribs?.Count() > 0
                    ? ((DataCodeAttribute)attribs.ElementAt(0)).DataCode
                    : genericEnum.ToString();
            }

            public static T FromDataCode<T>(this string datacode) where T : Enum
            {
                foreach (var field in typeof(T).GetFields())
                {
                    if (Attribute.GetCustomAttribute(field,
                        typeof(DataCodeAttribute)) is DataCodeAttribute attribute)
                    {
                        if (attribute.DataCode == datacode)
                            return (T)field.GetValue(null);
                    }
                    else
                    {
                        if (field.Name == datacode)
                            return (T)field.GetValue(null);
                    }
                }

                throw new ArgumentException("Not found.", nameof(datacode));
                // Or return default(T);
            }

            public static bool IsInDataCodes<T>(string datacode) where T : Enum
            {
                foreach (var field in typeof(T).GetFields())
                {
                    var dataCodeAttribute = Attribute.GetCustomAttribute(field, typeof(DataCodeAttribute))
                        as DataCodeAttribute;
                    if (dataCodeAttribute is null) continue;
                    var dataCode = dataCodeAttribute.DataCode;
                    if (string.IsNullOrWhiteSpace(dataCode)) continue;
                    if (dataCode.Equals(datacode, StringComparison.InvariantCultureIgnoreCase))
                        return true;
                }

                return false;
            }
        }
    }
}
