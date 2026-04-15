using System;
using System.ComponentModel;

namespace MCC_CUR_NET9.Helpers;

public static class Helpers
{
    public static string GetEnumDescription<TEnum>(this TEnum value) where TEnum : struct, Enum
    {
        var member = typeof(TEnum).GetMember(value.ToString()).FirstOrDefault();
        var description = member?.GetCustomAttributes(typeof(DescriptionAttribute), false)
            .OfType<DescriptionAttribute>()
            .FirstOrDefault();

        return description?.Description ?? value.ToString();
    }
}