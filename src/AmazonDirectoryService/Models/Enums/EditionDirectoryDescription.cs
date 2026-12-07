using System;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Enum;

namespace AmazonDirectoryService.Models.Enums;

/// <summary>
/// The edition associated with this directory.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<EditionDirectoryDescription>))]
public sealed class EditionDirectoryDescription : OpenStringEnum<EditionDirectoryDescription>
{
    private EditionDirectoryDescription(string value) : base(value)
    {
    }

    public static readonly EditionDirectoryDescription Enterprise = new("Enterprise");

    public static readonly EditionDirectoryDescription Standard = new("Standard");

    public static readonly EditionDirectoryDescription Hybrid = new("Hybrid");

    public TResult Match<TResult>(Func<TResult> onEnterprise,
        Func<TResult> onStandard,
        Func<TResult> onHybrid,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Enterprise => onEnterprise(),
            _ when this == Standard => onStandard(),
            _ when this == Hybrid => onHybrid(),
            _ => otherwise(Value)
        };

    public void Match(Action onEnterprise, Action onStandard, Action onHybrid, Action<string> otherwise)
    {
        if (this == Enterprise) onEnterprise();
        else if (this == Standard) onStandard();
        else if (this == Hybrid) onHybrid();
        else otherwise(Value);
    }
}
