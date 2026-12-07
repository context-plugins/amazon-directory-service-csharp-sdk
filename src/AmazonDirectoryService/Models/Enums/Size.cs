using System;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Enum;

namespace AmazonDirectoryService.Models.Enums;

/// <summary>
/// The size of the directory.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Size>))]
public sealed class Size : OpenStringEnum<Size>
{
    private Size(string value) : base(value)
    {
    }

    public static readonly Size Small = new("Small");

    public static readonly Size Large = new("Large");

    public TResult Match<TResult>(Func<TResult> onSmall, Func<TResult> onLarge, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Small => onSmall(),
            _ when this == Large => onLarge(),
            _ => otherwise(Value)
        };

    public void Match(Action onSmall, Action onLarge, Action<string> otherwise)
    {
        if (this == Small) onSmall();
        else if (this == Large) onLarge();
        else otherwise(Value);
    }
}
