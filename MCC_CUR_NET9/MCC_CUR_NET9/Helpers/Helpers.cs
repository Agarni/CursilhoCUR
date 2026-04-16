using System;
using System.ComponentModel;
using Avalonia.Platform;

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

    public static byte[]? LoadLogoBytes()
    {
        try
        {
            using var stream = AssetLoader.Open(new Uri("avares://MCC_CUR_NET9/Assets/LogoMCC-Flat.png"));
            using var memory = new MemoryStream();
            stream.CopyTo(memory);
            return memory.ToArray();
        }
        catch
        {
            return null;
        }
    }
}