using System;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Enum;

namespace AmazonDirectoryService.Models.Enums;

/// <summary>
/// The snapshot type.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeSnapshot>))]
public sealed class TypeSnapshot : OpenStringEnum<TypeSnapshot>
{
    private TypeSnapshot(string value) : base(value)
    {
    }

    public static readonly TypeSnapshot Auto = new("Auto");

    public static readonly TypeSnapshot Manual = new("Manual");

    public TResult Match<TResult>(Func<TResult> onAuto, Func<TResult> onManual, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Auto => onAuto(),
            _ when this == Manual => onManual(),
            _ => otherwise(Value)
        };

    public void Match(Action onAuto, Action onManual, Action<string> otherwise)
    {
        if (this == Auto) onAuto();
        else if (this == Manual) onManual();
        else otherwise(Value);
    }
}
