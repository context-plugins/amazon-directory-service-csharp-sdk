using System;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Enum;

namespace AmazonDirectoryService.Models.Enums;

/// <summary>
/// The directory size.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SizeDirectoryDescription>))]
public sealed class SizeDirectoryDescription : OpenStringEnum<SizeDirectoryDescription>
{
    private SizeDirectoryDescription(string value) : base(value)
    {
    }

    public static readonly SizeDirectoryDescription Small = new("Small");

    public static readonly SizeDirectoryDescription Large = new("Large");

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
