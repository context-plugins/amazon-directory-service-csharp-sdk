using System;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Enum;

namespace AmazonDirectoryService.Models.Enums;

/// <summary>
/// The target directory size for the update operation.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DirectorySize>))]
public sealed class DirectorySize : OpenStringEnum<DirectorySize>
{
    private DirectorySize(string value) : base(value)
    {
    }

    public static readonly DirectorySize Small = new("Small");

    public static readonly DirectorySize Large = new("Large");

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
