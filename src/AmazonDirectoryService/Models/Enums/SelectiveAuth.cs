using System;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Enum;

namespace AmazonDirectoryService.Models.Enums;

/// <summary>
/// Optional parameter to enable selective authentication for the trust.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SelectiveAuth>))]
public sealed class SelectiveAuth : OpenStringEnum<SelectiveAuth>
{
    private SelectiveAuth(string value) : base(value)
    {
    }

    public static readonly SelectiveAuth Enabled = new("Enabled");

    public static readonly SelectiveAuth Disabled = new("Disabled");

    public TResult Match<TResult>(Func<TResult> onEnabled, Func<TResult> onDisabled, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Enabled => onEnabled(),
            _ when this == Disabled => onDisabled(),
            _ => otherwise(Value)
        };

    public void Match(Action onEnabled, Action onDisabled, Action<string> otherwise)
    {
        if (this == Enabled) onEnabled();
        else if (this == Disabled) onDisabled();
        else otherwise(Value);
    }
}
