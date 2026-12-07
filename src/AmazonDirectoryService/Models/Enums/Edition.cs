using System;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Enum;

namespace AmazonDirectoryService.Models.Enums;

/// <summary>
/// Managed Microsoft AD is available in two editions: Standard and Enterprise. Enterprise is the default.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Edition>))]
public sealed class Edition : OpenStringEnum<Edition>
{
    private Edition(string value) : base(value)
    {
    }

    public static readonly Edition Enterprise = new("Enterprise");

    public static readonly Edition Standard = new("Standard");

    public static readonly Edition Hybrid = new("Hybrid");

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
