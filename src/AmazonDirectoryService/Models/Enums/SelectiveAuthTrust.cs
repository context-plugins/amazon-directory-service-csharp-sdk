using System;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Enum;

namespace AmazonDirectoryService.Models.Enums;

/// <summary>
/// Current state of selective authentication for the trust.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SelectiveAuthTrust>))]
public sealed class SelectiveAuthTrust : OpenStringEnum<SelectiveAuthTrust>
{
    private SelectiveAuthTrust(string value) : base(value)
    {
    }

    public static readonly SelectiveAuthTrust Enabled = new("Enabled");

    public static readonly SelectiveAuthTrust Disabled = new("Disabled");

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
