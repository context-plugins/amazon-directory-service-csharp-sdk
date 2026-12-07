using System;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Enum;

namespace AmazonDirectoryService.Models.Enums;

/// <summary>
/// Specifies whether the Region is the primary Region or an additional Region.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RegionType>))]
public sealed class RegionType : OpenStringEnum<RegionType>
{
    private RegionType(string value) : base(value)
    {
    }

    public static readonly RegionType Primary = new("Primary");

    public static readonly RegionType Additional = new("Additional");

    public TResult Match<TResult>(Func<TResult> onPrimary,
        Func<TResult> onAdditional,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Primary => onPrimary(),
            _ when this == Additional => onAdditional(),
            _ => otherwise(Value)
        };

    public void Match(Action onPrimary, Action onAdditional, Action<string> otherwise)
    {
        if (this == Primary) onPrimary();
        else if (this == Additional) onAdditional();
        else otherwise(Value);
    }
}
